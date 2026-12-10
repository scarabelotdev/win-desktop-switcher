# win-desktop-switcher

Single-file C# Win32 virtual desktop switcher for Windows 10 (`src/DesktopSwitcher.cs`). Uses P/Invoke (`user32.dll`, `gdi32.dll`) and `IVirtualDesktopManagerInternal` / `IVirtualDesktopPinnedApps` COM interfaces directly — no external libraries.

Compiles to ~18 KB with the built-in Windows .NET Framework `csc.exe` (or with `.NET 10 SDK`) and idles under 8 MB RAM.

## What It Provides

- Floating double-buffered top pill bar (`dk1 | dk2 | dk3 ...`) with left-click desktop jump, mouse-wheel switching, right-click drag positioning (persisted to `bar_pos.txt`), and right double-click reset to top center.
- 27 global Win32 hotkeys (`RegisterHotKey`) for switching desktops, sending/moving the foreground window, and pinning windows across all desktops.
- Built-in GDI shortcut cheat sheet (`Ctrl+Alt+H` or `Ctrl+Alt+Numpad /`).
- Automatic COM proxy re-acquisition if `explorer.exe` restarts.

## Hotkeys

| Shortcut | Action |
| :--- | :--- |
| `Ctrl + Alt + 1..4` (top row or Numpad) | Switch directly to desktop `dk1..dk4` |
| `Ctrl + Alt + Left / Right` | Previous / next desktop |
| `Ctrl + Alt + Shift + 1..4` | Send active window to desktop (stay on current desktop) |
| `Win + Alt + Numpad 1..4` | Move active window and switch to that desktop |
| `Ctrl + Alt + Numpad *` | Pin / unpin active window on all desktops |
| `Ctrl + Alt + 0` (or Numpad `0`) | Hide / show the floating top bar |
| `Ctrl + Alt + H` (or Numpad `/`) | Toggle shortcut overlay |

## Build

Prebuilt `WinDesktopSwitcher.exe` from GitHub Actions is attached under [Releases](https://github.com/scarabelotdev/win-desktop-switcher/releases).

```powershell
git clone https://github.com/scarabelotdev/win-desktop-switcher.git
cd win-desktop-switcher

# Zero-SDK build using built-in Windows csc.exe (~18 KB)
.\build.ps1 -FrameworkCsc
.\dist\WinDesktopSwitcher.exe

# Or build with .NET 10 SDK
.\build.ps1
```

Run `.\dist\WinDesktopSwitcher.exe --test` to verify window creation and COM desktop enumeration without staying resident.

## Caveats

- The COM interface GUIDs at the bottom of `src/DesktopSwitcher.cs` target **Windows 10 (1809–22H2, builds 17763–19045)**. Running on Windows 11 requires updating the `IVirtualDesktopManagerInternal` GUID and vtable to match your Windows 11 build.
- Hotkey conflicts with other tools are logged to `desktop_switcher.log` next to the executable.

## License

MIT — see [LICENSE](LICENSE).
