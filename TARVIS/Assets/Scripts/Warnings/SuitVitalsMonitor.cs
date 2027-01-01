using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Stopwatch = System.Diagnostics.Stopwatch;

/// <summary>Latest suit readings. OxygenPercent ranges from 0 to 100.</summary>
[Serializable]
public class SuitVitals
{
    public float OxygenPercent;
    public float HeartRateBpm;
}

/// <summary>Receives suit vitals and shows a warning when oxygen drops below 20 percent.</summary>
public class SuitVitalsMonitor : MonoBehaviour
{
    private const float LowOxygenThreshold = 20f;
    private const float MinimumVoiceConfidence = 0.75f;
    private const int ReceiveTimeoutMs = 250;
    private static readonly long StaleAfterTicks = 3 * Stopwatch.Frequency;
    private static readonly UTF8Encoding PacketEncoding = new UTF8Encoding(false, true);
    private static readonly JsonLoadSettings PacketSettings = new JsonLoadSettings
    {
        DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
    };

    [SerializeField]
    private int port = 14141;
    [SerializeField, Tooltip("IPv4 address of the trusted telemetry producer on the suit network.")]
    private string trustedProducerAddress;
    [SerializeField]
    private Renderer oxygenWarningPanel;
    [SerializeField, Tooltip("A separate panel labeled Telemetry unavailable.")]
    private Renderer telemetryUnavailablePanel;

    private readonly object sampleLock = new object();
    private readonly float[] recentOxygen = new float[10];
    private int historyCount;
    private int historyNext;
    private SuitVitals vitals;
    private long receivedAt;
    private bool latestPacketValid;
    private long lowOxygenEpisode;
    private long dismissedEpisode = -1;
    private SuitVitals appliedVitals;

    private IPAddress producer;
    private Socket client;
    private Thread worker;
    private volatile bool stopping;
    private string receiveError;
    private string loggedError;
    private long retryAt;

    private void OnEnable()
    {
        retryAt = 0;
        appliedVitals = null;
        dismissedEpisode = -1;
        loggedError = null;
        ShowPanels(false, true);

        producer = null;
        if (oxygenWarningPanel == null || telemetryUnavailablePanel == null ||
            oxygenWarningPanel == telemetryUnavailablePanel)
        {
            Debug.LogError("Assign separate oxygen warning and telemetry unavailable renderers.", this);
            return;
        }

        if (port < 1 || port > 65535 || !IPAddress.TryParse(trustedProducerAddress, out IPAddress address) ||
            address.AddressFamily != AddressFamily.InterNetwork ||
            address.GetAddressBytes()[0] == 0 || address.GetAddressBytes()[0] >= 224)
        {
            Debug.LogError("Set a valid UDP port and trusted producer IPv4 address.", this);
            return;
        }

        producer = address;
        MaintainReceiver();
    }

    private void OnDisable()
    {
        stopping = true;
        CloseReceiverSocket();
        if (worker != null)
        {
            if (worker.Join(ReceiveTimeoutMs))
                worker = null;
            else
                Debug.LogWarning("Suit vitals receiver is still stopping.", this);
        }

        lock (sampleLock)
        {
            vitals = null;
            latestPacketValid = false;
            historyCount = 0;
            historyNext = 0;
        }

        ShowPanels(false, true);
    }

    private void Update()
    {
        MaintainReceiver();

        SuitVitals sample;
        long episode;
        lock (sampleLock)
        {
            sample = IsSampleCurrent(Stopwatch.GetTimestamp()) ? vitals : null;
            episode = lowOxygenEpisode;
        }

        ShowPanels(sample != null && sample.OxygenPercent < LowOxygenThreshold &&
            dismissedEpisode != episode, sample == null);
        if (sample != null && sample != appliedVitals)
        {
            transform.localScale = Vector3.one * (sample.HeartRateBpm / 60f);
            appliedVitals = sample;
            loggedError = null;
        }
    }

    private void ShowPanels(bool lowOxygen, bool unavailable)
    {
        if (oxygenWarningPanel != null)
            oxygenWarningPanel.enabled = lowOxygen;
        if (telemetryUnavailablePanel != null)
            telemetryUnavailablePanel.enabled = unavailable;
    }

