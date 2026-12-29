FROM debian:bookworm-slim@sha256:8fc23199a66929a35c183c2592c022cd5a99f07fd512fc0e1b9cee4b7329fe2c AS base

FROM base AS build
ARG TSS_REVISION=0fa19a49968ef3cb89b9950aca588f0a6d217b10

RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates git gcc libc6-dev \
    && mkdir -p /opt/tss \
    && git init /tmp/tss-source \
    && git -C /tmp/tss-source fetch --depth 1 https://github.com/SUITS-Techteam/TSS2027.git "${TSS_REVISION}" \
    && git -C /tmp/tss-source archive --output=/tmp/tss-source/source.tar FETCH_HEAD \
    && tar -xf /tmp/tss-source/source.tar -C /opt/tss \
    && rm -rf /tmp/tss-source /var/lib/apt/lists/*

WORKDIR /opt/tss
RUN sh build.bat

FROM base AS runtime

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && groupadd --system tss \
    && useradd --system --gid tss tss

WORKDIR /opt/tss
COPY --from=build --chown=tss:tss /opt/tss/server.exe ./server.exe
COPY --from=build --chown=tss:tss /opt/tss/frontend ./frontend
COPY --from=build --chown=tss:tss /opt/tss/data ./data
COPY --from=build --chown=tss:tss /opt/tss/src/lib/simulation/config ./src/lib/simulation/config

USER tss
EXPOSE 14141/tcp 14141-14151/udp
CMD ["./server.exe"]
