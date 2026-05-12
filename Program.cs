using ffi_starter_csharp_lib.Services;
using ffi_starter_csharp_lib.Core;
using ffi_starter_csharp_lib.Core.Models;
using System.Runtime.InteropServices;

var sysProvider = new SystemServiceProvider();
var mathProvider = new MathServiceProvider();

Console.WriteLine("--- Industrial FFI Demo ---");

// 1. Version Check
IntPtr vPtr = NativeMethods.GetVersion();
Console.WriteLine($"Native Library Version: {Marshal.PtrToStringAnsi(vPtr)}");

// 2. System APIs
Console.WriteLine($"Hostname: {sysProvider.GetHostname()}");
Console.WriteLine($"CPU Cores: {sysProvider.GetCpuCount()}");

// 3. SafeHandle Demo
using (var dataHandle = mathProvider.CreateData(1, 3.14f))
{
    Console.WriteLine("Allocated native data using SafeHandle. Cleanup is automatic.");
    // Use dataHandle.DangerousGetHandle() to access the pointer
}
Console.WriteLine("SafeHandle released native memory.");

// 4. Callback Demo
NativeNotificationCallback callback = (msg) => {
    Console.WriteLine($"[C# Callback] Received event from C: {msg}");
};

GCHandle callbackHandle = GCHandle.Alloc(callback);
try 
{
    NativeMethods.RegisterCallback(Marshal.GetFunctionPointerForDelegate(callback));
    Console.WriteLine("Registered callback. Triggering event from C...");
    NativeMethods.TriggerNativeEvent("Hello from the C Core!");
}
finally 
{
    callbackHandle.Free();
}

Console.WriteLine("--- Demo Finished ---");
