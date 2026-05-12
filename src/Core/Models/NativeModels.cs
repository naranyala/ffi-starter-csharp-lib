using System.Runtime.InteropServices;

namespace ffi_starter_csharp_lib.Core.Models;

[StructLayout(LayoutKind.Sequential)]
public struct Point
{
    public int X;
    public int Y;
}

[StructLayout(LayoutKind.Sequential)]
public struct Data
{
    public int Id;
    public float Value;
}
