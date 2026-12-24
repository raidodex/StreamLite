# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.0.x` | Yes (current: `v1.0.0`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Release Checksums (v1.0.0)

- **`StreamLite-v1.0.0-win-x64.zip`** (`505,472` bytes)
  - SHA-256: `078CACF6765C77B66F06855A45C2337FCBD642B96E93B9FAA259A1533C881DEE`
  - VirusTotal: https://www.virustotal.com/gui/file/078cacf6765c77b66f06855a45c2337fcbd642b96e93b9faa259a1533c881dee
- **`StreamLite.exe`** (`270,848` bytes)
  - SHA-256: `5AC45A7AEBB1869E42E3F2037172437CCBFF68121FBC0C009D3D359FC96EB7D8`
  - VirusTotal: https://www.virustotal.com/gui/file/5ac45a7aebb1869e42e3f2037172437ccbff68121fbc0c009d3d359fc96eb7d8

*(Release executables are currently unsigned open-source builds; SmartScreen may show "Unknown publisher". You can verify hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
