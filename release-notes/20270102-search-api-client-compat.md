---
category: fixed
audience: users, operators
area: search
action: none
breaking: false
---
The search API now accepts `SearchTimeout` in milliseconds from upstream slskd clients such as Lidarr/Tubifarry (values of 1000 or more are treated as milliseconds; smaller values remain seconds), and `DELETE /api/v0/searches/{id}` is now idempotent, returning 204 when the search is already gone so clients no longer log spurious 404 errors during cleanup.
