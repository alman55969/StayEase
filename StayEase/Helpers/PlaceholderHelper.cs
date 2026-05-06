using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StayEase.Helpers
{
    public static class PlaceholderHelper
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg,
            IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        public static void Set(TextBox tb, string placeholder)
        {
            SendMessage(tb.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);
        }
    }
}