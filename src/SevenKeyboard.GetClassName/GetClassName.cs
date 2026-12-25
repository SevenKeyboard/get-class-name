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

        // The default already accommodates the Win32 class-name limit. Keep smaller
        // caller limits for truncation without allocating from an arbitrary count.
        int capacity = System.Math.Min(maxCount, 1024);
        char* buffer = stackalloc char[capacity];
        int length = GetClassNameNative(window, buffer, capacity);
        if (length <= 0 || length >= capacity)
            return false;

        name = new string(buffer, 0, length);
        return true;
    }

    [LibraryImport("user32.dll", EntryPoint = "GetClassNameW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static unsafe partial int GetClassNameNative(nint window, char* className, int maxCount);
}
