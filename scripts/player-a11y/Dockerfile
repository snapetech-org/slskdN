# Keep Playwright's browsers and Linux libraries matched to the repo's pinned
# @playwright/test version. The E2E harness also launches ASP.NET net11.0 nodes.
FROM mcr.microsoft.com/dotnet/aspnet:11.0.1-resolute@sha256:ec42ae2b180bd5ac1bb71d9aa746edacde13428a75ebc4d859917742a63edc30 AS aspnet-runtime
FROM mcr.microsoft.com/playwright:v1.65.1-noble@sha256:1507cbfc550a63a6b7396791ca4f00df17beb56342d2447b3f106c306f525579

COPY --from=aspnet-runtime /usr/share/dotnet /usr/share/dotnet
ENV PATH="/usr/share/dotnet:${PATH}"

RUN apt-get update \
  && DEBIAN_FRONTEND=noninteractive apt-get install --yes --no-install-recommends \
    at-spi2-core \
    dbus-x11 \
    espeak-ng \
    ffmpeg \
    iproute2 \
    orca \
    pulseaudio \
    pulseaudio-utils \
    speech-dispatcher \
    speech-dispatcher-espeak-ng \
    x11-xkb-utils \
    && rm -rf /var/lib/apt/lists/*

USER pwuser

CMD ["sleep", "infinity"]
