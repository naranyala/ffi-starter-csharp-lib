using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using ffi_starter_csharp_lib.Core.Models;

namespace ffi_starter_csharp_lib.Core;

public delegate void NativeNotificationCallback([MarshalAs(UnmanagedType.LPStr)] string message);

public class NativeDataHandle : SafeHandle
{
    public NativeDataHandle(IntPtr handle) : base(IntPtr.Zero, true) 
    {
        SetHandle(handle);
    }

    public override bool IsInvalid => handle == IntPtr.Zero;

    protected override bool ReleaseHandle()
    {
        NativeMethods.DestroyData(handle);
        return true;
    }
}

internal static partial class NativeMethods
{
    private const string LibName = "my_lib";

    [LibraryImport(LibName, EntryPoint = "get_version")]
    public static partial IntPtr GetVersion();

    [LibraryImport(LibName, EntryPoint = "add")]
    public static partial int Add(int a, int b);

    [LibraryImport(LibName, EntryPoint = "hello")]
    public static partial void Hello();

    [LibraryImport(LibName, EntryPoint = "print_message", StringMarshalling = StringMarshalling.Utf8)]
    public static partial void PrintMessage(string? msg);

    [LibraryImport(LibName, EntryPoint = "move_point")]
    public static partial void MovePoint(ref Point p, int dx, int dy);

    [LibraryImport(LibName, EntryPoint = "create_data")]
    public static partial IntPtr CreateData(int id, float value);

    [LibraryImport(LibName, EntryPoint = "destroy_data")]
    public static partial void DestroyData(IntPtr d);

    [LibraryImport(LibName, EntryPoint = "register_callback")]
    public static partial void RegisterCallback(IntPtr callback);

    [LibraryImport(LibName, EntryPoint = "trigger_native_event", StringMarshalling = StringMarshalling.Utf8)]
    public static partial void TriggerNativeEvent(string eventMsg);

    [LibraryImport(LibName, EntryPoint = "get_process_id")]
    public static partial int GetProcessId();

    [LibraryImport(LibName, EntryPoint = "get_system_uptime")]
    public static partial long GetSystemUptime();

    [LibraryImport(LibName, EntryPoint = "get_total_ram")]
    public static partial long GetTotalRam();

    [LibraryImport(LibName, EntryPoint = "get_free_ram")]
    public static partial long GetFreeRam();

    [LibraryImport(LibName, EntryPoint = "get_current_user_id")]
    public static partial int GetCurrentUserId();

    [LibraryImport(LibName, EntryPoint = "get_cpu_count")]
    public static partial int GetCpuCount();

    [LibraryImport(LibName, EntryPoint = "get_disk_free_space", StringMarshalling = StringMarshalling.Utf8)]
    public static partial long GetDiskFreeSpace(string path);

    // LibraryImport does not support StringBuilder. We use an IntPtr for the buffer.
    [LibraryImport(LibName, EntryPoint = "get_hostname")]
    public static partial void GetHostname(IntPtr buffer, int maxLen);
}
