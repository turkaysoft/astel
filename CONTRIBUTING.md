# Contributing to Astel

## Start here

| What you want to do | Where to go |
| --- | --- |
| **Report a bug or propose a concrete change** | [Open an issue](https://github.com/turkaysoft/astel/issues/new/choose). Search for duplicates and link related discussions. |
| **Ask a question or share an early idea** | Use [Q&A](https://github.com/turkaysoft/astel/discussions/categories/q-a) for troubleshooting and [Ideas](https://github.com/turkaysoft/astel/discussions/categories/ideas) for feedback. |
| **Contribute a translation** | Follow the [translation guide](https://github.com/turkaysoft/astel/discussions/3) for AI-assisted drafts. Review every translated entry before submitting. |
| **Report a vulnerability** | Follow the [security policy](SECURITY.md) and report it privately. |

## Title conventions

Use a concise English title with one prefix.

| Where | Prefixes |
| --- | --- |
| Issues and Discussions | `[Bug]`, `[Request]`, `[Question]`, `[Feedback]`, `[Announcement]`, `[Roadmap]`, `[Internal]` |
| Pull requests | `[Fix]`, `[Feature]`, `[Translation]`, `[Docs]`, `[Maintenance]` |

Reserve `[Internal]` for maintainer-owned work. For example: `[Bug] Vault fails to open` or `[Fix] Handle vault-open errors`.

## Build and submit

Use Windows with Visual Studio or Visual Studio Build Tools, the .NET desktop development tools, and the .NET Framework 4.8.1 targeting pack. Open `Astel/Astel.sln` in Visual Studio, or run these commands from a Visual Studio Developer Command Prompt in the repository root:

```bat
msbuild Astel\Astel.sln /m /p:Configuration=Release /p:Platform=x64
msbuild Astel\Astel.sln /m /p:Configuration=Release /p:Platform=ARM64
```

| Step | What to do |
| --- | --- |
| **Build** | Find the executables in `Astel/bin/x64/Release/` and `Astel/bin/ARM64/Release/`. For local ARM64 testing, copy the shared `a_langs/` folder next to `Astel.exe`. Translations are tracked in `Astel/bin/x64/Release/a_langs/`. |
| **Test** | Run the executable for your architecture and check the screens or features you changed. |
| **Submit** | Work on a branch and open a focused pull request against `main`. Say what you tested, on which platform, and what remains untested. |

Before sharing screenshots or diagnostic reports, check the contents and filenames for personal or device identifiers.

## Release checklist

| Check | What to verify |
| --- | --- |
| **Builds** | Build x64 and ARM64. Smoke-test each on matching Windows hardware where available. |
| **ZIP contents** | Include `Astel_x64.exe` and `Astel_arm64.exe` next to one shared `a_langs/` folder containing `English.ini`. |
| **Checksum** | Verify the final ZIP and record its SHA-256 in the release notes. Recheck the checksum whenever the uploaded ZIP is replaced. |
