---
category: fixed
audience: users, operators
area: shares
action: none
breaking: false
---
Uploads from aliased shares (`[Alias]/path`) are no longer rejected with `File not shared`; upload and mesh chunk requests now check files against each share's local path and ignore excluded directories.
