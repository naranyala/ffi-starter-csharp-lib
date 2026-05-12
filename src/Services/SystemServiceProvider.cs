using ffi_starter_csharp_lib.Core;
using System.Runtime.InteropServices;

namespace ffi_starter_csharp_lib.Services;

public class SystemServiceProvider
{
    public int GetPid() => NativeMethods.GetProcessId();
    public long GetUptimeSeconds() => NativeMethods.GetSystemUptime();
    public long GetTotalRamBytes() => NativeMethods.GetTotalRam();
    public long GetFreeRamBytes() => NativeMethods.GetFreeRam();
    public int GetUserId() => NativeMethods.GetCurrentUserId();
    public int GetCpuCount() => NativeMethods.GetCpuCount();
    public long GetDiskFreeSpace(string path) => NativeMethods.GetDiskFreeSpace(path);
    
    public string GetHostname()
    {
        int maxLen = 256;
        IntPtr buffer = Marshal.AllocHGlobal(maxLen);
        try
        {
            NativeMethods.GetHostname(buffer, maxLen);
            return Marshal.PtrToStringAnsi(buffer) ?? "unknown";
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }
}
