## What and why

## Checklist

- [ ] `dotnet test tests/Jellyfin.Plugin.ContinueWatching.Core.Tests` passes, and there's a test that fails without this change
- [ ] New rules live in Core, not the plugin shell
- [ ] Every endpoint still goes through `RowRequest.TargetUser` (non-admins see only their own data)
- [ ] README updated if behaviour or an endpoint changed
