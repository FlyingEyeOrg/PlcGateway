# PlcGateway 使用说明

`PlcGateway` 当前主要提供两个驱动：

- `PlcGateway.Drivers.Inovance`
- `PlcGateway.Drivers.Beckhoff`

本目录下的说明更偏向包使用与发布，适合在 NuGet 包页和仓库中快速了解当前能力。

## 支持的驱动

### 汇川驱动

命名空间：`PlcGateway.Drivers.Inovance`

特点：

- 支持索引地址与字符串地址
- 支持基础类型读写
- 使用原生库封装 EIP 通信
- 提供 `InovanceEipDriver`（原生 `Ext` 接口，1994 字节上限）与 `InovanceEipExtendedDriver`（原生 `Ext2`/`Ext3` 接口，无字节数上限）两个实现

### 倍福驱动

命名空间：`PlcGateway.Drivers.Beckhoff`

特点：

- 支持 ADS 索引地址与符号地址
- 支持基础类型和倍福专用日期时间类型（`AdsDate`、`AdsDateTime`、`AdsTime` 等）
- 基于 `Beckhoff.TwinCAT.Ads 4.4.71`，同时支持 TwinCAT 2 与 TwinCAT 3
- 适合 Win32 / Win64 环境下的 ADS 通信

## 安装

```bash
dotnet add package PlcGateway
```

## 示例

### 倍福索引驱动

```csharp
using PlcGateway.Drivers.Beckhoff;

using var driver = new BeckhoffAdsIndexDriver("192.168.250.111.1.1", 851);

driver.Connect();

var value = driver.Read<int>("[0x4020,0]");
driver.Write("[0x4020,0]", 123);

driver.Disconnect();
```

### 倍福符号驱动

```csharp
using PlcGateway.Drivers.Beckhoff;

using var driver = new BeckhoffAdsSymbolDriver("192.168.250.111.1.1", 851);

driver.Connect();

var value = driver.Read<string>("MAIN.MyString");
driver.Write("MAIN.MyString", "hello");

driver.Disconnect();
```

### TwinCAT 版本与连接参数

- TwinCAT 2 常用 PLC Runtime 端口：`801`、`811`、`821`、`831`。
- TwinCAT 3 常用 PLC Runtime 端口：`851`、`852`、`853`、`854`。
- 构造函数接收的是 AMS Net ID，不是单纯的设备 IP 地址。
- Windows 设备必须安装并运行 TwinCAT ADS Router，并在通信双方配置正确的 AMS Route。
- ADS 4.4.71 只提供 .NET Framework 资产；在现代 .NET Windows 项目中可能看到 `NU1701`，本驱动不支持 Linux 或 macOS。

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

### 统一的驱动接口

两个驱动的公开类型都实现 `PlcGateway.Abstractions.IPlcDriver`，可以统一持有：

```csharp
using PlcGateway.Abstractions;
using PlcGateway.Drivers.Inovance;

IPlcDriver driver = new InovanceEipDriver(
	IPAddress.Parse("192.168.0.1"),
	IPAddress.Parse("192.168.0.10"));
```

## 版本变更

2.0 统一了命名规范（`IPlcDriver`、`InovanceEipDriver`、`PlcDataType`、`Bits8`~`Bits64`、`AdsDate` 等），并把转换器相关类型统一到 `PlcGateway.Converters` 命名空间。

接口与类保留带 `[Obsolete]` 的旧名称以便平滑升级，将在 3.0 移除；枚举与结构体因 C# 语言限制无法提供别名，属硬性变更。完整的对照表见仓库根目录 `readme.md`。

## 发布说明

- 包版本来自 `src/PlcGateway/Directory.Build.props`
- 发布到 NuGet 时，使用仓库中的 GitHub Actions workflow
- 如果是 Windows x86 / x64 运行环境，当前包已按平台准备好输出与 native 资源

### 原生库（汇川 EIP）

包内 native 资产位于 `runtimes/win-x86/native` 与 `runtimes/win-x64/native`，并附带 `build/PlcGateway.props` 与 `build/PlcGateway.targets`：

- .NET（Core / 5+）项目：由 `deps.json` 的 `runtimeTargets` 在运行时按进程位数解析。
- .NET Framework 项目：`Platform` 为 `x86` / `x64` 时，编译期把对应位数的 DLL 直接放到应用目录。
- .NET Framework 的 `AnyCPU`：两种位数分别落到 `runtimes/<rid>/native`，运行时由库内的 `NativeLibraryResolver` 按 `IntPtr.Size` 选择。

`Platform` 是位数的唯一权威：`x86` 一定产出 32 位程序，`x64` 一定产出 64 位程序。项目里硬编码的 `PlatformTarget` 若与 `Platform` 冲突，构建会报 `PLCGW0001`，避免静默生成位数不符的程序。找不到原生库时，`Connect()` 抛出的 `DllNotFoundException` 会带上当前进程位数与期望路径。


