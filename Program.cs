using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Forms;

namespace GeoGwoIME
{
    public class Program
    {
        private static DispatcherTimer? _hideTimer;
        private static InputWindow? _inputWindow;
        private static PinyinIME? _pinyinIME;
        private static NotifyIcon? _notifyIcon;
        private static ContextMenuStrip? _contextMenu;

        // Windows API for keyboard hook
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        // GetForegroundWindow - get current focused window
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        // SendInput - send key strokes to system
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        // GetKeyboardState - get current keyboard state
        [DllImport("user32.dll")]
        private static extern bool GetKeyboardState(byte[] lpKeyState);

        // ToUnicode - convert virtual key to character
        [DllImport("user32.dll")]
        private static extern int ToUnicode(uint wVirtKey, uint wScanCode, byte[] lpKeyState,
            [Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pwszBuff,
            int cchBuff, uint wFlags);

        // MapVirtualKey - get scan code from virtual key
        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_UNICODE = 0x0004;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        private static IntPtr _hookId = IntPtr.Zero;
        private static LowLevelKeyboardProc? _proc;

        [System.STAThreadAttribute()]
        public static void Main(string[] args)
        {
            Console.WriteLine("GeoGwo输入法 启动中...");

            // Initialize components
            _pinyinIME = new PinyinIME();
            _inputWindow = new InputWindow(_pinyinIME);
            _inputWindow.ShowInTaskbar = false;
            _inputWindow.Topmost = true;

            // Setup global keyboard hook
            _proc = HookCallback;
            using var curProcess = System.Diagnostics.Process.GetCurrentProcess();
            using var curModule = curProcess.MainModule;
            if (curModule != null)
            {
                _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(curModule.ModuleName)!, 0);
            }

            // Setup hide timer
            _hideTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _hideTimer.Tick += (s, e) =>
            {
                _hideTimer.Stop();
                _inputWindow?.Dispatcher.Invoke(() => _inputWindow?.HideWindow());
            };

            // Wire up IME events - only use InputWindow's built-in handlers
            _pinyinIME.CommitText += (s, text) =>
            {
                try
                {
                    _inputWindow?.Dispatcher.Invoke(() =>
                    {
                        SendStringToFocusWindow(text);
                        _inputWindow?.HideWindow();
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] CommitText: {ex.Message}");
                }
            };

            // Setup system tray icon
            SetupNotifyIcon();

            // Run WPF application (hidden)
            var app = new System.Windows.Application();
            app.Run(_inputWindow);

            // Cleanup
            Cleanup();
        }

        private static void SetupNotifyIcon()
        {
            _contextMenu = new ContextMenuStrip();
            _contextMenu.Items.Add("启用/禁用输入法 (Ctrl+Space)", null, (s, e) => ToggleIME());
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add("显示候选窗口", null, (s, e) => ShowInputWindow());
            _contextMenu.Items.Add(new ToolStripSeparator());
            _contextMenu.Items.Add("退出", null, (s, e) => ExitApplication());

            _notifyIcon = new NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                Text = "GeoGwo输入法 - 运行中",
                Visible = true,
                ContextMenuStrip = _contextMenu
            };

            _notifyIcon.DoubleClick += (s, e) => ShowInputWindow();
        }

        private static void ToggleIME()
        {
            if (_pinyinIME != null)
            {
                _pinyinIME.Enabled = !_pinyinIME.Enabled;
                var status = _pinyinIME.Enabled ? "已启用" : "已禁用";
                _notifyIcon?.ShowBalloonTip(1000, "GeoGwo输入法", $"输入法 {status}，按 Ctrl+Space 切换", ToolTipIcon.Info);
                
                if (!_pinyinIME.Enabled)
                {
                    _inputWindow?.Dispatcher.Invoke(() =>
                    {
                        _inputWindow?.HideWindow();
                        _pinyinIME?.Reset();
                    });
                }
            }
        }

        private static void ShowInputWindow()
        {
            _inputWindow?.Dispatcher.Invoke(() =>
            {
                _inputWindow?.ShowWindow();
                _inputWindow?.Activate();
            });
        }

        private static void ExitApplication()
        {
            Cleanup();
            System.Windows.Application.Current?.Shutdown();
        }

        private static void ResetHideTimer()
        {
            _hideTimer?.Stop();
            _hideTimer?.Start();
        }

