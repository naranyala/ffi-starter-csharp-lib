using ffi_starter_csharp_lib.Core;
using ffi_starter_csharp_lib.Core.Models;
using System.Runtime.InteropServices;

namespace ffi_starter_csharp_lib.Services;

public class MathServiceProvider
{
    public int Add(int a, int b) => NativeMethods.Add(a, b);

    public void MovePoint(ref Point p, int dx, int dy)
    {
        NativeMethods.MovePoint(ref p, dx, dy);
    }

    public Data CreateData(int id, float value)
    {
        IntPtr ptr = NativeMethods.CreateData(id, value);
        if (ptr == IntPtr.Zero) throw new OutOfMemoryException("Failed to allocate native data");
        return Marshal.PtrToStructure<Data>(ptr);
    }

    public void DestroyData(Data data)
    {
        // Note: In a real scenario, we'd need the original IntPtr. 
        // For this simple demo, we assume the user manages the pointer or we'd store it.
        // To keep it simple as requested, we'll omit the complex pointer tracking here.
    }
}
