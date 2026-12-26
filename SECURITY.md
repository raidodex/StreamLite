# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.1.x` | Yes (current: `v1.1.1`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Release Checksums (v1.1.1)

- **`StreamLite-v1.1.1-win-x64.zip`** (`516,916` bytes)
  - SHA-256: `918E11AFC156F0C0F57560A2F74E9DDA8609AA56567509433F31ED9EF4AA004C`
  - VirusTotal lookup: https://www.virustotal.com/gui/file/918e11afc156f0c0f57560a2f74e9dda8609aa56567509433f31ed9ef4aa004c
- **`StreamLite.exe`** (`322,560` bytes)
  - SHA-256: `B84FCBAAE29D51F1D83BFE747EF1670A1F1D3E6039572D977EEC2AF249A1F238`
  - VirusTotal lookup: https://www.virustotal.com/gui/file/b84fcbaae29d51f1d83bfe747ef1670a1f1d3e6039572d977eec2af249a1f238

*(Release executables are currently unsigned open-source builds; SmartScreen may show "Unknown publisher". You can verify hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
