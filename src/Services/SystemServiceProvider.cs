using ffi_starter_csharp_lib.Core;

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
        var sb = new System.Text.StringBuilder(256);
        NativeMethods.GetHostname(sb, sb.Capacity);
        return sb.ToString();
    }
}
