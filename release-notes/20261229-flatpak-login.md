---
category: security
audience: users, operators
area: packaging
action: Read the password from the Flatpak configuration. Set a unique password in any imported configuration before starting the app.
breaking: true
---
The Flatpak launcher now creates a private configuration with a random, persistent Web UI password for new profiles. Existing configuration files are preserved. The launcher limits Web UI access to local HTTP even for migrated profiles. The build checks the runtime and Web UI in the pinned archive and reports bundle export failures.
