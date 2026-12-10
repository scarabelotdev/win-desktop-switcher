using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace DesktopSwitcher
{
    static class Program
    {
        // Window Messages
        private const uint WM_DESTROY = 0x0002;
        private const uint WM_PAINT = 0x000F;
        private const uint WM_SETCURSOR = 0x0020;
        private const uint WM_MOUSEACTIVATE = 0x0021;
        private const uint WM_TIMER = 0x0113;
        private const uint WM_MOUSEMOVE = 0x0200;
        private const uint WM_LBUTTONDOWN = 0x0201;
        private const uint WM_RBUTTONDOWN = 0x0204;
        private const uint WM_RBUTTONUP = 0x0205;
        private const uint WM_RBUTTONDBLCLK = 0x0206;
        private const uint WM_MOUSEWHEEL = 0x020A;
        private const uint WM_MOUSELEAVE = 0x02A3;
        private const uint WM_HOTKEY = 0x0312;

        private const int MA_NOACTIVATE = 3;
        private const uint CS_DBLCLKS = 0x0008;
        private const uint TME_LEAVE = 0x00000002;
        private const int IDC_HAND = 32649;
        private const int IDC_ARROW = 32512;

        // Hotkey Modifiers
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint MOD_NOREPEAT = 0x4000;

        // Virtual Keys (Numpad + Top Row + Arrows + Help)
        private const uint VK_LEFT = 0x25;
        private const uint VK_RIGHT = 0x27;
        private const uint VK_0 = 0x30;
        private const uint VK_1 = 0x31;
        private const uint VK_2 = 0x32;
        private const uint VK_3 = 0x33;
        private const uint VK_4 = 0x34;
        private const uint VK_H = 0x48;
        private const uint VK_NUMPAD0 = 0x60;
        private const uint VK_NUMPAD1 = 0x61;
        private const uint VK_NUMPAD2 = 0x62;
        private const uint VK_NUMPAD3 = 0x63;
        private const uint VK_NUMPAD4 = 0x64;
        private const uint VK_MULTIPLY = 0x6A; // Numpad *
        private const uint VK_DIVIDE = 0x6F;   // Numpad /

        // Hotkey IDs
        private const int ID_SWITCH_BASE = 1001;     // 1001..1004: Ctrl+Alt+Numpad1..4
        private const int ID_SWITCH_TOP_BASE = 1101; // 1101..1104: Ctrl+Alt+1..4 (top row)
        private const int ID_SEND_BASE = 2001;       // 2001..2004: Ctrl+Alt+Shift+Numpad1..4
        private const int ID_SEND_TOP_BASE = 2101;   // 2101..2104: Ctrl+Alt+Shift+1..4 (top row)
        private const int ID_MOVEFOLLOW_BASE = 3001; // 3001..3004: Win+Alt+Numpad1..4
        private const int ID_PIN_TOGGLE = 4001;      // 4001: Ctrl+Alt+Numpad*
        private const int ID_BAR_TOGGLE = 4002;      // 4002: Ctrl+Alt+Numpad0
        private const int ID_BAR_TOGGLE_TOP = 4003;  // 4003: Ctrl+Alt+0 (top row)
        private const int ID_HELP_TOGGLE_H = 4004;   // 4004: Ctrl+Alt+H
        private const int ID_HELP_TOGGLE_DIV = 4005; // 4005: Ctrl+Alt+Numpad/
        private const int ID_SWITCH_LEFT = 4006;     // 4006: Ctrl+Alt+Left
        private const int ID_SWITCH_RIGHT = 4007;    // 4007: Ctrl+Alt+Right

        // Window Styles & Constants
        private const uint WS_POPUP = 0x80000000;
        private const uint WS_EX_TOPMOST = 0x00000008;
        private const uint WS_EX_TRANSPARENT = 0x00000020;
        private const uint WS_EX_TOOLWINDOW = 0x00000080;
        private const uint WS_EX_LAYERED = 0x00080000;
        private const uint WS_EX_NOACTIVATE = 0x08000000;
        private const uint LWA_ALPHA = 0x00000002;
        private const int SW_HIDE = 0;
        private const int SW_SHOWNOACTIVATE = 4;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SPI_GETWORKAREA = 0x0030;
        private const uint GA_ROOTOWNER = 3;
        private const int SM_CXSCREEN = 0;
        private const int SM_CYSCREEN = 1;

        // Timers
        private const int PILL_TIMER_ID = 1;
        private const int SYNC_TIMER_ID = 2;
        private const uint PILL_DURATION_MS = 850;
        private const uint SYNC_INTERVAL_MS = 450;

        // Pill Layout
        private const int PILL_HEIGHT = 36;
        private const int PILL_RADIUS = 16;
        private const int PILL_MARGIN = 18;

        // Top Bar Layout
        private const int BAR_HEIGHT = 26;
        private const int BAR_RADIUS = 13;
        private const int BAR_TOP_Y = 3;
        private const int BAR_PAD_X = 5;
        private const int BAR_PAD_Y = 3;
        private const int CHIP_WIDTH = 38;
        private const int CHIP_GAP = 4;
        private const int CHIP_RADIUS = 9;

        // Help Overlay Layout
        private const int HELP_WIDTH = 504;
        private const int HELP_HEIGHT = 490;
        private const int HELP_RADIUS = 16;

        // GDI Constants
        private const int DT_LEFT = 0x00000000;
        private const int DT_CENTER = 0x00000001;
        private const int DT_VCENTER = 0x00000004;
        private const int DT_SINGLELINE = 0x00000020;
        private const int DT_CALCRECT = 0x00000400;
        private const int TRANSPARENT = 1;
        private const int PS_SOLID = 0;
        private const int FW_SEMIBOLD = 600;
        private const int FW_BOLD = 700;
        private const int CLEARTYPE_QUALITY = 5;
        private const int SRCCOPY = 0x00CC0020;

        private static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string LogPath = Path.Combine(BaseDir, "desktop_switcher.log");
        private static readonly string BarPosPath = Path.Combine(BaseDir, "bar_pos.txt");

        // Pill state
        private static IntPtr _pillHwnd = IntPtr.Zero;
        private static IntPtr _pillFont = IntPtr.Zero;
        private static string _pillText = string.Empty;
        private static uint _pillAccentColor = 0x00E6A85C;
        private static WndProcDelegate _pillWndProcKeepAlive;

        // Top Bar state
        private static IntPtr _barHwnd = IntPtr.Zero;
        private static IntPtr _barFontNormal = IntPtr.Zero;
        private static IntPtr _barFontActive = IntPtr.Zero;
        private static IntPtr _cursorHand = IntPtr.Zero;
        private static IntPtr _cursorArrow = IntPtr.Zero;
        private static WndProcDelegate _barWndProcKeepAlive;

        // Help Overlay state
        private static IntPtr _helpHwnd = IntPtr.Zero;
        private static IntPtr _helpFontTitle = IntPtr.Zero;
        private static IntPtr _helpFontSection = IntPtr.Zero;
        private static IntPtr _helpFontKey = IntPtr.Zero;
        private static IntPtr _helpFontDesc = IntPtr.Zero;
        private static IntPtr _helpFontHint = IntPtr.Zero;
        private static bool _helpVisible = false;
        private static WndProcDelegate _helpWndProcKeepAlive;

        private static int _desktopCount = 2;
        private static int _currentDesktopIndex = 0;
        private static Guid _currentDesktopId = Guid.Empty;
        private static int _hoveredChip = -1;
        private static bool _trackingLeave = false;
        private static bool _barVisible = true;
        private static bool _isDragging = false;
        private static int _dragOffsetX = 0;
        private static int _dragOffsetY = 0;
        private static bool _hasCustomBarPos = false;
        private static int _customBarX = 0;
        private static int _customBarY = BAR_TOP_Y;

        // Cached COM proxy on STA thread (auto-reacquired if explorer restarts)
        private static IVirtualDesktopManagerInternal _cachedMgr = null;

        private static readonly uint[] NumpadKeys = { VK_NUMPAD1, VK_NUMPAD2, VK_NUMPAD3, VK_NUMPAD4 };
        private static readonly uint[] TopRowKeys = { VK_1, VK_2, VK_3, VK_4 };

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length > 0 && string.Equals(args[0], "--test", StringComparison.OrdinalIgnoreCase))
            {
                return RunSelfTest();
            }

            bool createdNew;
            using (var mutex = new Mutex(true, "Local\\WinDesktopSwitcher_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    return 0;
                }

                LoadBarPosition();

                if (!CreatePillWindow() || !CreateTopBarWindow() || !CreateHelpWindow())
                {
                    Log("ERROR: Failed to create Win32 windows.");
                    DestroyAllResources();
                    return 1;
                }

                int totalExpected = 27;
                int registered = RegisterAllHotkeys(_pillHwnd);
                if (registered == 0)
                {
                    Log("ERROR: No hotkeys could be registered. Exiting.");
                    DestroyAllResources();
                    return 1;
                }

                SyncDesktopState(true);
                ShowTopBar(true);
                SetTimer(_barHwnd, SYNC_TIMER_ID, SYNC_INTERVAL_MS, IntPtr.Zero);

                Log(string.Format(
                    "Started v4. Registered {0}/{1} hotkeys | TopBar=ON (dk1..dk{2}, active=dk{3}).",
                    registered, totalExpected, _desktopCount, _currentDesktopIndex + 1));

                try
                {
                    MSG msg;
                    while (GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
                    {
                        TranslateMessage(ref msg);
                        DispatchMessage(ref msg);
                    }
                }
                finally
                {
                    UnregisterAllHotkeys(_pillHwnd);
                    DestroyAllResources();
                    ReleaseCom(_cachedMgr);
                    _cachedMgr = null;
                }

                return 0;
            }
        }

        private static int RegisterAllHotkeys(IntPtr hwnd)
        {
            int ok = 0;
            for (int i = 0; i < NumpadKeys.Length; i++)
            {
                if (TryRegister(hwnd, ID_SWITCH_BASE + i, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, NumpadKeys[i], "Ctrl+Alt+Numpad" + (i + 1)))
                    ok++;
                if (TryRegister(hwnd, ID_SWITCH_TOP_BASE + i, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, TopRowKeys[i], "Ctrl+Alt+" + (i + 1)))
                    ok++;
                if (TryRegister(hwnd, ID_SEND_BASE + i, MOD_CONTROL | MOD_ALT | MOD_SHIFT | MOD_NOREPEAT, NumpadKeys[i], "Ctrl+Alt+Shift+Numpad" + (i + 1)))
                    ok++;
                if (TryRegister(hwnd, ID_SEND_TOP_BASE + i, MOD_CONTROL | MOD_ALT | MOD_SHIFT | MOD_NOREPEAT, TopRowKeys[i], "Ctrl+Alt+Shift+" + (i + 1)))
                    ok++;
                if (TryRegister(hwnd, ID_MOVEFOLLOW_BASE + i, MOD_WIN | MOD_ALT | MOD_NOREPEAT, NumpadKeys[i], "Win+Alt+Numpad" + (i + 1)))
                    ok++;
            }

            if (TryRegister(hwnd, ID_PIN_TOGGLE, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_MULTIPLY, "Ctrl+Alt+Numpad*"))
                ok++;
            if (TryRegister(hwnd, ID_BAR_TOGGLE, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_NUMPAD0, "Ctrl+Alt+Numpad0"))
                ok++;
            if (TryRegister(hwnd, ID_BAR_TOGGLE_TOP, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_0, "Ctrl+Alt+0"))
                ok++;
            if (TryRegister(hwnd, ID_HELP_TOGGLE_H, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_H, "Ctrl+Alt+H"))
                ok++;
            if (TryRegister(hwnd, ID_HELP_TOGGLE_DIV, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_DIVIDE, "Ctrl+Alt+Numpad/"))
                ok++;
            if (TryRegister(hwnd, ID_SWITCH_LEFT, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_LEFT, "Ctrl+Alt+Left"))
                ok++;
            if (TryRegister(hwnd, ID_SWITCH_RIGHT, MOD_CONTROL | MOD_ALT | MOD_NOREPEAT, VK_RIGHT, "Ctrl+Alt+Right"))
                ok++;

            return ok;
        }

        private static bool TryRegister(IntPtr hwnd, int id, uint mods, uint vk, string label)
        {
            if (RegisterHotKey(hwnd, id, mods, vk))
                return true;

            Log(string.Format("WARN: Failed to register {0} (Win32 error {1})", label, Marshal.GetLastWin32Error()));
            return false;
        }

        private static void UnregisterAllHotkeys(IntPtr hwnd)
        {
            for (int i = 0; i < NumpadKeys.Length; i++)
            {
                UnregisterHotKey(hwnd, ID_SWITCH_BASE + i);
                UnregisterHotKey(hwnd, ID_SWITCH_TOP_BASE + i);
                UnregisterHotKey(hwnd, ID_SEND_BASE + i);
                UnregisterHotKey(hwnd, ID_SEND_TOP_BASE + i);
                UnregisterHotKey(hwnd, ID_MOVEFOLLOW_BASE + i);
            }
            UnregisterHotKey(hwnd, ID_PIN_TOGGLE);
            UnregisterHotKey(hwnd, ID_BAR_TOGGLE);
            UnregisterHotKey(hwnd, ID_BAR_TOGGLE_TOP);
            UnregisterHotKey(hwnd, ID_HELP_TOGGLE_H);
            UnregisterHotKey(hwnd, ID_HELP_TOGGLE_DIV);
            UnregisterHotKey(hwnd, ID_SWITCH_LEFT);
            UnregisterHotKey(hwnd, ID_SWITCH_RIGHT);
        }

        // ==================== PILL WINDOW (Transient feedback) ====================

        private static bool CreatePillWindow()
        {
            _pillWndProcKeepAlive = new WndProcDelegate(PillWndProc);
            IntPtr hInstance = GetModuleHandle(null);
            string className = "WinDesktopSwitcherPillClass";

            WNDCLASSEX wc = new WNDCLASSEX
            {
                cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEX)),
                lpfnWndProc = _pillWndProcKeepAlive,
                hInstance = hInstance,
                lpszClassName = className
            };

            if (RegisterClassEx(ref wc) == 0 && Marshal.GetLastWin32Error() != 1410)
            {
                Log("ERROR: RegisterClassEx (Pill) failed: " + Marshal.GetLastWin32Error());
                return false;
            }

            _pillFont = CreateFont(-14, 0, 0, 0, FW_SEMIBOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");

            uint exStyle = WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE;
            _pillHwnd = CreateWindowEx(
                exStyle, className, "DesktopSwitcherPill", WS_POPUP,
                0, 0, 180, PILL_HEIGHT,
                IntPtr.Zero, IntPtr.Zero, hInstance, IntPtr.Zero);

            if (_pillHwnd == IntPtr.Zero) return false;

            SetLayeredWindowAttributes(_pillHwnd, 0, 236, LWA_ALPHA);
            return true;
        }

        private static void ShowPill(string text, uint accentBgr)
        {
            if (_pillHwnd == IntPtr.Zero) return;

            _pillText = text;
            _pillAccentColor = accentBgr;

            int width = MeasurePillWidth(text);
            RECT workArea;
            if (!SystemParametersInfo(SPI_GETWORKAREA, 0, out workArea, 0))
                workArea = new RECT { Left = 0, Top = 0, Right = 1920, Bottom = 1040 };

            int x = workArea.Right - width - PILL_MARGIN;
            int y = workArea.Bottom - PILL_HEIGHT - PILL_MARGIN;

            IntPtr rgn = CreateRoundRectRgn(0, 0, width + 1, PILL_HEIGHT + 1, PILL_RADIUS, PILL_RADIUS);
            SetWindowRgn(_pillHwnd, rgn, true);

            SetWindowPos(_pillHwnd, HWND_TOPMOST, x, y, width, PILL_HEIGHT, SWP_NOACTIVATE | SWP_SHOWWINDOW);
            ShowWindow(_pillHwnd, SW_SHOWNOACTIVATE);
            InvalidateRect(_pillHwnd, IntPtr.Zero, true);
            UpdateWindow(_pillHwnd);

            KillTimer(_pillHwnd, PILL_TIMER_ID);
            SetTimer(_pillHwnd, PILL_TIMER_ID, PILL_DURATION_MS, IntPtr.Zero);
        }

        private static int MeasurePillWidth(string text)
        {
            IntPtr hdc = GetDC(_pillHwnd);
            try
            {
                IntPtr oldFont = SelectObject(hdc, _pillFont);
                RECT rc = new RECT();
                DrawText(hdc, text, text.Length, ref rc, DT_CALCRECT | DT_SINGLELINE);
                SelectObject(hdc, oldFont);
                int w = (rc.Right - rc.Left) + 38;
                return w < 120 ? 120 : (w > 340 ? 340 : w);
            }
            finally
            {
                ReleaseDC(_pillHwnd, hdc);
            }
        }

        private static IntPtr PillWndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case WM_HOTKEY:
                    HandleHotkey(wParam.ToInt32());
                    return IntPtr.Zero;

                case WM_TIMER:
                    if (wParam.ToInt32() == PILL_TIMER_ID)
                    {
                        KillTimer(hwnd, PILL_TIMER_ID);
                        ShowWindow(hwnd, SW_HIDE);
                    }
                    return IntPtr.Zero;

                case WM_PAINT:
                    PaintPill(hwnd);
                    return IntPtr.Zero;

                case WM_DESTROY:
                    PostQuitMessage(0);
                    return IntPtr.Zero;
            }
            return DefWindowProc(hwnd, msg, wParam, lParam);
        }

        private static void PaintPill(IntPtr hwnd)
        {
            PAINTSTRUCT ps;
            IntPtr hdc = BeginPaint(hwnd, out ps);
            try
            {
                RECT rc;
                GetClientRect(hwnd, out rc);

                IntPtr bgBrush = CreateSolidBrush(0x001F1816);
                IntPtr borderPen = CreatePen(PS_SOLID, 1, 0x004D3E38);
                IntPtr oldBrush = SelectObject(hdc, bgBrush);
                IntPtr oldPen = SelectObject(hdc, borderPen);

                RoundRect(hdc, 0, 0, rc.Right, rc.Bottom, PILL_RADIUS, PILL_RADIUS);

                IntPtr dotBrush = CreateSolidBrush(_pillAccentColor);
                IntPtr dotPen = CreatePen(PS_SOLID, 1, _pillAccentColor);
                SelectObject(hdc, dotBrush);
                SelectObject(hdc, dotPen);
                int dotSize = 8;
                int dotY = (rc.Bottom - dotSize) / 2;
                Ellipse(hdc, 13, dotY, 13 + dotSize, dotY + dotSize);

                IntPtr oldFont = SelectObject(hdc, _pillFont);
                SetBkMode(hdc, TRANSPARENT);
                SetTextColor(hdc, 0x00F4F6FA);
                RECT textRc = new RECT { Left = 26, Top = 0, Right = rc.Right - 10, Bottom = rc.Bottom };
                DrawText(hdc, _pillText, _pillText.Length, ref textRc, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

                SelectObject(hdc, oldFont);
                SelectObject(hdc, oldBrush);
                SelectObject(hdc, oldPen);
                DeleteObject(bgBrush);
                DeleteObject(borderPen);
                DeleteObject(dotBrush);
                DeleteObject(dotPen);
            }
            finally
            {
                EndPaint(hwnd, ref ps);
            }
        }

        // ==================== TOP BAR WINDOW (dk1 | dk2 | dk3 ...) ====================

        private static bool CreateTopBarWindow()
        {
            _barWndProcKeepAlive = new WndProcDelegate(TopBarWndProc);
            IntPtr hInstance = GetModuleHandle(null);
            string className = "WinDesktopSwitcherTopBarClass";

            _cursorHand = LoadCursor(IntPtr.Zero, (IntPtr)IDC_HAND);
            _cursorArrow = LoadCursor(IntPtr.Zero, (IntPtr)IDC_ARROW);

            WNDCLASSEX wc = new WNDCLASSEX
            {
                cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEX)),
                style = CS_DBLCLKS,
                lpfnWndProc = _barWndProcKeepAlive,
                hInstance = hInstance,
                hCursor = _cursorArrow,
                lpszClassName = className
            };

            if (RegisterClassEx(ref wc) == 0 && Marshal.GetLastWin32Error() != 1410)
            {
                Log("ERROR: RegisterClassEx (TopBar) failed: " + Marshal.GetLastWin32Error());
                return false;
            }

            _barFontNormal = CreateFont(-12, 0, 0, 0, FW_SEMIBOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");
            _barFontActive = CreateFont(-12, 0, 0, 0, FW_BOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");

            uint exStyle = WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE;
            _barHwnd = CreateWindowEx(
                exStyle, className, "DesktopSwitcherBar", WS_POPUP,
                0, BAR_TOP_Y, ComputeBarWidth(2), BAR_HEIGHT,
                IntPtr.Zero, IntPtr.Zero, hInstance, IntPtr.Zero);

            if (_barHwnd == IntPtr.Zero) return false;

            SetLayeredWindowAttributes(_barHwnd, 0, 234, LWA_ALPHA);
            return true;
        }

        private static int ComputeBarWidth(int count)
        {
            if (count < 1) count = 1;
            return BAR_PAD_X * 2 + count * CHIP_WIDTH + (count - 1) * CHIP_GAP;
        }

        private static void UpdateTopBarGeometry()
        {
            if (_barHwnd == IntPtr.Zero) return;

            int screenW = GetSystemMetrics(SM_CXSCREEN);
            int screenH = GetSystemMetrics(SM_CYSCREEN);
            if (screenW <= 0) screenW = 1920;
            if (screenH <= 0) screenH = 1080;

            int w = ComputeBarWidth(_desktopCount);
            int x = _hasCustomBarPos ? _customBarX : (screenW - w) / 2;
            int y = _hasCustomBarPos ? _customBarY : BAR_TOP_Y;

            if (x < 0) x = 0;
            if (x + w > screenW) x = Math.Max(0, screenW - w);
            if (y < 0) y = 0;
            if (y + BAR_HEIGHT > screenH) y = Math.Max(0, screenH - BAR_HEIGHT);

            IntPtr rgn = CreateRoundRectRgn(0, 0, w + 1, BAR_HEIGHT + 1, BAR_RADIUS, BAR_RADIUS);
            SetWindowRgn(_barHwnd, rgn, true);

            uint flags = SWP_NOACTIVATE | (_barVisible ? SWP_SHOWWINDOW : 0);
            SetWindowPos(_barHwnd, HWND_TOPMOST, x, y, w, BAR_HEIGHT, flags);
        }

        private static void ShowTopBar(bool visible)
        {
            _barVisible = visible;
            if (_barHwnd == IntPtr.Zero) return;

            if (visible)
            {
                UpdateTopBarGeometry();
                ShowWindow(_barHwnd, SW_SHOWNOACTIVATE);
                InvalidateRect(_barHwnd, IntPtr.Zero, false);
            }
            else
            {
                ShowWindow(_barHwnd, SW_HIDE);
            }
        }

        private static int HitTestChip(int mouseX)
        {
            for (int i = 0; i < _desktopCount; i++)
            {
                int left = BAR_PAD_X + i * (CHIP_WIDTH + CHIP_GAP);
                if (mouseX >= left && mouseX < left + CHIP_WIDTH)
                    return i;
            }
            return -1;
        }

        private static IntPtr TopBarWndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case WM_MOUSEACTIVATE:
                    return (IntPtr)MA_NOACTIVATE;

                case WM_SETCURSOR:
                    SetCursor(_hoveredChip >= 0 ? _cursorHand : _cursorArrow);
                    return (IntPtr)1;

                case WM_TIMER:
                    if (wParam.ToInt32() == SYNC_TIMER_ID)
                    {
                        SyncDesktopState(false);
                        // Keep topmost reliably even over fullscreen apps
                        if (_barVisible)
                        {
                            SetWindowPos(hwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
                        }
                    }
                    return IntPtr.Zero;

                case WM_LBUTTONDOWN:
                {
                    int mx = (short)(lParam.ToInt64() & 0xFFFF);
                    int chip = HitTestChip(mx);
                    if (chip >= 0 && chip < _desktopCount)
                    {
                        SwitchToDesktopIndex(chip);
                    }
                    return IntPtr.Zero;
                }

                case WM_MOUSEWHEEL:
                {
                    int delta = (short)((wParam.ToInt64() >> 16) & 0xFFFF);
                    SwitchRelativeDesktop(delta > 0 ? -1 : 1);
                    return IntPtr.Zero;
                }

                case WM_RBUTTONDBLCLK:
                    _hasCustomBarPos = false;
                    DeleteBarPosition();
                    UpdateTopBarGeometry();
                    InvalidateRect(hwnd, IntPtr.Zero, false);
                    return IntPtr.Zero;

                case WM_RBUTTONDOWN:
                {
                    POINT pt;
                    GetCursorPos(out pt);
                    RECT rc;
                    GetWindowRect(hwnd, out rc);
                    _isDragging = true;
                    _dragOffsetX = pt.X - rc.Left;
                    _dragOffsetY = pt.Y - rc.Top;
                    SetCapture(hwnd);
                    return IntPtr.Zero;
                }

                case WM_RBUTTONUP:
                    if (_isDragging)
                    {
                        _isDragging = false;
                        ReleaseCapture();
                        RECT rc;
                        GetWindowRect(hwnd, out rc);
                        _hasCustomBarPos = true;
                        _customBarX = rc.Left;
                        _customBarY = rc.Top;
                        SaveBarPosition(_customBarX, _customBarY);
                    }
                    return IntPtr.Zero;

                case WM_MOUSEMOVE:
                {
                    if (_isDragging)
                    {
                        POINT pt;
                        GetCursorPos(out pt);
                        int w = ComputeBarWidth(_desktopCount);
                        int screenW = GetSystemMetrics(SM_CXSCREEN);
                        int screenH = GetSystemMetrics(SM_CYSCREEN);
                        int nx = Math.Max(0, Math.Min(screenW - w, pt.X - _dragOffsetX));
                        int ny = Math.Max(0, Math.Min(screenH - BAR_HEIGHT, pt.Y - _dragOffsetY));
                        SetWindowPos(hwnd, HWND_TOPMOST, nx, ny, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE);
                        return IntPtr.Zero;
                    }

                    if (!_trackingLeave)
                    {
                        TRACKMOUSEEVENT tme = new TRACKMOUSEEVENT
                        {
                            cbSize = (uint)Marshal.SizeOf(typeof(TRACKMOUSEEVENT)),
                            dwFlags = TME_LEAVE,
                            hwndTrack = hwnd
                        };
                        TrackMouseEvent(ref tme);
                        _trackingLeave = true;
                    }

                    int mx = (short)(lParam.ToInt64() & 0xFFFF);
                    int chip = HitTestChip(mx);
                    if (chip != _hoveredChip)
                    {
                        _hoveredChip = chip;
                        InvalidateRect(hwnd, IntPtr.Zero, false);
                    }
                    return IntPtr.Zero;
                }

                case WM_MOUSELEAVE:
                    _trackingLeave = false;
                    if (_hoveredChip != -1)
                    {
                        _hoveredChip = -1;
                        InvalidateRect(hwnd, IntPtr.Zero, false);
                    }
                    return IntPtr.Zero;

                case WM_PAINT:
                    PaintTopBar(hwnd);
                    return IntPtr.Zero;
            }

            return DefWindowProc(hwnd, msg, wParam, lParam);
        }

        private static void PaintTopBar(IntPtr hwnd)
        {
            PAINTSTRUCT ps;
            IntPtr hdc = BeginPaint(hwnd, out ps);
            try
            {
                RECT rc;
                GetClientRect(hwnd, out rc);
                int w = rc.Right - rc.Left;
                int h = rc.Bottom - rc.Top;
                if (w <= 0 || h <= 0) return;

                // Double buffer for zero flicker
                IntPtr memDc = CreateCompatibleDC(hdc);
                IntPtr bmp = CreateCompatibleBitmap(hdc, w, h);
                IntPtr oldBmp = SelectObject(memDc, bmp);

                // Outer bar background (#12141B -> BGR 0x001B1412) + subtle border (#2D3342 -> BGR 0x0042332D)
                IntPtr barBg = CreateSolidBrush(0x001B1412);
                IntPtr barPen = CreatePen(PS_SOLID, 1, 0x0042332D);
                IntPtr oldBrush = SelectObject(memDc, barBg);
                IntPtr oldPen = SelectObject(memDc, barPen);
                RoundRect(memDc, 0, 0, w, h, BAR_RADIUS, BAR_RADIUS);

                // Chip brushes
                IntPtr activeBrush = CreateSolidBrush(0x00DF6C2D); // vibrant blue #2D6CDF (BGR)
                IntPtr activePen = CreatePen(PS_SOLID, 1, 0x00F0864B);
                IntPtr hoverBrush = CreateSolidBrush(0x00362A25);  // subtle charcoal #252A36 (BGR)
                IntPtr hoverPen = CreatePen(PS_SOLID, 1, 0x004C3D36);

                SetBkMode(memDc, TRANSPARENT);
                IntPtr oldFont = SelectObject(memDc, _barFontNormal);

                for (int i = 0; i < _desktopCount; i++)
                {
                    int left = BAR_PAD_X + i * (CHIP_WIDTH + CHIP_GAP);
                    int top = BAR_PAD_Y;
                    int right = left + CHIP_WIDTH;
                    int bottom = h - BAR_PAD_Y;

                    bool isActive = (i == _currentDesktopIndex);
                    bool isHovered = (i == _hoveredChip);

                    if (isActive)
                    {
                        SelectObject(memDc, activeBrush);
                        SelectObject(memDc, activePen);
                        RoundRect(memDc, left, top, right, bottom, CHIP_RADIUS, CHIP_RADIUS);
                        SelectObject(memDc, _barFontActive);
                        SetTextColor(memDc, 0x00FFFFFF);
                    }
                    else if (isHovered)
                    {
                        SelectObject(memDc, hoverBrush);
                        SelectObject(memDc, hoverPen);
                        RoundRect(memDc, left, top, right, bottom, CHIP_RADIUS, CHIP_RADIUS);
                        SelectObject(memDc, _barFontNormal);
                        SetTextColor(memDc, 0x00F0E8E2);
                    }
                    else
                    {
                        SelectObject(memDc, _barFontNormal);
                        SetTextColor(memDc, 0x00A8958B); // muted cool silver #8B95A8 (BGR)
                    }

                    string label = "dk" + (i + 1);
                    RECT chipRc = new RECT { Left = left, Top = top, Right = right, Bottom = bottom };
                    DrawText(memDc, label, label.Length, ref chipRc, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
                }

                BitBlt(hdc, 0, 0, w, h, memDc, 0, 0, SRCCOPY);

                SelectObject(memDc, oldFont);
                SelectObject(memDc, oldBrush);
                SelectObject(memDc, oldPen);
                SelectObject(memDc, oldBmp);

                DeleteObject(activeBrush);
                DeleteObject(activePen);
                DeleteObject(hoverBrush);
                DeleteObject(hoverPen);
                DeleteObject(barBg);
                DeleteObject(barPen);
                DeleteObject(bmp);
                DeleteDC(memDc);
            }
            finally
            {
                EndPaint(hwnd, ref ps);
            }
        }

        // ==================== HELP CHEAT SHEET OVERLAY ====================

        private struct HelpRow
        {
            public string Key;
            public string Desc;
            public bool IsSection;

            public static HelpRow Section(string title) { return new HelpRow { Key = title, IsSection = true }; }
            public static HelpRow Item(string key, string desc) { return new HelpRow { Key = key, Desc = desc, IsSection = false }; }
        }

        private static readonly HelpRow[] HelpRows = new HelpRow[]
        {
            HelpRow.Section("KEYBOARD"),
            HelpRow.Item("Ctrl + Alt + 1..4", "Switch virtual desktop (top row or Numpad)"),
            HelpRow.Item("Ctrl + Alt + <- / ->", "Previous / next virtual desktop"),
            HelpRow.Item("Ctrl + Alt + Shift + 1..4", "Send active window to desktop (stay here)"),
            HelpRow.Item("Win + Alt + Num 1..4", "Move active window + follow to desktop"),
            HelpRow.Item("Ctrl + Alt + Num *", "Pin / unpin active window on all desktops"),
            HelpRow.Item("Ctrl + Alt + 0", "Toggle floating top bar (top row/Num)"),
            HelpRow.Item("Ctrl + Alt + H  /  Num /", "Toggle this shortcut cheat sheet"),
            HelpRow.Section("MOUSE  (FLOATING TOP BAR)"),
            HelpRow.Item("Left click", "Jump directly to desktop (dk1, dk2...)"),
            HelpRow.Item("Mouse wheel", "Previous / next virtual desktop"),
            HelpRow.Item("Right-click drag", "Reposition top bar and persist location"),
            HelpRow.Item("Right double-click", "Reset top bar back to top center"),
            HelpRow.Section("NATIVE WINDOWS"),
            HelpRow.Item("Win + Ctrl + D  /  F4", "Create new desktop / close current")
        };

        private static bool CreateHelpWindow()
        {
            _helpWndProcKeepAlive = new WndProcDelegate(HelpWndProc);
            IntPtr hInstance = GetModuleHandle(null);
            string className = "WinDesktopSwitcherHelpClass";

            WNDCLASSEX wc = new WNDCLASSEX
            {
                cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEX)),
                lpfnWndProc = _helpWndProcKeepAlive,
                hInstance = hInstance,
                hCursor = _cursorHand,
                lpszClassName = className
            };

            if (RegisterClassEx(ref wc) == 0 && Marshal.GetLastWin32Error() != 1410)
            {
                Log("ERROR: RegisterClassEx (Help) failed: " + Marshal.GetLastWin32Error());
                return false;
            }

            _helpFontTitle = CreateFont(-16, 0, 0, 0, FW_BOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");
            _helpFontSection = CreateFont(-11, 0, 0, 0, FW_BOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");
            _helpFontKey = CreateFont(-12, 0, 0, 0, FW_SEMIBOLD, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Consolas");
            _helpFontDesc = CreateFont(-13, 0, 0, 0, 400, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");
            _helpFontHint = CreateFont(-11, 0, 0, 0, 400, 0, 0, 0, 1, 0, 0, CLEARTYPE_QUALITY, 0, "Segoe UI");

            uint exStyle = WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_NOACTIVATE;
            _helpHwnd = CreateWindowEx(
                exStyle, className, "DesktopSwitcherHelp", WS_POPUP,
                0, 0, HELP_WIDTH, HELP_HEIGHT,
                IntPtr.Zero, IntPtr.Zero, hInstance, IntPtr.Zero);

            if (_helpHwnd == IntPtr.Zero) return false;

            SetLayeredWindowAttributes(_helpHwnd, 0, 244, LWA_ALPHA);
            IntPtr rgn = CreateRoundRectRgn(0, 0, HELP_WIDTH + 1, HELP_HEIGHT + 1, HELP_RADIUS, HELP_RADIUS);
            SetWindowRgn(_helpHwnd, rgn, false);
            return true;
        }

        private static void ShowHelpWindow(bool visible)
        {
            _helpVisible = visible;
            if (_helpHwnd == IntPtr.Zero) return;

            if (visible)
            {
                int screenW = GetSystemMetrics(SM_CXSCREEN);
                int screenH = GetSystemMetrics(SM_CYSCREEN);
                if (screenW <= 0) screenW = 1920;
                if (screenH <= 0) screenH = 1080;

                int x = (screenW - HELP_WIDTH) / 2;
                int y = (screenH - HELP_HEIGHT) / 2;

                SetWindowPos(_helpHwnd, HWND_TOPMOST, x, y, HELP_WIDTH, HELP_HEIGHT, SWP_NOACTIVATE | SWP_SHOWWINDOW);
                ShowWindow(_helpHwnd, SW_SHOWNOACTIVATE);
                InvalidateRect(_helpHwnd, IntPtr.Zero, false);
                UpdateWindow(_helpHwnd);
            }
            else
            {
                ShowWindow(_helpHwnd, SW_HIDE);
            }
        }

        private static IntPtr HelpWndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case WM_MOUSEACTIVATE:
                    return (IntPtr)MA_NOACTIVATE;

                case WM_LBUTTONDOWN:
                case WM_RBUTTONDOWN:
                    ShowHelpWindow(false);
                    return IntPtr.Zero;

                case WM_PAINT:
                    PaintHelpWindow(hwnd);
                    return IntPtr.Zero;
            }
            return DefWindowProc(hwnd, msg, wParam, lParam);
        }

        private static void PaintHelpWindow(IntPtr hwnd)
        {
            PAINTSTRUCT ps;
            IntPtr hdc = BeginPaint(hwnd, out ps);
            try
            {
                RECT rc;
                GetClientRect(hwnd, out rc);
                int w = rc.Right - rc.Left;
                int h = rc.Bottom - rc.Top;
                if (w <= 0 || h <= 0) return;

                IntPtr memDc = CreateCompatibleDC(hdc);
                IntPtr bmp = CreateCompatibleBitmap(hdc, w, h);
                IntPtr oldBmp = SelectObject(memDc, bmp);

                // Card background (#12141B -> BGR 0x001B1412) + crisp border (#343C4F -> BGR 0x004F3C34)
                IntPtr bgBrush = CreateSolidBrush(0x001B1412);
                IntPtr borderPen = CreatePen(PS_SOLID, 1, 0x004F3C34);
                IntPtr badgeBrush = CreateSolidBrush(0x0033241D); // deep slate-blue badge
                IntPtr badgePen = CreatePen(PS_SOLID, 1, 0x005C4131);
                IntPtr linePen = CreatePen(PS_SOLID, 1, 0x00362B25);
                IntPtr accentBrush = CreateSolidBrush(0x00DF6C2D);
                IntPtr accentPen = CreatePen(PS_SOLID, 1, 0x00DF6C2D);

                IntPtr oldBrush = SelectObject(memDc, bgBrush);
                IntPtr oldPen = SelectObject(memDc, borderPen);
                RoundRect(memDc, 0, 0, w, h, HELP_RADIUS, HELP_RADIUS);

                SetBkMode(memDc, TRANSPARENT);
                IntPtr oldFont = SelectObject(memDc, _helpFontTitle);

                // Header accent dot + Title
                SelectObject(memDc, accentBrush);
                SelectObject(memDc, accentPen);
                Ellipse(memDc, 20, 21, 29, 30);

                SetTextColor(memDc, 0x00FFFFFF);
                RECT titleRc = new RECT { Left = 36, Top = 14, Right = w - 20, Bottom = 38 };
                DrawText(memDc, "WinDesktopSwitcher \u2014 Shortcuts", -1, ref titleRc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

                // Divider under header
                SelectObject(memDc, linePen);
                MoveToEx(memDc, 20, 46, IntPtr.Zero);
                LineTo(memDc, w - 20, 46);

                int y = 54;
                int badgeLeft = 20;
                int badgeWidth = 204;
                int descLeft = 236;

                for (int i = 0; i < HelpRows.Length; i++)
                {
                    HelpRow row = HelpRows[i];
                    if (row.IsSection)
                    {
                        if (i > 0) y += 6;
                        SelectObject(memDc, _helpFontSection);
                        SetTextColor(memDc, 0x00F0A46C); // soft blue-sky accent (BGR)
                        RECT secRc = new RECT { Left = 20, Top = y, Right = w - 20, Bottom = y + 18 };
                        DrawText(memDc, row.Key, -1, ref secRc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
                        y += 22;
                    }
                    else
                    {
                        // Keycap badge
                        SelectObject(memDc, badgeBrush);
                        SelectObject(memDc, badgePen);
                        RoundRect(memDc, badgeLeft, y, badgeLeft + badgeWidth, y + 22, 6, 6);

                        SelectObject(memDc, _helpFontKey);
                        SetTextColor(memDc, 0x00FFD09C); // bright light blue (BGR)
                        RECT keyRc = new RECT { Left = badgeLeft + 8, Top = y, Right = badgeLeft + badgeWidth - 6, Bottom = y + 22 };
                        DrawText(memDc, row.Key, -1, ref keyRc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

                        SelectObject(memDc, _helpFontDesc);
                        SetTextColor(memDc, 0x00EAE6E2);
                        RECT descRc = new RECT { Left = descLeft, Top = y, Right = w - 18, Bottom = y + 22 };
                        DrawText(memDc, row.Desc, -1, ref descRc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

                        y += 26;
                    }
                }

                // Footer divider + hint
                SelectObject(memDc, linePen);
                MoveToEx(memDc, 20, h - 34, IntPtr.Zero);
                LineTo(memDc, w - 20, h - 34);

                SelectObject(memDc, _helpFontHint);
                SetTextColor(memDc, 0x009B8C82);
                RECT hintRc = new RECT { Left = 20, Top = h - 30, Right = w - 20, Bottom = h - 8 };
                DrawText(memDc, "Click anywhere on this card or press Ctrl+Alt+H to close", -1, ref hintRc, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

                BitBlt(hdc, 0, 0, w, h, memDc, 0, 0, SRCCOPY);

                SelectObject(memDc, oldFont);
                SelectObject(memDc, oldBrush);
                SelectObject(memDc, oldPen);
                SelectObject(memDc, oldBmp);

                DeleteObject(bgBrush);
                DeleteObject(borderPen);
                DeleteObject(badgeBrush);
                DeleteObject(badgePen);
                DeleteObject(linePen);
                DeleteObject(accentBrush);
                DeleteObject(accentPen);
                DeleteObject(bmp);
                DeleteDC(memDc);
            }
            finally
            {
                EndPaint(hwnd, ref ps);
            }
        }

        private static void DestroyAllResources()
        {
            if (_helpHwnd != IntPtr.Zero)
            {
                DestroyWindow(_helpHwnd);
                _helpHwnd = IntPtr.Zero;
            }
            if (_barHwnd != IntPtr.Zero)
            {
                KillTimer(_barHwnd, SYNC_TIMER_ID);
                DestroyWindow(_barHwnd);
                _barHwnd = IntPtr.Zero;
            }
            if (_pillHwnd != IntPtr.Zero)
            {
                KillTimer(_pillHwnd, PILL_TIMER_ID);
                DestroyWindow(_pillHwnd);
                _pillHwnd = IntPtr.Zero;
            }
            if (_pillFont != IntPtr.Zero) { DeleteObject(_pillFont); _pillFont = IntPtr.Zero; }
            if (_barFontNormal != IntPtr.Zero) { DeleteObject(_barFontNormal); _barFontNormal = IntPtr.Zero; }
            if (_barFontActive != IntPtr.Zero) { DeleteObject(_barFontActive); _barFontActive = IntPtr.Zero; }
            if (_helpFontTitle != IntPtr.Zero) { DeleteObject(_helpFontTitle); _helpFontTitle = IntPtr.Zero; }
            if (_helpFontSection != IntPtr.Zero) { DeleteObject(_helpFontSection); _helpFontSection = IntPtr.Zero; }
            if (_helpFontKey != IntPtr.Zero) { DeleteObject(_helpFontKey); _helpFontKey = IntPtr.Zero; }
            if (_helpFontDesc != IntPtr.Zero) { DeleteObject(_helpFontDesc); _helpFontDesc = IntPtr.Zero; }
            if (_helpFontHint != IntPtr.Zero) { DeleteObject(_helpFontHint); _helpFontHint = IntPtr.Zero; }
        }

        private static void LoadBarPosition()
        {
            try
            {
                if (!File.Exists(BarPosPath)) return;
                string[] parts = File.ReadAllText(BarPosPath).Trim().Split(',');
                int x, y;
                if (parts.Length == 2 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y))
                {
                    _hasCustomBarPos = true;
                    _customBarX = x;
                    _customBarY = y;
                }
            }
            catch { }
        }

        private static void SaveBarPosition(int x, int y)
        {
            try { File.WriteAllText(BarPosPath, x + "," + y); } catch { }
        }

        private static void DeleteBarPosition()
        {
            try { if (File.Exists(BarPosPath)) File.Delete(BarPosPath); } catch { }
        }

        // ==================== HOTKEY DISPATCH & VIRTUAL DESKTOP OPS ====================

        private static void HandleHotkey(int hotkeyId)
        {
            if (hotkeyId >= ID_SWITCH_BASE && hotkeyId < ID_SWITCH_BASE + NumpadKeys.Length)
            {
                SwitchToDesktopIndex(hotkeyId - ID_SWITCH_BASE);
            }
            else if (hotkeyId >= ID_SWITCH_TOP_BASE && hotkeyId < ID_SWITCH_TOP_BASE + TopRowKeys.Length)
            {
                SwitchToDesktopIndex(hotkeyId - ID_SWITCH_TOP_BASE);
            }
            else if (hotkeyId >= ID_SEND_BASE && hotkeyId < ID_SEND_BASE + NumpadKeys.Length)
            {
                MoveForegroundWindowToDesktop(hotkeyId - ID_SEND_BASE, false);
            }
            else if (hotkeyId >= ID_SEND_TOP_BASE && hotkeyId < ID_SEND_TOP_BASE + TopRowKeys.Length)
            {
                MoveForegroundWindowToDesktop(hotkeyId - ID_SEND_TOP_BASE, false);
            }
            else if (hotkeyId >= ID_MOVEFOLLOW_BASE && hotkeyId < ID_MOVEFOLLOW_BASE + NumpadKeys.Length)
            {
                MoveForegroundWindowToDesktop(hotkeyId - ID_MOVEFOLLOW_BASE, true);
            }
            else if (hotkeyId == ID_PIN_TOGGLE)
            {
                TogglePinForegroundWindow();
            }
            else if (hotkeyId == ID_BAR_TOGGLE || hotkeyId == ID_BAR_TOGGLE_TOP)
            {
                ShowTopBar(!_barVisible);
                if (!_barVisible)
                {
                    ShowPill("Bar hidden", 0x008A8F9E);
                }
            }
            else if (hotkeyId == ID_HELP_TOGGLE_H || hotkeyId == ID_HELP_TOGGLE_DIV)
            {
                ShowHelpWindow(!_helpVisible);
            }
            else if (hotkeyId == ID_SWITCH_LEFT)
            {
                SwitchRelativeDesktop(-1);
            }
            else if (hotkeyId == ID_SWITCH_RIGHT)
            {
                SwitchRelativeDesktop(1);
            }
        }

        private static void SwitchRelativeDesktop(int delta)
        {
            SyncDesktopState(false);
            int next = _currentDesktopIndex + delta;
            if (next >= 0 && next < _desktopCount && next != _currentDesktopIndex)
            {
                SwitchToDesktopIndex(next);
            }
        }

        private static IntPtr GetEligibleForegroundWindow()
        {
            IntPtr fg = GetForegroundWindow();
            if (fg == IntPtr.Zero || fg == _pillHwnd || fg == _barHwnd || fg == _helpHwnd) return IntPtr.Zero;

            IntPtr root = GetAncestor(fg, GA_ROOTOWNER);
            IntPtr target = root != IntPtr.Zero ? root : fg;
            if (target == _pillHwnd || target == _barHwnd || target == _helpHwnd) return IntPtr.Zero;

            string cls = GetWindowClassName(target);
            if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" ||
                cls == "Shell_SecondaryTrayWnd" || cls == "Windows.UI.Core.CoreWindow" ||
                cls == "WinDesktopSwitcherPillClass" || cls == "WinDesktopSwitcherTopBarClass" ||
                cls == "WinDesktopSwitcherHelpClass")
            {
                return IntPtr.Zero;
            }

            return target;
        }

        private static string GetWindowClassName(IntPtr hwnd)
        {
            var sb = new StringBuilder(128);
            int len = GetClassName(hwnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : string.Empty;
        }

        private static IVirtualDesktopManagerInternal EnsureMgr()
        {
            if (_cachedMgr == null)
            {
                _cachedMgr = GetVirtualDesktopManagerInternal();
            }
            return _cachedMgr;
        }

        private static void ResetCachedMgr()
        {
            ReleaseCom(_cachedMgr);
            _cachedMgr = null;
        }

        private static void SyncDesktopState(bool forceLayout)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                IVirtualDesktop current = null;
                IObjectArray desktops = null;
                try
                {
                    var mgr = EnsureMgr();
                    int count = mgr.GetCount();
                    current = mgr.GetCurrentDesktop();
                    Guid curId = current.GetId();

                    if (!forceLayout && count == _desktopCount && curId == _currentDesktopId)
                    {
                        return; // Nothing changed — zero extra work
                    }

                    int newIndex = _currentDesktopIndex;
                    mgr.GetDesktops(out desktops);
                    int arrCount = desktops.GetCount();
                    Guid iidDesktop = typeof(IVirtualDesktop).GUID;
                    for (int i = 0; i < arrCount; i++)
                    {
                        object obj;
                        desktops.GetAt(i, ref iidDesktop, out obj);
                        var d = (IVirtualDesktop)obj;
                        Guid id = d.GetId();
                        ReleaseCom(d);
                        if (id == curId)
                        {
                            newIndex = i;
                            break;
                        }
                    }

                    bool countChanged = (count != _desktopCount);
                    _desktopCount = count > 0 ? count : 1;
                    _currentDesktopIndex = newIndex;
                    _currentDesktopId = curId;

                    if (_barHwnd != IntPtr.Zero)
                    {
                        if (forceLayout || countChanged)
                        {
                            UpdateTopBarGeometry();
                        }
                        if (_barVisible)
                        {
                            InvalidateRect(_barHwnd, IntPtr.Zero, false);
                        }
                    }
                    return;
                }
                catch (COMException)
                {
                    ResetCachedMgr();
                }
                catch
                {
                    return;
                }
                finally
                {
                    ReleaseCom(desktops);
                    ReleaseCom(current);
                }
            }
        }

        private static void SwitchToDesktopIndex(int index)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                IObjectArray desktops = null;
                IVirtualDesktop target = null;
                try
                {
                    var mgr = EnsureMgr();
                    int count = mgr.GetCount();
                    if (index < 0 || index >= count) return;

                    mgr.GetDesktops(out desktops);
                    Guid iidDesktop = typeof(IVirtualDesktop).GUID;
                    object obj;
                    desktops.GetAt(index, ref iidDesktop, out obj);
                    target = (IVirtualDesktop)obj;

                    Guid targetId = target.GetId();
                    mgr.SwitchDesktop(target);

                    _desktopCount = count;
                    _currentDesktopIndex = index;
                    _currentDesktopId = targetId;
                    if (_barHwnd != IntPtr.Zero && _barVisible)
                    {
                        InvalidateRect(_barHwnd, IntPtr.Zero, false);
                        SetWindowPos(_barHwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
                    }
                    return;
                }
                catch (COMException ex)
                {
                    ResetCachedMgr();
                    if (attempt == 1)
                        Log(string.Format("ERROR switching to desktop {0}: {1}", index + 1, ex.Message));
                }
                catch (Exception ex)
                {
                    Log(string.Format("ERROR switching to desktop {0}: {1}", index + 1, ex.Message));
                    return;
                }
                finally
                {
                    ReleaseCom(target);
                    ReleaseCom(desktops);
                }
            }
        }

        private static void MoveForegroundWindowToDesktop(int index, bool follow)
        {
            IntPtr hwnd = GetEligibleForegroundWindow();
            if (hwnd == IntPtr.Zero) return;

            for (int attempt = 0; attempt < 2; attempt++)
            {
                IApplicationViewCollection viewCol = null;
                IVirtualDesktopPinnedApps pinnedApps = null;
                IObjectArray desktops = null;
                IVirtualDesktop target = null;
                IApplicationView view = null;
                try
                {
                    var mgr = EnsureMgr();
                    int count = mgr.GetCount();
                    if (index < 0 || index >= count) return;

                    viewCol = GetApplicationViewCollection();
                    int hr = viewCol.GetViewForHwnd(hwnd, out view);
                    if (hr != 0 || view == null) return;

                    pinnedApps = GetVirtualDesktopPinnedApps();
                    if (pinnedApps.IsViewPinned(view))
                    {
                        pinnedApps.UnpinView(view);
                    }

                    mgr.GetDesktops(out desktops);
                    Guid iidDesktop = typeof(IVirtualDesktop).GUID;
                    object obj;
                    desktops.GetAt(index, ref iidDesktop, out obj);
                    target = (IVirtualDesktop)obj;
                    Guid targetId = target.GetId();

                    mgr.MoveViewToDesktop(view, target);

                    if (follow)
                    {
                        mgr.SwitchDesktop(target);
                        SetForegroundWindow(hwnd);
                        _desktopCount = count;
                        _currentDesktopIndex = index;
                        _currentDesktopId = targetId;
                        if (_barHwnd != IntPtr.Zero && _barVisible)
                        {
                            InvalidateRect(_barHwnd, IntPtr.Zero, false);
                            SetWindowPos(_barHwnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
                        }
                        ShowPill("Moved -> dk" + (index + 1), 0x00F6A560);
                    }
                    else
                    {
                        ShowPill("Sent -> dk" + (index + 1), 0x00E6A85C);
                    }
                    return;
                }
                catch (COMException ex)
                {
                    ResetCachedMgr();
                    if (attempt == 1)
                        Log(string.Format("ERROR moving window to desktop {0}: {1}", index + 1, ex.Message));
                }
                catch (Exception ex)
                {
                    Log(string.Format("ERROR moving window to desktop {0}: {1}", index + 1, ex.Message));
                    return;
                }
                finally
                {
                    ReleaseCom(view);
                    ReleaseCom(target);
                    ReleaseCom(desktops);
                    ReleaseCom(pinnedApps);
                    ReleaseCom(viewCol);
                }
            }
        }

        private static void TogglePinForegroundWindow()
        {
            IntPtr hwnd = GetEligibleForegroundWindow();
            if (hwnd == IntPtr.Zero) return;

            for (int attempt = 0; attempt < 2; attempt++)
            {
                IApplicationViewCollection viewCol = null;
                IVirtualDesktopPinnedApps pinnedApps = null;
                IApplicationView view = null;
                try
                {
                    viewCol = GetApplicationViewCollection();
                    int hr = viewCol.GetViewForHwnd(hwnd, out view);
                    if (hr != 0 || view == null) return;

                    pinnedApps = GetVirtualDesktopPinnedApps();
                    bool currentlyPinned = pinnedApps.IsViewPinned(view);

                    if (currentlyPinned)
                    {
                        pinnedApps.UnpinView(view);
                        ShowPill("Unpinned", 0x008A8F9E);
                    }
                    else
                    {
                        pinnedApps.PinView(view);
                        ShowPill("Pinned on all", 0x007AD96E);
                    }
                    return;
                }
                catch (COMException ex)
                {
                    if (attempt == 1)
                        Log("ERROR toggling pin: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Log("ERROR toggling pin: " + ex.Message);
                    return;
                }
                finally
                {
                    ReleaseCom(view);
                    ReleaseCom(pinnedApps);
                    ReleaseCom(viewCol);
                }
            }
        }

        private static int RunSelfTest()
        {
            try
            {
                bool pillOk = CreatePillWindow();
                bool barOk = CreateTopBarWindow();
                bool helpOk = CreateHelpWindow();
                SyncDesktopState(true);
                DestroyAllResources();
                ResetCachedMgr();

                string report = string.Format(
                    "SELF_TEST_V4_OK | PillCreate={0} | TopBarCreate={1} | HelpCreate={2} | Desktops={3} | Active=dk{4}",
                    pillOk, barOk, helpOk, _desktopCount, _currentDesktopIndex + 1);
                Log(report);
                return (pillOk && barOk && helpOk) ? 0 : 2;
            }
            catch (Exception ex)
            {
                Log("SELF_TEST_V4_FAIL | " + ex.ToString());
                return 2;
            }
        }

        // ==================== COM HELPERS ====================

        private static IServiceProvider10 CreateImmersiveShell()
        {
            Guid clsidShell = new Guid("C2F03A33-21F5-47FA-B4BB-156362A2F239");
            Type shellType = Type.GetTypeFromCLSID(clsidShell);
            return (IServiceProvider10)Activator.CreateInstance(shellType);
        }

        private static IVirtualDesktopManagerInternal GetVirtualDesktopManagerInternal()
        {
            Guid clsidVdmi = new Guid("C5E0CDCA-7B6E-41B2-9FC4-D93975CC467B");
            Guid iidVdmi = typeof(IVirtualDesktopManagerInternal).GUID;
            IServiceProvider10 shell = CreateImmersiveShell();
            try
            {
                return (IVirtualDesktopManagerInternal)shell.QueryService(ref clsidVdmi, ref iidVdmi);
            }
            finally
            {
                ReleaseCom(shell);
            }
        }

        private static IApplicationViewCollection GetApplicationViewCollection()
        {
            Guid iidAvc = typeof(IApplicationViewCollection).GUID;
            IServiceProvider10 shell = CreateImmersiveShell();
            try
            {
                return (IApplicationViewCollection)shell.QueryService(ref iidAvc, ref iidAvc);
            }
            finally
            {
                ReleaseCom(shell);
            }
        }

        private static IVirtualDesktopPinnedApps GetVirtualDesktopPinnedApps()
        {
            Guid clsidPinned = new Guid("B5A399E7-1C87-46B8-88E9-FC5747B171BD");
            Guid iidPinned = typeof(IVirtualDesktopPinnedApps).GUID;
            IServiceProvider10 shell = CreateImmersiveShell();
            try
            {
                return (IVirtualDesktopPinnedApps)shell.QueryService(ref clsidPinned, ref iidPinned);
            }
            finally
            {
                ReleaseCom(shell);
            }
        }

        private static void ReleaseCom(object obj)
        {
            if (obj != null && Marshal.IsComObject(obj))
            {
                try { Marshal.ReleaseComObject(obj); } catch { }
            }
        }

        private static void Log(string message)
        {
            try
            {
                File.AppendAllText(LogPath, string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}{2}", DateTime.Now, message, Environment.NewLine));
            }
            catch { }
        }

        // ==================== WIN32 INTEROP ====================

        private delegate IntPtr WndProcDelegate(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WNDCLASSEX
        {
            public uint cbSize;
            public uint style;
            public WndProcDelegate lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
            public IntPtr hIconSm;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public int pt_x;
            public int pt_y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACKMOUSEEVENT
        {
            public uint cbSize;
            public uint dwFlags;
            public IntPtr hwndTrack;
            public uint dwHoverTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PAINTSTRUCT
        {
            public IntPtr hdc;
            public bool fErase;
            public RECT rcPaint;
            public bool fRestore;
            public bool fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public byte[] rgbReserved;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        private static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        private static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        private static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateWindowEx(
            uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle,
            int x, int y, int nWidth, int nHeight,
            IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll")]
        private static extern bool DestroyWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern void PostQuitMessage(int nExitCode);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        [DllImport("user32.dll")]
        private static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

        [DllImport("user32.dll")]
        private static extern bool UpdateWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr SetTimer(IntPtr hWnd, int nIDEvent, uint uElapse, IntPtr lpTimerFunc);

        [DllImport("user32.dll")]
        private static extern bool KillTimer(IntPtr hWnd, int uIDEvent);

        [DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, out RECT pvParam, uint fWinIni);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern IntPtr SetCapture(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT lpEventTrack);

        [DllImport("user32.dll")]
        private static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);

        [DllImport("user32.dll")]
        private static extern IntPtr SetCursor(IntPtr hCursor);

        [DllImport("user32.dll")]
        private static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT lpPaint);

        [DllImport("user32.dll")]
        private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int DrawText(IntPtr hDC, string lpchText, int nCount, ref RECT lpRect, uint uFormat);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int x1, int y1, int x2, int y2, int cx, int cy);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateSolidBrush(uint crColor);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreatePen(int fnPenStyle, int nWidth, uint crColor);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool RoundRect(IntPtr hdc, int left, int top, int right, int bottom, int width, int height);

        [DllImport("gdi32.dll")]
        private static extern bool Ellipse(IntPtr hdc, int left, int top, int right, int bottom);

        [DllImport("gdi32.dll")]
        private static extern bool MoveToEx(IntPtr hdc, int x, int y, IntPtr lpPoint);

        [DllImport("gdi32.dll")]
        private static extern bool LineTo(IntPtr hdc, int x, int y);

        [DllImport("gdi32.dll")]
        private static extern int SetBkMode(IntPtr hdc, int iBkMode);

        [DllImport("gdi32.dll")]
        private static extern uint SetTextColor(IntPtr hdc, uint crColor);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int w, int h, IntPtr hdcSrc, int xSrc, int ySrc, int rop);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFont(
            int nHeight, int nWidth, int nEscapement, int nOrientation, int fnWeight,
            uint fdwItalic, uint fdwUnderline, uint fdwStrikeOut, uint fdwCharSet,
            uint fdwOutputPrecision, uint fdwClipPrecision, uint fdwQuality, uint fdwPitchAndFamily,
            string lpszFace);
    }

    // COM Interfaces for Windows 10 1809 - 22H2 (Build 17763 - 19045)
    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
    internal interface IServiceProvider10
    {
        [return: MarshalAs(UnmanagedType.IUnknown)]
        object QueryService(ref Guid service, ref Guid riid);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("92CA9DCD-5622-4BBA-A805-5E9F541BD8C9")]
    internal interface IObjectArray
    {
        int GetCount();
        void GetAt(int index, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out object obj);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("372E1D3B-38D3-42E4-A15B-8AB2B178F513")]
    internal interface IApplicationView
    {
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
    internal interface IApplicationViewCollection
    {
        int GetViews(out IObjectArray array);
        int GetViewsByZOrder(out IObjectArray array);
        int GetViewsByAppUserModelId(string id, out IObjectArray array);
        [PreserveSig]
        int GetViewForHwnd(IntPtr hwnd, out IApplicationView view);
        int GetViewForApplication(object application, out IApplicationView view);
        int GetViewForAppUserModelId(string id, out IApplicationView view);
        int GetViewInFocus(out IntPtr view);
        int Unknown1(out IntPtr view);
        void RefreshCollection();
        int RegisterForApplicationViewChanges(object listener, out int cookie);
        int UnregisterForApplicationViewChanges(int cookie);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("FF72FFDD-BE7E-43FC-9C03-AD81681E88E4")]
    internal interface IVirtualDesktop
    {
        bool IsViewVisible(IApplicationView view);
        Guid GetId();
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("F31574D6-B682-4CDC-BD56-1827860ABEC6")]
    internal interface IVirtualDesktopManagerInternal
    {
        int GetCount();
        void MoveViewToDesktop(IApplicationView view, IVirtualDesktop desktop);
        bool CanViewMoveDesktops(IApplicationView view);
        IVirtualDesktop GetCurrentDesktop();
        void GetDesktops(out IObjectArray desktops);
        [PreserveSig]
        int GetAdjacentDesktop(IVirtualDesktop from, int direction, out IVirtualDesktop desktop);
        void SwitchDesktop(IVirtualDesktop desktop);
        IVirtualDesktop CreateDesktop();
        void RemoveDesktop(IVirtualDesktop desktop, IVirtualDesktop fallback);
        IVirtualDesktop FindDesktop(ref Guid desktopid);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("4CE81583-1E4C-4632-A621-07A53543148F")]
    internal interface IVirtualDesktopPinnedApps
    {
        bool IsAppIdPinned(string appId);
        void PinAppID(string appId);
        void UnpinAppID(string appId);
        bool IsViewPinned(IApplicationView applicationView);
        void PinView(IApplicationView applicationView);
        void UnpinView(IApplicationView applicationView);
    }
}
