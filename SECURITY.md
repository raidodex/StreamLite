# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.2.x` | Yes (current target: `v1.2.1`; prior release: `v1.2.0`) |

## Security & DRM Boundaries

- **Zero DRM Bypasses & Zero Spoofing:** StreamLite does not patch, hook, inject into, or circumvent Encrypted Media Extensions (`EME`), PlayReady `SL3000`, Widevine, or HDCP in Pure DRM mode (`PureDrm = true` by default). Hardware DRM runs strictly through official Microsoft Edge / WebView2 binaries installed on Windows.
- **Zero Kernel Drivers:** StreamLite installs no kernel drivers (`WinRing0.sys` or custom `.sys`) and runs cleanly with Standard User privileges, Microsoft Defender, Secure Boot, and HVCI Memory Integrity enabled.
- **Single-File Auditable Source:** All C# logic lives cleanly in [StreamLite.cs](StreamLite.cs) and builds via Windows' built-in `.NET Framework 4.x` compiler (`csc.exe`).

## Executable Checksum (v1.2.1)

See `SHA256SUMS.txt` alongside the release archive for the exact `StreamLite-v1.2.1-win-x64.zip` archive size and SHA-256 checksum.

- **`StreamLite.exe`** (`356,352` bytes)
  - SHA-256: `44F6C93A4A521F9C9EFA7642A158F8F7912896DB5A6B45B0A41E7CA6FB0C1A25`

*(New or unsigned downloads may trigger Windows Defender SmartScreen warnings; SmartScreen depends on publisher and file-hash reputation, and unsigned executables cannot accumulate publisher certificate reputation. Verify the published SHA-256 hashes above or compile straight from source via `build_streamlite.ps1`.)*

## Reporting a Vulnerability

Please report security issues privately via **GitHub Security Advisories**:
- https://github.com/raidodex/StreamLite/security/advisories/new
