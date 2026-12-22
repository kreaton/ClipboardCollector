# ClipboardCollector

[![Release](https://img.shields.io/github/v/release/kreaton/ClipboardCollector)](https://github.com/kreaton/ClipboardCollector/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
![Windows](https://img.shields.io/badge/platform-Windows-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![WPF](https://img.shields.io/badge/UI-WPF-lightgrey)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/ClipboardCollector?style=flat&logo=github&color=yellow)](https://github.com/kreaton/ClipboardCollector/stargazers)

⭐ If ClipboardCollector earns a place on your machine, [star it on GitHub](https://github.com/kreaton/ClipboardCollector) — it's free, made by one developer, and stars are how other people find it. I'd also be grateful if you <a href="https://www.buymeacoffee.com/phejndorf"><img src="https://img.shields.io/badge/buy%20me%20a%20coffee-FFDD00?style=flat&logo=buymeacoffee&logoColor=black" alt="buy me a coffee ☕" align="top"></a> to show your appreciation.

⬇️ **[Download the installer](https://github.com/kreaton/ClipboardCollector/releases/latest/download/ClipboardCollector-win-Setup.exe)** · [How to install](#install)

![ClipboardCollector: copy as you go and keep it all in one document](images/banner.png)

**Gather everything you copy into one document.**

ClipboardCollector is made for saving answers from AI chats in the browser, but it works with text copied from anywhere. Copy as you go, then edit the result and save it as Markdown or export it as a PDF.

## Install

**[Download the installer](https://github.com/kreaton/ClipboardCollector/releases/latest/download/ClipboardCollector-win-Setup.exe)** and run it. If your PC doesn't have the .NET 10 Desktop Runtime yet, the installer adds it.

The installer isn't code-signed and not many people have downloaded it yet, so expect warnings along the way.

The [illustrated install guide](https://kreaton.github.io/WindowsApps/#install) shows each step, and also covers [other blockers](https://kreaton.github.io/WindowsApps/#blocked) such as Smart App Control, antivirus and work PCs.

**You only need to install it once: the app updates itself.** It checks for a newer version each time it starts, downloads it in the background and installs it when you close the app.

## How to use it

1. Start ClipboardCollector. Auto-capture is on from the start.
2. Copy text anywhere in Windows. Each copy is added to the end of the document, with a line separating it from the previous entry.
3. Edit the text if you like, and turn on **Preview** to see it formatted as you type.
4. Save the document, or export it as a PDF.

> **Auto-capture adds everything you copy, including passwords.** Pause it with Ctrl+Shift+A before you copy anything you don't want in the document.

## Shortcuts

| Action | Shortcut |
| --- | --- |
| Turn auto-capture on or off | Ctrl+Shift+A |
| Add the clipboard as a new entry, even while paused | Ctrl+Shift+V |
| Keep the window on top | Ctrl+Shift+T |
| Show or hide the preview | Ctrl+Shift+P |
| Export as PDF | Ctrl+P |
| New / Open / Save / Save as | Ctrl+N / Ctrl+O / Ctrl+S / Ctrl+Shift+S |

Plain Ctrl+V still pastes at the cursor as usual. Everything is also in the **File**, **Edit**, **View** and **Help** menus.

## Good to know

- Text you copy from ClipboardCollector itself is never captured.
- If a "copy" button fires twice within a second, the text is only added once.
- The app asks before discarding unsaved changes. A `●` in the title bar means there are some.
- The app follows the Windows light or dark setting. PDFs are always light.
- Links in the preview open in your browser. HTML in the text is shown as plain text and never run.
- Your settings, window position and last folder are remembered in `%LocalAppData%\ClipboardCollector\settings.json`.
- The version is at the bottom right of the window. Hover over it, or open **Help → About**, to see the build time and commit.

---

## For developers

The app is built with WPF on .NET 10, using the built-in Fluent theme. [Markdig](https://github.com/xoofx/markdig) turns the Markdown into HTML, and the Edge WebView2 runtime that comes with Windows 11 shows and prints it. Installs and updates use [Velopack](https://velopack.io).

To run it from source, you need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```powershell
dotnet run --project ClipboardCollector
```

### Releases

Every push to `main` builds the app on GitHub Actions and publishes a new release (`.github/workflows/release.yml`). To push without releasing, add `[skip ci]` to the commit message. You can also start a release by hand from the repository's Actions tab, or run `ClipboardCollector\BuildRelease.ps1` locally. Add `-LocalOnly` to build without uploading.

The repository must stay public, because the update check reads its releases without logging in.

### Versioning

Versions look like **1.0.42**, and the full build reads like `v1.0.42 · 2026-11-03 19:30 · 30711c7` (version · build time · commit).

- **Major.Minor** is set by hand with `<MajorMinor>` in [`Directory.Build.props`](Directory.Build.props). Raise it for bigger changes.
- **The last number** is worked out by `BuildRelease.ps1`: one higher than the latest release with the same Major.Minor, or 0 for the first. It's passed to the build as `-p:BuildNumber=…`, and local builds use 0.
- **The commit** is added by the .NET SDK from git. The build time is stamped in by `Directory.Build.props`, and `ClipboardCollector/BuildInfo.cs` puts it all together.

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/ClipboardCollector/blob/changelog/CHANGELOG.md) for what changed in each release. It is rebuilt from the commit history after every release (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

ClipboardCollector is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
