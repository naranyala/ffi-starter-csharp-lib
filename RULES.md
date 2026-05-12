# Project Rules: Strict C# and C Integration (FFI)

## 0. Rationale: Why FFI?
Integration with C is utilized in this codebase only when one or more of the following advantages are realized:
- **Performance**: Computational tasks that exceed the efficiency of the .NET JIT compiler.
- **Low-Level Access**: Direct interaction with system APIs, hardware, or memory-mapped I/O.
- **GC Pressure Reduction**: Managing large buffers in unmanaged memory to avoid Garbage Collector pauses.
- **Legacy Integration**: Leveraging existing, proven C libraries.

---

## 1. Maintainability & Synchronization (The Golden Rule)
The highest risk in FFI is the desynchronization of C and C# signatures.
- **Atomic Changes**: Any change to a C function signature in `/native` MUST be accompanied by a corresponding change in the `NativeMethods` C# class in the same commit.
- **Interface Documentation**: All shared structs and complex types MUST be documented in both the C header (`.h`) and the C# definition, specifying byte alignment and size.
- **No Implicit Types**: Avoid `void*` where a typed pointer can be used. If `IntPtr` is used in C#, explicitly comment what the pointer represents.

---

## 2. Memory Management Contract
To prevent memory leaks and access violations, the following ownership rules are **MANDATORY**:
- **C# Allocated $\rightarrow$ C**: C must treat this memory as read-only or temporary. C MUST NOT attempt to free memory allocated by the .NET runtime.
- **C Allocated $\rightarrow$ C#**: C# MUST NOT use `Marshal.FreeHGlobal` on memory allocated via `malloc` in C. A corresponding `EXPORT void free_resource(void* ptr)` function MUST be provided by the C library to handle cleanup.
- **Strings**: Use `string` for C# $\rightarrow$ C (automatic marshalling). For C $\rightarrow$ C#, use `IntPtr` and `Marshal.PtrToStringAnsi` to ensure explicit control over the lifetime.

---

## 3. Strict Implementation Standards

### 3.1 C-Side Standards
- **Visibility**: Use the `EXPORT` macro for every single function intended for FFI.
- **Header First**: No function shall be implemented in `.c` without a declaration in `.h`.
- **Pure Functions**: Prefer stateless functions to avoid complex global state management across the boundary.

### 3.2 C#-Side Standards
- **Encapsulation**: All `DllImport` declarations MUST reside in a `internal static class NativeMethods`. No native imports are allowed in business logic classes.
- **Explicit Mapping**: Always specify the `EntryPoint` explicitly to avoid confusion with C# method renaming.
- **Struct Layout**: All structs passed to C MUST be decorated with `[StructLayout(LayoutKind.Sequential)]`.

---

## 4. Error Handling
C does not have exceptions. To maintain stability:
- **Return Codes**: C functions MUST return an `int` or `enum` status code (e.g., `0` for success, negative for error).
- **C# Validation**: Every call to `NativeMethods` MUST be wrapped in a validation check that throws a meaningful C# `Exception` if the return code indicates failure.

---

## 5. Examples

### Example: Safe Memory Management (C-Allocated)
**C (`native/my_lib.h`)**:
```c
typedef struct { int id; float value; } Data;
EXPORT Data* create_data();
EXPORT void destroy_data(Data* d);
```
**C# (`Program.cs`)**:
```csharp
internal static class NativeMethods {
    [DllImport("my_lib", EntryPoint = "create_data")]
    public static extern IntPtr CreateData();

    [DllImport("my_lib", EntryPoint = "destroy_data")]
    public static extern void DestroyData(IntPtr d);
}

// Usage
IntPtr ptr = NativeMethods.CreateData();
try {
    // Use data...
} finally {
    NativeMethods.DestroyData(ptr); // Mandatory cleanup
}
```

## 6. Build Pipeline
1. `make`: Compiles C source to `bin/Debug/net10.0/libmy_lib.so`.
2. `dotnet run`: Executes C# application.
