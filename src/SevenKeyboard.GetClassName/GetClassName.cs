//==============================================================
// getClassName — Gets the window class name for a given HWND
//
// GitHub: https://github.com/SevenKeyboard/get-class-name
// Author: SevenKeyboard Ltd. (2026)
// License: The Unlicense
//
// Documentation / References:
//   GetClassName function (winuser.h)
//     https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getclassname
//==============================================================

using System.Runtime.InteropServices;

namespace SevenKeyboard;

public static partial class GetClassName
{
    // maxCount includes the terminator and counts UTF-16 code units.
    public static unsafe bool TryGet(nint window, out string name, int maxCount = 1024)
    {
        name = "";
        if (maxCount <= 0)
            return false;

        char[] buffer = new char[maxCount];
        fixed (char* className = buffer)
        {
            int length = GetClassNameNative(window, className, maxCount);
            if (length == 0)
                return false;

            name = new string(className, 0, length);
            return true;
        }
    }

    [LibraryImport("user32.dll", EntryPoint = "GetClassNameW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static unsafe partial int GetClassNameNative(nint window, char* className, int maxCount);
}
