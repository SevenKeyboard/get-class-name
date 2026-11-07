# get-class-name

Gets a window's class name on Windows 10+ using C# (.NET 10).

```csharp
using SevenKeyboard;

if (GetClassName.TryGet(window, out string name))
    Console.WriteLine(name);
```

`maxCount` defaults to 1024 and counts UTF-16 code units including the terminator.
Smaller buffers return the truncated name. On native failure or a nonpositive
count, `TryGet` returns false and `name` is empty; a count of 1 also returns false.

Version 2.0.0 separates success from the output value. Supports x64, x86 and NativeAOT.
