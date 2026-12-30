---
category: fixed
audience: users
area: downloads
action: none
breaking: false
---
Cancelling a download during enqueue keeps it cancelled even if the peer reports failure later. The transfer no longer briefly returns to the local queue and accepts a second cancellation.
