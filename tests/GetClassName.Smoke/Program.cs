using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SevenKeyboard;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

internal static partial class Program
{
    private static int checks;

    private static int Main()
    {
        try
        {
            Run();
            Console.WriteLine($"PASS: {checks} checks, {RuntimeInformation.ProcessArchitecture}.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static unsafe void Run()
    {
        // The supplementary character lets truncation split a UTF-16 surrogate pair.
        string expected = "A\U0001F600창_SevenKeyboard.GetClassName." + Environment.ProcessId;
        nint instance = GetModuleHandleW(0);
        ushort atom;
        fixed (char* className = expected)
        {
            WindowClass definition = new()
            {
                WindowProcedure = &WindowProcedure,
                Instance = instance,
                ClassName = className
            };
            atom = RegisterClassW(ref definition);
        }
        if (atom == 0)
            throw new Win32Exception(Marshal.GetLastPInvokeError());

        try
        {
            // WS_EX_NOACTIVATE, without WS_VISIBLE: never show or focus this test window.
            nint window = CreateWindowExW(0x08000000, expected, "", 0,
                0, 0, 0, 0, 0, 0, instance, 0);
            if (window == 0)
                throw new Win32Exception(Marshal.GetLastPInvokeError());

            try
            {
                Check(IsWindowVisible(window) == 0, "Window remains hidden.");
                Check(GetActiveWindow() != window && GetFocus() != window, "Window is inactive and unfocused.");
                Check(GetClassName.TryGet(window, out string name) && name == expected,
                    "Default buffer returns the full Unicode class name.");

                int[] counts = [1, 2, 3, 4, 5, expected.Length, expected.Length + 1, 1024, 2048, int.MaxValue];
                foreach (int count in counts)
                {
                    name = "previous value";
                    bool success = GetClassName.TryGet(window, out name, count);
                    string truncated = expected[..Math.Min(expected.Length, count - 1)];
                    Check(success == (count > 1), $"Success with maxCount={count}.");
                    Check(name == truncated, $"UTF-16 output with maxCount={count}.");
                }

                foreach (int count in new[] { 0, -1, int.MinValue })
                    CheckFailure(window, count);

                foreach (nint invalid in new nint[] { 0, -1 })
                {
                    CheckFailure(invalid, 1024);
                    CheckFailure(invalid, 2);
                    CheckFailure(invalid, 0);
                    CheckFailure(invalid, -1);
                }
            }
            finally
            {
                Check(DestroyWindow(window) != 0, "Destroy the owned window.");
            }

            CheckFailure(window, 1024);
        }
        finally
        {
            Check(UnregisterClassW(expected, instance) != 0, "Unregister the owned class.");
        }
    }

    private static void CheckFailure(nint window, int count)
    {
        string name = "previous value";
        Check(!GetClassName.TryGet(window, out name, count), $"Failure for HWND={window}, maxCount={count}.");
        Check(name == "", "Failure clears the output.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
        checks++;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvStdcall) })]
    private static nint WindowProcedure(nint window, uint message, nuint wParam, nint lParam) =>
        DefWindowProcW(window, message, wParam, lParam);

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct WindowClass
    {
        internal uint Style;
        internal delegate* unmanaged[Stdcall]<nint, uint, nuint, nint, nint> WindowProcedure;
        internal int ClassExtra;
        internal int WindowExtra;
        internal nint Instance;
        internal nint Icon;
        internal nint Cursor;
        internal nint Background;
        internal char* MenuName;
        internal char* ClassName;
    }

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW", SetLastError = true)]
    private static partial nint GetModuleHandleW(nint moduleName);

    [LibraryImport("user32.dll", EntryPoint = "RegisterClassW", SetLastError = true)]
    private static partial ushort RegisterClassW(ref WindowClass definition);

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    private static partial nint CreateWindowExW(uint extendedStyle, string className, string title, uint style,
        int x, int y, int width, int height, nint parent, nint menu, nint instance, nint parameter);

    [LibraryImport("user32.dll", EntryPoint = "DefWindowProcW")]
    private static partial nint DefWindowProcW(nint window, uint message, nuint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "DestroyWindow")]
    private static partial int DestroyWindow(nint window);

    [LibraryImport("user32.dll", EntryPoint = "UnregisterClassW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int UnregisterClassW(string className, nint instance);

    [LibraryImport("user32.dll", EntryPoint = "IsWindowVisible")]
    private static partial int IsWindowVisible(nint window);

    [LibraryImport("user32.dll", EntryPoint = "GetActiveWindow")]
    private static partial nint GetActiveWindow();

    [LibraryImport("user32.dll", EntryPoint = "GetFocus")]
    private static partial nint GetFocus();
}
