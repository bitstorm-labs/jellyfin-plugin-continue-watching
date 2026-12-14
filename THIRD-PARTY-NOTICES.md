# Third-party notices

Continue Watching is MIT-licensed (see [LICENSE](LICENSE)). The release zip
contains only `Jellyfin.Plugin.ContinueWatching.dll` and
`Jellyfin.Plugin.ContinueWatching.Core.dll`; no third-party code or data ships
inside it. The plugin contacts no outside service: it reads only what your
Jellyfin server already knows. It builds on the projects below, each under its
own license, and none of them endorses this plugin.

## Software

| Project | How Continue Watching uses it | License |
|---|---|---|
| [Jellyfin](https://github.com/jellyfin/jellyfin) | Host server. The plugin compiles against the `Jellyfin.Controller` NuGet package (12.1.0) and runs inside Jellyfin, which supplies it and its dependencies at runtime. | GPL-2.0 |
| [.NET](https://github.com/dotnet/runtime) | Runtime and SDK | MIT |

Used only to build and test (not shipped):

| Package | License |
|---|---|
| [xUnit.net](https://github.com/xunit/xunit) (`xunit`, `xunit.runner.visualstudio`) | Apache-2.0 |
| [Microsoft.NET.Test.Sdk](https://github.com/microsoft/vstest) | MIT |
| [coverlet.collector](https://github.com/coverlet-coverage/coverlet) | MIT |

CI uses these GitHub Actions, all MIT-licensed and pinned to commit SHAs:
[actions/checkout](https://github.com/actions/checkout),
[actions/setup-dotnet](https://github.com/actions/setup-dotnet),
[actions/create-github-app-token](https://github.com/actions/create-github-app-token),
[actions/upload-artifact](https://github.com/actions/upload-artifact),
[actions/download-artifact](https://github.com/actions/download-artifact),
[softprops/action-gh-release](https://github.com/softprops/action-gh-release) and
[dependabot/fetch-metadata](https://github.com/dependabot/fetch-metadata).