        private static void SendStringToFocusWindow(string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            foreach (char c in text)
            {
                SendChar(c);
            }
        }

        private static void SendChar(char c)
        {
            // Use SendInput with Unicode to send character
            var inputs = new INPUT[2];

            // Key down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = 0;
            inputs[0].u.ki.wScan = c;
            inputs[0].u.ki.dwFlags = KEYEVENTF_UNICODE;
            inputs[0].u.ki.time = 0;
            inputs[0].u.ki.dwExtraInfo = IntPtr.Zero;

            // Key up
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].u.ki.wVk = 0;
            inputs[1].u.ki.wScan = c;
            inputs[1].u.ki.dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP;
            inputs[1].u.ki.time = 0;
            inputs[1].u.ki.dwExtraInfo = IntPtr.Zero;

            SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
            {
                int vkCode = Marshal.ReadInt32(lParam);
                var key = (System.Windows.Input.Key)vkCode;

                // Handle Ctrl+Space to toggle IME
                if (System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control)
                {
                    if (key == System.Windows.Input.Key.Space)
                    {
                        _pinyinIME!.Enabled = !_pinyinIME.Enabled;
                        if (!_pinyinIME.Enabled)
                        {
                            _inputWindow?.Dispatcher.Invoke(() =>
                            {
                                _inputWindow?.HideWindow();
                                _pinyinIME?.Reset();
                            });
                        }
                        return (IntPtr)1; // Suppress key
                    }
                }

                // When IME is enabled, capture alphabetic keys
                if (_pinyinIME != null && _pinyinIME.Enabled)
                {
                    // Check if this is a letter key
                    bool isLetter = (vkCode >= 0x41 && vkCode <= 0x5A) || 
                                     (vkCode >= 0x61 && vkCode <= 0x7A);

                    // Check if Shift is pressed
                    bool shiftPressed = (System.Windows.Input.Keyboard.Modifiers & 
                                         System.Windows.Input.ModifierKeys.Shift) != 0;

                    if (isLetter || key == System.Windows.Input.Key.Space || 
                        key == System.Windows.Input.Key.Back || key == System.Windows.Input.Key.Escape ||
                        key == System.Windows.Input.Key.D1 || key == System.Windows.Input.Key.D2 ||
                        key == System.Windows.Input.Key.D3 || key == System.Windows.Input.Key.D4 ||
                        key == System.Windows.Input.Key.D5 || key == System.Windows.Input.Key.D6 ||
                        key == System.Windows.Input.Key.D7 || key == System.Windows.Input.Key.D8 ||
                        key == System.Windows.Input.Key.D9 || key == System.Windows.Input.Key.D0)
                    {
                        // Show input window
                        _inputWindow?.Dispatcher.Invoke(() =>
                        {
                            _inputWindow?.ShowWindow();
                            _inputWindow?.Activate();
                        });
                        ResetHideTimer();

                        // Handle special keys
                        if (key == System.Windows.Input.Key.Space)
                        {
                            if (_pinyinIME.PinyinInput.Length > 0)
                            {
                                // Select first candidate or commit current pinyin
                                _pinyinIME.SelectCandidate(0);
                            }
                            else
                            {
                                SendChar(' ');
                            }
                            return (IntPtr)1;
                        }
                        else if (key == System.Windows.Input.Key.Back)
                        {
                            _pinyinIME.ProcessKey('\b');
                            return (IntPtr)1;
                        }
                        else if (key == System.Windows.Input.Key.Escape)
                        {
                            _pinyinIME.Reset();
                            _inputWindow?.Dispatcher.Invoke(() => _inputWindow?.HideWindow());
                            return (IntPtr)1;
                        }
                        else if (key >= System.Windows.Input.Key.D1 && key <= System.Windows.Input.Key.D9)
                        {
                            int index = key - System.Windows.Input.Key.D1;
                            if (index < _pinyinIME.Candidates.Count)
                            {
                                _pinyinIME.SelectCandidate(index);
                            }
                            return (IntPtr)1;
                        }
                        else if (isLetter)
                        {
                            char letter = (char)vkCode;
                            if (!shiftPressed)
                            {
                                letter = char.ToLower(letter);
                            }
                            _pinyinIME.ProcessKey(letter);
                            return (IntPtr)1;
                        }
                    }
                }
            }

            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        public static void Cleanup()
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            if (_hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
        }
    }
}
