# PlcGateway

`PlcGateway` 是一个面向工业自动化场景的 PLC 通信网关库，当前提供以下驱动：

- `PlcGateway.Drivers.Inovance`：汇川 PLC 驱动
- `PlcGateway.Drivers.Beckhoff`：倍福 PLC 驱动

项目面向 Windows 环境使用，支持 x86 / x64 发布与运行。

## 特性

- 统一的读写接口
- 支持基础类型与驱动专用数据类型
- 汇川驱动打包了对应运行时的 native DLL
- 支持 GitHub Actions 自动打包与发布到 NuGet
- 适合上位机、工控服务和数据采集程序

## 安装

```bash
dotnet add package PlcGateway
```

## 快速开始

### 倍福驱动

```csharp
using PlcGateway.Drivers.Beckhoff;

using var driver = new BeckhoffAdsIndexDriver(
	"192.168.250.111.1.1",
	851);

driver.Connect();
var value = driver.Read<int>("[0x4020,0]");
driver.Write("[0x4020,0]", 123);
driver.Disconnect();
```

倍福驱动固定使用 `Beckhoff.TwinCAT.Ads 4.4.71`，同一套 API 可连接 TwinCAT 2 和 TwinCAT 3：

- TwinCAT 2 PLC Runtime 常用端口为 `801`、`811`、`821`、`831`。
- TwinCAT 3 PLC Runtime 常用端口为 `851`、`852`、`853`、`854`。
- `192.168.250.111` 是设备 IP；`192.168.250.111.1.1` 形式的是 AMS Net ID，两者不能混用。
- 运行程序的 Windows 设备需要安装并启动 TwinCAT ADS Router，并正确配置 AMS Route。

### 汇川驱动

```csharp
using System.Net;
using PlcGateway.Drivers.Inovance;

var driver = new InovanceEipDriver(
	IPAddress.Parse("192.168.0.1"),		// 本机地址
	IPAddress.Parse("192.168.0.10"));	// PLC 地址

driver.Connect();
var value = driver.Read<int>("D100");
driver.Write("D100", 123);
driver.Disconnect();
```

汇川提供两个驱动，区别在于封装的原生接口：

| 驱动 | 原生接口 | 特点 |
| --- | --- | --- |
| `InovanceEipDriver` | `EipReadTagExt` / `EipWriteTagExt` | 单次传输上限 1994 字节 |
| `InovanceEipExtendedDriver` | `EipReadTagExt2` / `EipWriteTagExt3` | 结构体封装、无字节数上限、带标签扫描 |

## 从 1.x 升级

2.0 统一了命名规范，主要变化：

| 1.x | 2.0 |
| --- | --- |
| `IPLCDriver` | `IPlcDriver` |
| `InovanceEIPDriver` | `InovanceEipDriver` |
| `ExInovanceEIPDriver` | `InovanceEipExtendedDriver` |
| `DataType` | `PlcDataType` |
| `Bits8Bit` / `Bits16Bit` / `Bits32Bit` / `Bits64Bit` | `Bits8` / `Bits16` / `Bits32` / `Bits64` |
| `Beckhoff.Data.Date`、`DateTime`、`Time` 等 | 加 `Ads` 前缀，如 `AdsDate`、`AdsDateTime`、`AdsTime` |
| `StringAdsIndexAddress` | `AdsStringIndexAddress` |
| `Core.Mapper<T1,T2>` | `Core.OneToManyMapper<T1,T2>` |
| `Core.NetworkAddress` | `Core.SubnetCalculator` |
| `Core.Converter.SelfConverter` | `Converters.UnsafeCast` |
| `Core.Converter` / `Drivers.Converter` 命名空间 | 统一为 `Converters` |
| `Drivers.ErrorCode` | `Converters.ConverterErrorCode` |

**兼容性说明**

- 接口与类保留了带 `[Obsolete]` 的旧名称，旧代码仍可编译，但会产生弃用警告；这些兼容类型将在 3.0 移除。
- **枚举与结构体为硬性变更**：C# 的枚举和结构体无法通过继承提供别名，因此 `DataType`、`Bits8`~`Bits64`、`Beckhoff.Data` 下的日期时间类型必须手动改名字。
  注意 `Bits*` 会作为泛型类型参数使用（如 `driver.Read<Bits8>("D100")`），驱动内部按 `typeof(T)` 匹配，因此**不能**用子类做兼容——那会变成运行时异常而不是编译错误。

## 说明

- 如果你发布的是 Windows x86 / x64 程序，当前包可直接引用。
- ADS 4.4.71 只提供 .NET Framework 资产；现代 .NET Windows 项目还原时可能出现 `NU1701` 兼容性提示。
- 汇川驱动依赖原生库，NuGet 包中已按运行时打包对应 `native` 资产，详见下一节。
- 需要发布时，请使用仓库的 GitHub Actions workflow。

## 汇川原生库的部署方式

包内的 native 资产位于 `runtimes/win-x86/native` 与 `runtimes/win-x64/native`。为了让各种项目类型都能找到它们，包内附带 `build/PlcGateway.props` 与 `build/PlcGateway.targets`，编译期按 `Platform` 决定位数：

| 项目类型 | 编译产物 | 运行时如何找到 DLL |
| --- | --- | --- |
| .NET（Core / 5+），任意平台 | `runtimes/<rid>/native` 由 `deps.json` 解析 | 宿主按进程位数自动解析 |
| .NET Framework，`Platform = x86` | 只有 32 位 DLL，直接放在应用目录 | 常规加载路径 |
| .NET Framework，`Platform = x64` | 只有 64 位 DLL，直接放在应用目录 | 常规加载路径 |
| .NET Framework，`Platform = AnyCPU` | 两种位数分别放进 `runtimes/<rid>/native` | 库内 `NativeLibraryResolver` 按 `IntPtr.Size` 选择 |

### Platform 是位数的唯一权威

`Platform=x86` 一定生成 32 位程序，`Platform=x64` 一定生成 64 位程序，包会据此选择对应位数的 native 库：

- 不要在项目里硬编码 `<PlatformTarget>x86</PlatformTarget>` / `<PlatformTarget>x64</PlatformTarget>` 来"帮忙"，位数交给 `Platform` 决定即可。
- 如果硬编码的 `PlatformTarget` 与 `Platform` 冲突（例如 `-p:Platform=x86` 但项目写着 `PlatformTarget=x64`），包会在构建时直接报 `PLCGW0001` 错误，而不是静默产出位数不符的程序 —— 后者在 .NET Framework 上会导致加载到错误位数的 DLL。
- `Platform=AnyCPU` 时，若项目显式指定了 `PlatformTarget`，会尊重该设置；否则按 AnyCPU 处理，两种位数的 DLL 都会就位。
- 32 位进程只会加载 `win-x86`，64 位进程只会加载 `win-x64`，不会出现位数混用。

### 其他

- 若手工部署（例如拷贝到无 NuGet 还原的目录），保持 `runtimes/<rid>/native` 的相对结构即可；库也会在应用目录直接查找 `EipTagSimple.dll`。
- 找不到原生库时，`Connect()` 会抛出 `DllNotFoundException`，并在消息中带上当前进程位数与期望路径，便于定位。



## 主页

<https://github.com/FlyingEyeOrg/PlcGateway/>
