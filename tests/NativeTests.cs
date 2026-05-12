using Xunit;
using System.Runtime.InteropServices;
using ffi_starter_csharp_lib.Core;
using ffi_starter_csharp_lib.Core.Models;
using ffi_starter_csharp_lib.Services;

namespace ffi_starter_csharp_lib.tests;

public class NativeTests
{
    [Theory]
    [InlineData(10, 20, 30)]
    [InlineData(-1, -1, -2)]
    [InlineData(0, 0, 0)]
    [InlineData(int.MaxValue, 0, int.MaxValue)]
    public void Add_ReturnsCorrectSum(int a, int b, int expected)
    {
        var math = new MathServiceProvider();
        int result = math.Add(a, b);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void PrintMessage_HandlesVariousStrings()
    {
        // Testing that it doesn't crash
        NativeMethods.PrintMessage("Valid String");
        NativeMethods.PrintMessage("");
        NativeMethods.PrintMessage(null);
    }

    [Fact]
    public void MovePoint_UpdatesCoordinatesCorrectly()
    {
        var math = new MathServiceProvider();
        var pt = new Point { X = 10, Y = 20 };
        math.MovePoint(ref pt, 5, -10);
        
        Assert.Equal(15, pt.X);
        Assert.Equal(10, pt.Y);
    }

    [Fact]
    public void MovePoint_ZeroMovement_DoesNotChangePoint()
    {
        var math = new MathServiceProvider();
        var pt = new Point { X = 10, Y = 20 };
        math.MovePoint(ref pt, 0, 0);
        
        Assert.Equal(10, pt.X);
        Assert.Equal(20, pt.Y);
    }

    [Fact]
    public void DataLifecycle_AllocatesAndDeallocatesCorrectly()
    {
        int id = 42;
        float val = 3.14159f;
        
        IntPtr ptr = NativeMethods.CreateData(id, val);
        
        Assert.NotEqual(IntPtr.Zero, ptr);
        
        var data = Marshal.PtrToStructure<Data>(ptr);
        Assert.Equal(id, data.Id);
        Assert.Equal(val, data.Value);
        
        NativeMethods.DestroyData(ptr);
    }

    [Fact]
    public void DestroyData_HandlesNullPointer()
    {
        // Testing that C side handles NULL in destroy_data (free(NULL) is a no-op in C)
        NativeMethods.DestroyData(IntPtr.Zero);
    }

    [Fact]
    public void GetCurrentUserId_ReturnsValidId()
    {
        var sys = new SystemServiceProvider();
        int uid = sys.GetUserId();
        Assert.True(uid >= 0);
    }

    [Fact]
    public void GetCpuCount_ReturnsPositiveValue()
    {
        var sys = new SystemServiceProvider();
        int cores = sys.GetCpuCount();
        Assert.True(cores > 0);
    }

    [Fact]
    public void GetDiskFreeSpace_ReturnsValidValueForRoot()
    {
        var sys = new SystemServiceProvider();
        long freeSpace = sys.GetDiskFreeSpace("/");
        Assert.True(freeSpace > 0);
    }

    [Fact]
    public void GetHostname_ReturnsNonEmptyString()
    {
        var sys = new SystemServiceProvider();
        string hostname = sys.GetHostname();
        
        Assert.False(string.IsNullOrWhiteSpace(hostname));
        Assert.NotEqual("unknown", hostname);
    }
}
