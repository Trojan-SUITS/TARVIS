# Containerized development

TARVIS uses Docker for the NASA TSS development simulator and GameCI's Linux Unity editor images for automated tests. Develop the Unity application using Unity 2022.3.62f1 on the host, as specified by its project settings.

The current repository has no standalone TARVIS API or backend. Add service-specific Dockerfiles under `services/` and a Compose service when an independent service is introduced.

## Install Docker

Install and launch [Docker Desktop for your platform](https://docs.docker.com/desktop/), or Docker Engine with the Compose plugin on Linux. Verify the installation:

```sh
docker version
docker compose version
```

Both the Docker client and server should appear in the version output.

## NASA telemetry simulator

The TSS container builds the native C server from the official [NASA SUITS TSS2027 repository](https://github.com/SUITS-Techteam/TSS2027). Its source revision is pinned in `services/tss/Dockerfile` so developers use the same implementation. The upstream repository is still evolving; review changes and verify client compatibility before updating the revision.

From the root of TARVIS:

```sh
cp .env.example .env
docker compose config
docker compose up --build --wait
```

Open http://127.0.0.1:14141 in a browser to access the TSS interface. Use the interface to configure a team and simulate peripheral state.

| Address or port | Purpose |
| --- | --- |
| `127.0.0.1:14141` TCP | Local browser interface |
| `127.0.0.1:14141` UDP | Team device and peripheral messages |
| UDP 14142–14151 | TSS team-instance sockets |
| `tss:14141` | TSS hostname and port for another Compose service |

For local Unity development, configure the project's TSS client to use the host address and UDP port 14141. TSS requires the team device to be assigned to a group through the web interface before telemetry subscriptions succeed.

For a HoloLens on the same development network, change `TSS_BIND_ADDRESS` in `.env` to the development computer's LAN IPv4 address or `0.0.0.0`, recreate the container, and use the computer's LAN IP in the HoloLens client. Docker Desktop may translate client IPs, which can affect TSS's IP-based device registration. Verify group assignment when connecting from external devices.

```sh
docker compose up -d
docker compose ps
docker compose logs -f tss
docker compose stop
docker compose down
```

Stopping preserves the container's working data; bringing the project down removes its disposable simulation state. Fresh containers start with the pinned upstream data.

## Unity editor and automated testing

The [Unity tests workflow](../../.github/workflows/unity-tests.yml) uses [GameCI's test runner](https://game.ci/docs/github/test-runner/) on a Linux GitHub-hosted runner. GameCI selects its editor image using `TARVIS/ProjectSettings/ProjectVersion.txt` and runs EditMode and PlayMode tests.

For the configured Personal license workflow, follow [GameCI activation](https://game.ci/docs/github/activation/) and add the `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` secrets in GitHub repository settings. Run the workflow manually from the Actions tab once it is present on the default branch. This keeps licensing setup and validation separate from the team's required PR checks until it has been verified.

Linux editor tests cover code that can execute there. HoloLens device interaction and the Windows UWP build require Windows build tooling and appropriate physical or simulated hardware. Use the host Unity editor for interactive development; no Unity license belongs in the Dockerfile or committed environment files.

## Troubleshooting

- Docker daemon unavailable — start Docker Desktop and retry `docker version`.
- Port already allocated — stop the conflicting TSS instance or service before starting Compose.
- TSS container unhealthy — inspect `docker compose logs tss` and test the browser endpoint.
- HoloLens cannot connect — confirm the LAN address, local firewall, UDP port and group assignment.
- GameCI activation or compilation failure — inspect the workflow logs and verify the matching Unity license, editor version, and Linux compatibility of the project packages.

The [TSS container smoke test](../../.github/workflows/tss-container.yml) builds the image on a clean Linux runner, checks the HTTP interface and validates an initial UDP acknowledgement. It can be triggered manually or by a pull request that modifies the container setup.
