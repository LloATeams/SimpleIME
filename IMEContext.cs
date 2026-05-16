using System;
using System.Runtime.InteropServices;

namespace GeoGwoIME
{
    /// <summary>
    /// IME Context for Windows IME integration
    /// </summary>
    public class IMEContext
    {
        private readonly IntPtr _hwnd;
        private readonly PinyinIME _ime;
        
        public string CompositionString { get; private set; } = string.Empty;
        public string ReadingString { get; private set; } = string.Empty;
        public bool IsComposing { get; private set; }
        public int SelectionStart { get; private set; }
        public int SelectionLength { get; private set; }

        public event EventHandler? CompositionStarted;
        public event EventHandler? CompositionChanged;
        public event EventHandler? CompositionEnded;
        public event EventHandler? CandidatesChanged;

        public IMEContext(IntPtr hwnd, PinyinIME ime)
        {
            _hwnd = hwnd;
            _ime = ime;
        }

        public void StartComposition()
        {
            if (!IsComposing)
            {
                IsComposing = true;
                CompositionString = string.Empty;
                SelectionStart = 0;
                SelectionLength = 0;
                CompositionStarted?.Invoke(this, EventArgs.Empty);
            }
        }

        public void UpdateComposition(string text, int selStart = 0, int selLength = 0)
        {
            CompositionString = text;
            SelectionStart = selStart;
            SelectionLength = selLength;
            CompositionChanged?.Invoke(this, EventArgs.Empty);
        }

        public void EndComposition()
        {
            if (IsComposing)
            {
                IsComposing = false;
                var result = CompositionString;
                CompositionString = string.Empty;
                ReadingString = string.Empty;
                CompositionEnded?.Invoke(this, EventArgs.Empty);
            }
        }

        public void SetCandidates(string[] candidates)
        {
            CandidatesChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Reset()
        {
            IsComposing = false;
            CompositionString = string.Empty;
            ReadingString = string.Empty;
            SelectionStart = 0;
            SelectionLength = 0;
        }
    }

    /// <summary>
    /// Windows IME message constants
    /// </summary>
    public static class IMEConstants
    {
        public const int WM_IME_STARTCOMPOSITION = 0x010D;
        public const int WM_IME_ENDCOMPOSITION = 0x010E;
        public const int WM_IME_COMPOSITION = 0x010F;
        public const int WM_IME_SETCONTEXT = 0x0281;
        public const int WM_IME_NOTIFY = 0x0282;
        public const int WM_IME_CONTROL = 0x0283;
        public const int WM_IME_COMPOSITIONFULL = 0x0284;
        public const int WM_IME_SELECT = 0x0285;
        public const int WM_IME_CHAR = 0x0286;

        public const int GCS_COMPREADSTR = 0x0001;
        public const int GCS_COMPREADATTR = 0x0002;
        public const int GCS_COMPREADCLAUSE = 0x0004;
        public const int GCS_COMPSTR = 0x0008;
        public const int GCS_COMPATTR = 0x0010;
        public const int GCS_COMPCLAUSE = 0x0020;
        public const int GCS_CURSORPOS = 0x0080;
        public const int GCS_DELTASTART = 0x0100;
        public const int GCS_RESULTREADSTR = 0x0200;
        public const int GCS_RESULTREADCLAUSE = 0x0400;
        public const int GCS_RESULTSTR = 0x0800;
        public const int GCS_RESULTCLAUSE = 0x1000;

        public const int ISC_SHOWUICANDIDATEWINDOW = 0x00000001;
        public const int ISC_SHOWUIALLCANDIDATES = 0x00000001;

        public const int IMN_SETCONVERSIONMODE = 0x0001;
        public const int IMN_SETSENTENCEMODE = 0x0002;
        public const int IMN_SETOPENCLOSE = 0x0003;
        public const int IMN_SETSTATUSWINDOWPOS = 0x0006;
        public const int IMN_GUIDELINE = 0x0007;
        public const int IMN_PRIVATE = 0x000C;
    }
}
