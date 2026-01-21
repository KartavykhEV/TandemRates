using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TandemRates
{
    public class WindowManager
    {
        // Delegate to handle the windows found
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        // WinAPI function to enumerate all windows
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        // WinAPI function to get the window text (title)
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        // WinAPI function to get window's class name
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        // WinAPI function to check if a window is visible
        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        public class WindowInfo
        {
            public IntPtr Handle { get; set; }
            public string Title { get; set; }
            public string ClassName { get; set; }
        }

        public static List<WindowInfo> GetAllWindows()
        {
            List<WindowInfo> windowList = new List<WindowInfo>();
            GCHandle listHandle = GCHandle.Alloc(windowList);
            try
            {
                EnumWindowsProc callback = new EnumWindowsProc((hWnd, lParam) =>
                {
                    // Filter invisible or non-titled windows if needed (optional)
                    if (IsWindowVisible(hWnd))
                    {
                        StringBuilder title = new StringBuilder(256);
                        GetWindowText(hWnd, title, title.Capacity);
                        StringBuilder className = new StringBuilder(256);
                        GetClassName(hWnd, className, className.Capacity);

                        windowList.Add(new WindowInfo
                        {
                            Handle = hWnd,
                            Title = title.ToString(),
                            ClassName = className.ToString()
                        });
                    }
                    return true; // Return true to continue enumeration
                });

                EnumWindows(callback, IntPtr.Zero);
            }
            finally
            {
                if (listHandle.IsAllocated)
                    listHandle.Free();
            }
            return windowList;
        }
    }
}
