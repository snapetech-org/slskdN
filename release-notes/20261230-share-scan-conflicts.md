---
category: fixed
audience: users, operators
area: shares
action: none
breaking: false
---
When a share scan is already running, requesting another scan now reports the conflict. API clients receive HTTP 409 for a busy scanner and HTTP 200 for an accepted request. The current scan continues.
