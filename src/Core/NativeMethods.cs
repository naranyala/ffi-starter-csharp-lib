using System.Runtime.InteropServices;
using System.Text;
using ffi_starter_csharp_lib.Core.Models;

namespace ffi_starter_csharp_lib.Core;

internal static class NativeMethods
{
    private const string LibName = "my_lib";

    [DllImport(LibName, EntryPoint = "add")]
    public static extern int Add(int a, int b);

    [DllImport(LibName, EntryPoint = "hello")]
    public static extern void Hello();

    [DllImport(LibName, EntryPoint = "print_message")]
    public static extern void PrintMessage(string? msg);

    [DllImport(LibName, EntryPoint = "move_point")]
    public static extern void MovePoint(ref Point p, int dx, int dy);

    [DllImport(LibName, EntryPoint = "create_data")]
    public static extern IntPtr CreateData(int id, float value);

    [DllImport(LibName, EntryPoint = "destroy_data")]
    public static extern void DestroyData(IntPtr d);

    [DllImport(LibName, EntryPoint = "get_process_id")]
    public static extern int GetProcessId();

    [DllImport(LibName, EntryPoint = "get_system_uptime")]
    public static extern long GetSystemUptime();

    [DllImport(LibName, EntryPoint = "get_total_ram")]
    public static extern long GetTotalRam();

    [DllImport(LibName, EntryPoint = "get_free_ram")]
    public static extern long GetFreeRam();

    [DllImport(LibName, EntryPoint = "get_current_user_id")]
    public static extern int GetCurrentUserId();

    [DllImport(LibName, EntryPoint = "get_cpu_count")]
    public static extern int GetCpuCount();

    [DllImport(LibName, EntryPoint = "get_disk_free_space")]
    public static extern long GetDiskFreeSpace(string path);

    [DllImport(LibName, EntryPoint = "get_hostname")]
    public static extern void GetHostname(StringBuilder buffer, int maxLen);
}
