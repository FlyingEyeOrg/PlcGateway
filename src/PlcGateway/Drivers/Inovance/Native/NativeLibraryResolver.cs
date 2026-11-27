using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Inovance.EtherNetIP.Native
{
    /// <summary>
    /// 原生库查找器。
    /// <para>
    /// NuGet 包把汇川 native DLL 放在 <c>runtimes/win-x86/native</c> 与 <c>runtimes/win-x64/native</c> 下，
    /// 只有「按运行时标识（RID）发布」的场景（例如 <c>dotnet publish -r win-x64</c>）才会由宿主把它们
    /// 铺到应用目录。普通 <c>dotnet build</c>、.NET Framework 项目、以及 AnyCPU 项目都只会看到
    /// <c>runtimes/&lt;rid&gt;/native</c> 这一层子目录，默认的 P/Invoke 探测路径不含它们，
    /// 于是会抛 <see cref="DllNotFoundException"/>。
    /// </para>
    /// <para>
    /// 这里在 .NET Core 3.0+ 上用 <c>NativeLibrary.SetDllImportResolver</c> 按进程位数解析，
    /// 在 .NET Framework 上直接按完整路径预加载，两边都保证 32 位进程只加载 win-x86、
    /// 64 位进程只加载 win-x64。
    /// 因为本库同时面向 netstandard2.0/2.1，<c>NativeLibrary</c> 类型只能通过运行时反射访问。
    /// </para>
    /// </summary>
    internal static class NativeLibraryResolver
    {
        private const string NativeLibraryName = "EipTagSimple";

        private const string NativeLibraryTypeName =
            "System.Runtime.InteropServices.NativeLibrary, System.Runtime.InteropServices";

        private static readonly object _syncLock = new object();

        /// <summary>
        /// 已加载的原生库句柄。键是 DllImport 里写的库名。
        /// </summary>
        private static readonly Dictionary<string, IntPtr> _handles =
            new Dictionary<string, IntPtr>(StringComparer.OrdinalIgnoreCase);

        private static bool _initialized;
        private static string? _nativeDirectory;

        /// <summary>
        /// 当前进程位数对应的运行时标识。
        /// </summary>
        public static string PlatformRuntimeIdentifier => IntPtr.Size == 8 ? "win-x64" : "win-x86";

        /// <summary>
        /// 原生库所在目录；未找到时为 <c>null</c>。
        /// </summary>
        public static string? NativeDirectory
        {
            get
            {
                Initialize();
                return _nativeDirectory;
            }
        }

        /// <summary>
        /// 定位并加载原生库。多次调用只会生效一次。
        /// </summary>
        public static void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            lock (_syncLock)
            {
                if (_initialized)
                {
                    return;
                }

                _initialized = true;
                _nativeDirectory = FindNativeDirectory();

                if (_nativeDirectory == null)
                {
                    return;
                }

                if (!TryInstallDotNetCoreResolver())
                {
                    // .NET Framework 没有 SetDllImportResolver：按完整路径预加载。
                    // 模块一旦以 "EipTagSimple.dll" 的名字进入进程，后续 P/Invoke 的
                    // LoadLibrary("EipTagSimple.dll") 会直接命中已加载的模块。
                    LoadNativeLibrary(Path.Combine(_nativeDirectory, NativeLibraryName + ".dll"));
                }
            }
        }

        /// <summary>
        /// 原生库确实找不到时，给出比 <see cref="DllNotFoundException"/> 更容易定位问题的提示。
        /// </summary>
        public static void ThrowIfMissing()
        {
            if (NativeDirectory != null)
            {
                return;
            }

            throw new DllNotFoundException(
                "找不到汇川 EIP 原生库 \"" + NativeLibraryName + ".dll\""
                + "（当前进程：" + PlatformRuntimeIdentifier + "，运行时：" + RuntimeDescription() + "）。"
                + "请确认应用目录下存在 runtimes\\" + PlatformRuntimeIdentifier + "\\native\\" + NativeLibraryName + ".dll，"
                + "或者该 DLL 已直接位于应用目录，并且位数与当前进程一致"
                + "（32 位进程需要 win-x86，64 位进程需要 win-x64）。");
        }

        private static string RuntimeDescription()
        {
            try
            {
                return RuntimeInformation.FrameworkDescription;
            }
            catch (Exception)
            {
                return ".NET " + Environment.Version;
            }
        }

        private static bool IsHandled(string libraryName)
        {
            return libraryName != null
                && (string.Equals(libraryName, NativeLibraryName, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(libraryName, NativeLibraryName + ".dll", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 在输出目录、加载目录以及调用方程序集所在目录里查找 <c>runtimes/&lt;rid&gt;/native</c>，
        /// 同时兼容 RID 发布后 native 资产被直接铺到应用目录的情况。
        /// </summary>
        private static string? FindNativeDirectory()
        {
            var runtimeFolder = Path.Combine("runtimes", PlatformRuntimeIdentifier, "native");

            foreach (var root in EnumerateSearchRoots())
            {
                try
                {
                    var candidate = Path.Combine(root, runtimeFolder);
                    if (File.Exists(Path.Combine(candidate, NativeLibraryName + ".dll")))
                    {
                        return candidate;
                    }

                    if (File.Exists(Path.Combine(root, NativeLibraryName + ".dll")))
                    {
                        return root;
                    }
                }
                catch (IOException)
                {
                    // 候选目录不可访问时继续尝试下一个。
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            return null;
        }

        private static IEnumerable<string> EnumerateSearchRoots()
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var candidates = new[]
            {
                AppContext.BaseDirectory,
                SafeGetDirectory(typeof(NativeLibraryResolver).Assembly),
                SafeGetDirectory(Assembly.GetEntryAssembly()),
                Environment.CurrentDirectory,
            };

            foreach (var candidate in candidates)
            {
                if (!string.IsNullOrEmpty(candidate) && seen.Add(candidate!))
                {
                    yield return candidate!;
                }
            }
        }

        private static string? SafeGetDirectory(Assembly? assembly)
        {
            if (assembly == null || assembly.IsDynamic)
            {
                return null;
            }

            try
            {
                var location = assembly.Location;
                return string.IsNullOrEmpty(location) ? null : Path.GetDirectoryName(location);
            }
            catch (NotSupportedException)
            {
                return null;
            }
        }

        /// <summary>
        /// 在 .NET Core 3.0+ 上注册 <c>SetDllImportResolver</c>；运行时没有该 API 时返回 <c>false</c>。
        /// </summary>
        private static bool TryInstallDotNetCoreResolver()
        {
            var nativeLibraryType = Type.GetType(NativeLibraryTypeName, throwOnError: false);
            var setDllImportResolver = nativeLibraryType == null
                ? null
                : FindStaticMethod(nativeLibraryType, "SetDllImportResolver", 2);

            if (setDllImportResolver == null)
            {
                return false;
            }

            // 委托类型必须是运行时真正的 DllImportResolver，否则反射调用会报参数类型不匹配。
            var resolverType = setDllImportResolver.GetParameters()[1].ParameterType;
            var target = typeof(NativeLibraryResolver).GetMethod(
                nameof(ResolveForDotNetCore),
                BindingFlags.NonPublic | BindingFlags.Static);

            if (target == null)
            {
                return false;
            }

            var resolver = Delegate.CreateDelegate(resolverType, target);

            try
            {
                setDllImportResolver.Invoke(null, new object[] { typeof(NativeLibraryResolver).Assembly, resolver });
                return true;
            }
            catch (TargetInvocationException)
            {
                // 已经注册过解析器（例如宿主先注册了）时会抛异常，退回按路径预加载。
                return false;
            }
        }

        /// <summary>
        /// 与 <c>DllImportResolver</c> 签名一致，由 <see cref="TryInstallDotNetCoreResolver"/> 转成运行时委托。
        /// </summary>
        private static IntPtr ResolveForDotNetCore(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (!IsHandled(libraryName))
            {
                return IntPtr.Zero;
            }

            IntPtr handle;

            lock (_syncLock)
            {
                if (_handles.TryGetValue(libraryName, out handle))
                {
                    return handle;
                }

                var path = _nativeDirectory == null
                    ? null
                    : Path.Combine(_nativeDirectory, NativeLibraryName + ".dll");

                if (path == null || !File.Exists(path))
                {
                    // IntPtr.Zero 表示交回默认探测逻辑（例如 native 资产已在应用目录里）。
                    return IntPtr.Zero;
                }

                handle = LoadNativeLibrary(path);
                _handles[libraryName] = handle;
            }

            return handle;
        }

        /// <summary>
        /// 按完整路径加载原生库，并先加载同目录下的依赖。
        /// 优先用 <c>NativeLibrary.Load</c>，.NET Framework 上退回 <c>LoadLibraryW</c>。
        /// </summary>
        private static IntPtr LoadNativeLibrary(string path)
        {
            if (!File.Exists(path))
            {
                throw new DllNotFoundException(
                    "无法加载原生库 \"" + path + "\"：文件不存在。当前进程位数对应 "
                    + PlatformRuntimeIdentifier + "。");
            }

            var nativeLibraryType = Type.GetType(NativeLibraryTypeName, throwOnError: false);
            var load = nativeLibraryType == null ? null : FindStaticMethod(nativeLibraryType, "Load", 1);

            if (load != null)
            {
                try
                {
                    return (IntPtr)load.Invoke(null, new object[] { path })!;
                }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    throw new DllNotFoundException(BuildBitnessMessage(path), ex.InnerException);
                }
            }

            // .NET Framework 下按完整路径 LoadLibrary 时，不会搜索该 DLL 自己所在的目录，
            // 所以 EipTagSimple.dll 依赖的 ethernetip.dll / VC 运行库必须先用同目录的完整路径加载。
            PreloadDependencies(Path.GetDirectoryName(path)!);

            var handle = LoadLibraryW(path);
            if (handle == IntPtr.Zero)
            {
                throw new DllNotFoundException(
                    BuildBitnessMessage(path) + " Win32 错误码：" + Marshal.GetLastWin32Error() + "。");
            }

            return handle;
        }

        /// <summary>
        /// 先把原生库同目录下的依赖加载进进程，避免按完整路径加载时找不到它们。
        /// </summary>
        private static void PreloadDependencies(string directory)
        {
            var dependencies = new[]
            {
                "msvcp140.dll",
                "vcruntime140.dll",
                "vcruntime140_1.dll",
                "ethernetip.dll",
            };

            foreach (var dependency in dependencies)
            {
                var dependencyPath = Path.Combine(directory, dependency);
                if (File.Exists(dependencyPath))
                {
                    // 失败时留给主库的加载错误去暴露具体原因。
                    LoadLibraryW(dependencyPath);
                }
            }
        }

        private static string BuildBitnessMessage(string path)
        {
            return "无法加载原生库 \"" + path + "\"。请确认文件存在，并且位数与当前进程（"
                + PlatformRuntimeIdentifier + "）一致。";
        }

        /// <summary>
        /// 取第一个指定名称、指定参数个数的公开静态方法。
        /// 用参数个数匹配而不是精确类型匹配，是因为 <c>NativeLibrary</c> 只在运行时才存在。
        /// </summary>
        private static MethodInfo? FindStaticMethod(Type type, string name, int parameterCount)
        {
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (method.Name == name && method.GetParameters().Length == parameterCount)
                {
                    return method;
                }
            }

            return null;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryW(string lpFileName);
    }
}
