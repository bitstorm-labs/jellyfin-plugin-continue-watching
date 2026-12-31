# Contributing

Thanks for helping. Bug reports, fixes and ideas are all welcome.

## Reporting a bug

Open an [issue](https://github.com/bitstorm-labs/jellyfin-plugin-continue-watching/issues/new/choose) with your plugin and Jellyfin versions,
how Jellyfin is installed (Docker, Linux package, Windows...), which client
showed the row, and the `Jellyfin.Plugin.ContinueWatching` lines from the
Jellyfin log. If the row is in the wrong order, say which items you expected
where. Please remove your server address, user names and any API keys before
posting.

## Code changes

1. Fork, branch, and keep the change focused on one thing.
2. Build and test. The Core tests need the .NET 9 or 10 SDK; the plugin and its
   own tests need .NET 10 because `Jellyfin.Controller` 12.1.0 is net10.0 only:
   ```bash
   dotnet test tests/Jellyfin.Plugin.ContinueWatching.Core.Tests
   dotnet test tests/Jellyfin.Plugin.ContinueWatching.Tests
   dotnet build src/Jellyfin.Plugin.ContinueWatching -c Release -warnaserror
   ```
3. Put rules in `Jellyfin.Plugin.ContinueWatching.Core`, not the plugin shell,
   and add a test that fails without your change. The tests say *why* each rule
   exists; read the nearby ones before changing behaviour.
4. Open a pull request against `main` describing what changed and why. CI must
   pass.

House rules the code relies on:

- A non-admin only ever reads or changes their own row and hidden list
  (`RowRequest.TargetUser`). Every endpoint goes through it.
- Items come from queries scoped to the user, so the row never shows something
  their library access hides.
- The hide rule (`HideRule`) is shared with the Sashimi clients' local
  fallback. Change both together.
- The response keeps the shape of Jellyfin's `/Users/{id}/Items/Resume`.

By contributing you agree your contribution is licensed under the
[MIT License](LICENSE) and that you'll follow the [Code of Conduct](CODE_OF_CONDUCT.md).
