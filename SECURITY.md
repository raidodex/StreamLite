# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.0.x` | Yes (current: `v1.0.1`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Release Checksums (v1.0.1)

- **`StreamLite-v1.0.1-win-x64.zip`** (`513,774` bytes)
  - SHA-256: `0A3680F2A7A5EE5B07C4A5473AB796DAF2A5AFB22CEE7F8FABA76A896D77128A`
  - VirusTotal: https://www.virustotal.com/gui/file/0a3680f2a7a5ee5b07c4a5473ab796daf2a5afb22cee7f8faba76a896d77128a
- **`StreamLite.exe`** (`313,856` bytes)
  - SHA-256: `743950AA019499F8E82E4B02FDAEE9155BE92B3250C23E1E5725CB78E3ADA162`
  - VirusTotal: https://www.virustotal.com/gui/file/743950aa019499f8e82e4b02fdaee9155be92b3250c23e1e5725cb78e3ada162

*(Release executables are currently unsigned open-source builds; SmartScreen may show "Unknown publisher". You can verify hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
