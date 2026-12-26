# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.2.x` | Yes (current: `v1.2.0`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Release Checksums (v1.2.0)

- **`StreamLite-v1.2.0-win-x64.zip`** (`524,833` bytes)
  - SHA-256: `E5094DD15E62D1CA8B9B8441853733B6F17C8133B4A6FDA777888CC548C7F32D`
  - VirusTotal lookup: https://www.virustotal.com/gui/file/e5094dd15e62d1ca8b9b8441853733b6f17c8133b4a6fda777888cc548c7f32d
- **`StreamLite.exe`** (`351,232` bytes)
  - SHA-256: `F0C7723E8851021DDD2B9A3DC232447E68A72E9253C5201744DD8EDAC845F6B0`
  - VirusTotal lookup: https://www.virustotal.com/gui/file/f0c7723e8851021ddd2b9a3dc232447e68a72e9253c5201744dd8edac845f6b0

*(Release executables are currently unsigned open-source builds; SmartScreen may show "Unknown publisher". You can verify hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
