using ffi_starter_csharp_lib.Core;
using ffi_starter_csharp_lib.Core.Models;
using System.Runtime.InteropServices;

namespace ffi_starter_csharp_lib.Services;

public class MathServiceProvider
{
    public MathServiceProvider()
    {
        IntPtr versionPtr = NativeMethods.GetVersion();
        string version = Marshal.PtrToStringAnsi(versionPtr) ?? "unknown";
        if (version != "1.0.0") 
        {
            throw new Exception($"Version mismatch! Expected 1.0.0, got {version}");
        }
    }

    public int Add(int a, int b) => NativeMethods.Add(a, b);

    public void MovePoint(ref Point p, int dx, int dy)
    {
        NativeMethods.MovePoint(ref p, dx, dy);
    }

    public NativeDataHandle CreateData(int id, float value)
    {
        IntPtr ptr = NativeMethods.CreateData(id, value);
        return new NativeDataHandle(ptr);
    }
}