    private void MaintainReceiver()
    {
        if (producer == null)
            return;

        long now = Stopwatch.GetTimestamp();
        if (worker != null)
        {
            if (!worker.Join(0))
                return;

            worker = null;
            CloseReceiverSocket();
            if (!stopping)
            {
                ReportReceiverError(receiveError);
                retryAt = now + Stopwatch.Frequency;
            }
        }

        if (now < retryAt)
            return;

        try
        {
            client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            client.ExclusiveAddressUse = true;
            client.Bind(new IPEndPoint(IPAddress.Any, port));
            client.ReceiveTimeout = ReceiveTimeoutMs;
            Socket socket = client;
            IPAddress trustedAddress = producer;
            receiveError = null;
            stopping = false;
            worker = new Thread(() => ReceiveLoop(socket, trustedAddress)) { IsBackground = true };
            worker.Start();
        }
        catch (SocketException error)
        {
            CloseReceiverSocket();
            ReportReceiverError(error.Message);
            retryAt = now + Stopwatch.Frequency;
        }
    }

    private void CloseReceiverSocket()
    {
        client?.Close();
        client = null;
    }

    private void ReportReceiverError(string error)
    {
        if (error != null && error != loggedError)
        {
            Debug.LogWarning("Suit vitals reception unavailable: " + error, this);
            loggedError = error;
        }
    }

    private void ReceiveLoop(Socket socket, IPAddress trustedAddress)
    {
        EndPoint sender = new IPEndPoint(IPAddress.Any, 0);
        byte[] buffer = new byte[ushort.MaxValue];
        while (!stopping)
        {
            try
            {
                int length = socket.ReceiveFrom(buffer, ref sender);
                if (sender is IPEndPoint endpoint && trustedAddress.Equals(endpoint.Address))
                    PublishSample(ParseSample(buffer, length));
            }
            catch (SocketException) when (stopping)
            {
                return; // Closing the socket interrupts Receive.
            }
            catch (ObjectDisposedException) when (stopping)
            {
                return;
            }
            catch (SocketException error) when (error.SocketErrorCode == SocketError.TimedOut ||
                error.SocketErrorCode == SocketError.WouldBlock)
            {
                // Freshness is checked independently of the socket timeout.
            }
            catch (SocketException error)
            {
                PublishSample(null);
                receiveError = error.Message;
                return;
            }
        }
    }

    private static SuitVitals ParseSample(byte[] data, int length)
    {
        try
        {
            JObject packet = JObject.Parse(PacketEncoding.GetString(data, 0, length), PacketSettings);
            if (!TryReadNumber(packet["OxygenPercent"], 100f, out float oxygen) ||
                !TryReadNumber(packet["HeartRateBpm"], float.MaxValue, out float heartRate))
                return null;

            return new SuitVitals { OxygenPercent = oxygen, HeartRateBpm = heartRate };
        }
        catch (JsonException)
        {
            return null;
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
    }

    private static bool TryReadNumber(JToken token, float maximum, out float result)
    {
        result = 0f;
        if (token == null || (token.Type != JTokenType.Integer && token.Type != JTokenType.Float))
            return false;

        double number = (double)token;
        if (!(number >= 0 && number <= maximum))
            return false;

        result = (float)number;
        return true;
    }

    // Caller holds sampleLock.
    private bool IsSampleCurrent(long now)
    {
        return latestPacketValid && now - receivedAt < StaleAfterTicks;
    }

    private void PublishSample(SuitVitals sample)
    {
        lock (sampleLock)
        {
            if (stopping)
                return;
            if (sample == null)
            {
                latestPacketValid = false;
                return;
            }

            long now = Stopwatch.GetTimestamp();
            if (sample.OxygenPercent < LowOxygenThreshold &&
                (!IsSampleCurrent(now) || vitals.OxygenPercent >= LowOxygenThreshold))
                lowOxygenEpisode++;

            vitals = sample;
            receivedAt = now;
            latestPacketValid = true;
            recentOxygen[historyNext] = sample.OxygenPercent;
            historyNext = (historyNext + 1) % recentOxygen.Length;
            historyCount = Math.Min(historyCount + 1, recentOxygen.Length);
        }
    }

    /// <summary>Returns the mean of the last ten valid samples, or NaN before the first valid sample.</summary>
    public float GetAverageOxygen()
    {
        lock (sampleLock)
        {
            if (historyCount == 0)
                return float.NaN;

            float total = 0f;
            for (int i = 0; i < historyCount; i++)
                total += recentOxygen[i];

            return total / historyCount;
        }
    }

    public void OnVoiceCommand(string command, float confidence)
    {
        if (!(confidence >= MinimumVoiceConfidence && confidence <= 1f) || command != "dismiss warning")
            return;

        lock (sampleLock)
        {
            // Acknowledge only the current low oxygen episode; faults remain visible.
            if (IsSampleCurrent(Stopwatch.GetTimestamp()) && vitals.OxygenPercent < LowOxygenThreshold)
                dismissedEpisode = lowOxygenEpisode;
        }
    }
}
