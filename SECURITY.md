# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.1.x` | Yes (current: `v1.1.0`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Release Checksums (v1.1.0)

- **`StreamLite-v1.1.0-win-x64.zip`** (`516,780` bytes)
  - SHA-256: `FCAB28DEEDCB81211DF9DABC34F90C38DA11891A3F2CDB2326C998166E840C7A`
  - VirusTotal: https://www.virustotal.com/gui/file/fcab28deedcb81211df9dabc34f90c38da11891a3f2cdb2326c998166e840c7a
- **`StreamLite.exe`** (`322,048` bytes)
  - SHA-256: `BDF9B7E6A0997C3A67C770ACC8466951BFAEED5EC595290D65B2909EB252C217`
  - VirusTotal: https://www.virustotal.com/gui/file/bdf9b7e6a0997c3a67c770acc8466951bfaeed5ec595290d65b2909eb252c217

*(Release executables are currently unsigned open-source builds; SmartScreen may show "Unknown publisher". You can verify hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
