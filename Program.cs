using ffi_starter_csharp_lib.Services;
using ffi_starter_csharp_lib.Core.Models;

var sysProvider = new SystemServiceProvider();
var mathProvider = new MathServiceProvider();

Console.WriteLine("--- FFI Starter Abstraction Demo ---");

Console.WriteLine($"PID: {sysProvider.GetPid()}");
Console.WriteLine($"Hostname: {sysProvider.GetHostname()}");
Console.WriteLine($"CPU Cores: {sysProvider.GetCpuCount()}");
Console.WriteLine($"Free RAM: {sysProvider.GetFreeRamBytes() / 1024 / 1024} MB");

int sum = mathProvider.Add(10, 20);
Console.WriteLine($"10 + 20 = {sum}");

var pt = new Point { X = 10, Y = 10 };
mathProvider.MovePoint(ref pt, 5, -2);
Console.WriteLine($"Point moved to: {pt.X}, {pt.Y}");

Console.WriteLine("--- Demo Finished ---");
