# FFI Starter C# Lib

A professional boilerplate for integrating C native libraries into .NET applications using Foreign Function Interface (FFI) and P/Invoke.

## 🎯 Purpose
This project serves as a **starter template** for developers who need to augment C# applications with native C code. It is designed to demonstrate a production-ready architecture for multi-language integration, focusing on memory safety, maintainability, and build automation.

### Why use FFI in this project?
As detailed in `RULES.md`, FFI is leveraged here to:
- **Boost Performance**: Offload computationally intensive tasks to C.
- **System Access**: Interact directly with low-level OS APIs or hardware.
- **Reduce GC Pressure**: Manage large memory blocks in unmanaged space to avoid .NET Garbage Collector pauses.
- **Code Reuse**: Integrate existing, high-performance C libraries.

---

## 📁 Project Structure
```text
.
├── native/               # Native C source code and headers
│   ├── my_lib.c          # C implementation
│   └── my_lib.h          # C interface definitions
├── tests/                # XUnit test suite for FFI boundary
│   └── NativeTests.cs    # Edge-case and integration tests
├── NativeMethods.cs      # Internal C# wrappers for P/Invoke
├── Program.cs            # Application entry point and demo
├── Makefile              # Build automation for native libraries
├── RULES.md              # Strict development and synchronization rules
└── ffi-starter-csharp-lib.csproj
```

---

## 🚀 Getting Started

### Prerequisites
- **.NET 10.0 SDK**
- **GCC** (or equivalent C compiler)
- **Make**

### Build and Run
1. **Compile the native library**:
   ```bash
   make
   ```
   This generates `libmy_lib.so` and places it in the appropriate .NET output folders.

2. **Run the application**:
   ```bash
   dotnet run
   ```

### Running Tests
The project includes a rigorous test suite covering boundary conditions and memory lifecycles:
```bash
dotnet test tests/ffi-starter-csharp-lib.tests.csproj
```

---

## 🛠 Development Guidelines
This project enforces a strict synchronization contract between the C and C# layers to prevent memory corruption and segmentation faults.

**Before making any changes, read the [RULES.md](./RULES.md) file.**

Key mandates include:
- **Atomic Changes**: Updating C signatures and C# wrappers in the same commit.
- **Memory Ownership**: Strict rules on who allocates and who frees memory.
- **Error Handling**: Mandatory translation of C return codes into C# Exceptions.
- **Encapsulation**: All native imports must reside within the `NativeMethods` class.

---

## ⚖️ License
MIT
