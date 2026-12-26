# Contributing to StreamLite

Thank you for helping keep Windows streaming lean, crisp, DRM-compliant, and gentle on battery life.

## Engineering Rules

1. **Zero DRM Bypasses / Zero Spoofing:**
   StreamLite never injects JS user-agent spoofs, never intercepts/modifies Encrypted Media Extensions (`EME`) calls in Pure DRM mode, and never bypasses HDCP or DRM restrictions. Hardware PlayReady `SL3000` works exclusively through Microsoft's sanctioned Edge / WebView2 pipeline.
2. **One Engine Active & iGPU `D3` Discipline:**
   When docked to Edge (`AutoDockDrm`), the WebView2 surface is disposed completely so only one browser engine exists. Both engines force `--use-adapter-luid` + `--disable-vulkan --use-angle=d3d11` + `UserGpuPreferences` so discrete GPUs remain in `D3` sleep (never falsely assuming PnP `D3` equals measured `0 W` without independent telemetry).
3. **Self-Contained `.NET Framework 4.x` (`csc.exe`) Compilation:**
   Keep `StreamLite.cs` compatible with C# 5.0 (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`) with zero Visual Studio project dependencies.
4. **Power Verification Before Claims:**
   Measure live DC discharge watts, CPU%, and GPU `VideoDecode` utilization with [scripts/bench_watts.ps1](scripts/bench_watts.ps1) and run `--verify` / `--verify-dock` before claiming improvements.
