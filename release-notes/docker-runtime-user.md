---
category: security
audience: operators
area: docker
action: Replace PUID and PGID with the corresponding numeric Docker user, or set Docker user to 0:0 to retain legacy identity remapping.
breaking: true
---
The standard image and optional media images start as an unprivileged user. Existing bind mounts must be accessible to the selected UID and GID before the container starts.
