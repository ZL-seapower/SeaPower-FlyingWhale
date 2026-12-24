# Flying Whale — Deek · 大肥鱼

[English](#english) | [中文](#中文) | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659) | [MIT](LICENSE)

## English

**Flying Whale Beam 1.0.5** is the C# plugin for [Deek](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659), a flying blue whale in *Sea Power*. The mod adds two aircraft under **Ocean** in the mission editor. Pick **Deek** for the full-size whale or **Carrier Blue Whale** for the smaller carrier variant.

The plugin draws the laser beam, handles missile interception and changes the effects shown when a whale is shot down. Start at [BeamAC.cs](BeamAC.cs) for the plugin entry point and [BeamPatch.cs](BeamPatch.cs) for patch registration. The [project file](FlyingWhale.BeamAC.csproj) lists all ten source files in build order.

### Requirements

- [Sea Power](https://store.steampowered.com/app/1286220/) with BepInEx and Harmony. This release targets game version `0.9.2`.
- The full Workshop mod and an Anchor Chain compatible loader. [Keel](https://github.com/SEARATS/sp-rats-keel) supports Anchor Chain plugins. Follow the [loader installation guide](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/install.md).

### Installation and settings

1. Subscribe to [Deek](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659), enable the mod and loader, then restart the game. Look for `Flying Whale Beam AC loaded (v1.0.5` in the log.
2. To try a local build, make a separate copy of the full mod under `Sea Power_Data/StreamingAssets/flying_whale/`. Put the rebuilt DLL next to `_info.ini`, keep your preferred configuration and enable only one copy.
3. Edit [FlyingWhale.BeamAC.ini](FlyingWhale.BeamAC.ini) beside the DLL and fully restart the game to apply changes.

```ini
[MissileDefense]
NativeHitRateMultiplier=8
```

The multiplier scales the game’s expected hit count for the whale laser against missiles. A value of `1` keeps the native rate. The default is `8` and the valid range is `1–32`. The final probability of interception still depends on the game simulation.

### Building

Use the .NET SDK on Windows (tested with **9.0.318**). Download `dev.zip` from [Anchor Chain V1.2.0](https://github.com/SeaPower-Modders/AnchorChain/releases/tag/V1.2.0) and extract it into a separate folder. The build only needs `AnchorChain.dll` from that archive. There is no need to install the old loader.

The project defaults to the standard Steam library and Workshop folder `1286220/3380210757`. To reproduce this release, point `AnchorChainDir` to the extracted 1.2.0 reference. Set both paths in an untracked `Directory.Build.props` at the repository root, or use environment variables or MSBuild properties of the same names.

```xml
<Project>
  <PropertyGroup>
    <SeaPowerDir>D:\SteamLibrary\steamapps\common\Sea Power</SeaPowerDir>
    <AnchorChainDir>C:\BuildRefs\AnchorChain-1.2.0</AnchorChainDir>
  </PropertyGroup>
</Project>
```

```powershell
dotnet build FlyingWhale.BeamAC.csproj -c Release
```

The DLL and configuration appear in `bin/Release/netstandard2.1/`. Three CS0162 warnings in [CrashSkip.cs](CrashSkip.cs) come from experimental effects disabled at compile time in the published build.

### Verification

Run [verify.ps1](verify.ps1) in PowerShell 7.2 or later from the repository root. Adjust the Workshop path to your library.

```powershell
./verify.ps1 -WorkshopDll 'D:\SteamLibrary\steamapps\workshop\content\1286220\3806240659\FlyingWhale.BeamAC.dll'
```

The script checks the original SHA-256 below, then compares the two files without modifying them. The local rebuild matched every byte outside the compiler-generated COFF timestamp and module version ID (MVID). This check covers the plugin binary only.

### License

The plugin source, build files, configuration and documentation in this repository are available under the [MIT License](LICENSE). Retain the copyright and permission notices with copies or substantial portions. Game files, Workshop art and audio, and third-party libraries are outside the scope of this license.

## 中文

**飞鲸激光插件 1.0.5** 是《海权》工坊模组[大肥鱼（Deek）](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659)的 C# 插件。在任务编辑器添加飞机时，将国家筛选为**鲲溟（Ocean）**，即可找到**大肥鱼**和体型更小的**小肥鱼舰载型**。

插件负责鲸焰激光炮的光束显示、导弹拦截和鲸鱼被击毁时的特效。[BeamAC.cs](BeamAC.cs) 是插件入口，[BeamPatch.cs](BeamPatch.cs) 负责注册补丁。[工程文件](FlyingWhale.BeamAC.csproj)按编译顺序列出了全部 10 个源文件。

### 依赖

- [《海权》游戏本体](https://store.steampowered.com/app/1286220/)、BepInEx 和 Harmony。本版针对游戏版本 `0.9.2` 构建。
- 完整的工坊模组和兼容 Anchor Chain 的加载器。[Keel](https://github.com/SEARATS/sp-rats-keel) 支持加载 Anchor Chain 插件，首次使用请参阅[安装指南](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/install.md)。

### 安装与设置

1. 订阅[大肥鱼](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659)，启用模组和加载器，完全退出后重启游戏。在日志里搜索 `Flying Whale Beam AC loaded (v1.0.5` 可确认插件入口已执行。
2. 测试本地编译版时，将完整模组另存到 `Sea Power_Data/StreamingAssets/flying_whale/`。把新 DLL 放在与 `_info.ini` 相同的目录，保留自己的配置。订阅版与本地版只启用一份。
3. 修改 DLL 旁的 [FlyingWhale.BeamAC.ini](FlyingWhale.BeamAC.ini) 后，完全退出并重启游戏。

```ini
[MissileDefense]
NativeHitRateMultiplier=8
```

倍率作用于鲸焰激光炮拦截导弹时的预期命中次数。设为 `1` 使用原生效率，默认值为 `8`，允许范围为 `1–32`。最终拦截概率仍由游戏计算。

### 构建

使用 Windows 和 .NET SDK，本次验证版本为 **9.0.318**。从 [Anchor Chain V1.2.0](https://github.com/SeaPower-Modders/AnchorChain/releases/tag/V1.2.0) 下载 `dev.zip`，解压到独立目录。编译只需引用其中的 `AnchorChain.dll`，无需安装旧版加载器。

工程默认查找标准 Steam 库和工坊目录 `1286220/3380210757`。复现本版时，请将 `AnchorChainDir` 指向刚解压的 1.2.0 引用目录。在仓库根目录创建已被 Git 忽略的 `Directory.Build.props`，按实际情况修改下面的路径。也可使用同名环境变量或 MSBuild 参数。

```xml
<Project>
  <PropertyGroup>
    <SeaPowerDir>D:\SteamLibrary\steamapps\common\Sea Power</SeaPowerDir>
    <AnchorChainDir>C:\BuildRefs\AnchorChain-1.2.0</AnchorChainDir>
  </PropertyGroup>
</Project>
```

```powershell
dotnet build FlyingWhale.BeamAC.csproj -c Release
```

DLL 和配置文件输出到 `bin/Release/netstandard2.1/`。[CrashSkip.cs](CrashSkip.cs) 中有 3 处 CS0162 警告，来自工坊版在编译时关闭的实验性特效分支。

### 核验

在仓库根目录使用 PowerShell 7.2 或更高版本运行[核验脚本](verify.ps1)，按实际情况修改工坊订阅路径。

```powershell
./verify.ps1 -WorkshopDll 'D:\SteamLibrary\steamapps\workshop\content\1286220\3806240659\FlyingWhale.BeamAC.dll'
```

脚本先检查下方工坊原件的 SHA-256，再只读比较两份文件。本地重编译结果除编译器生成的 COFF 时间戳和模块标识符（MVID）外，其他字节均与原件一致。这项核验只覆盖插件 DLL。

### 许可

本仓库内的插件源码、构建文件、配置和文档采用 [MIT 许可](LICENSE)。复制或分发全部或实质部分时，请保留版权和许可声明。游戏文件、工坊美术与音频资源、第三方依赖不在本许可范围内。

---

**Workshop SHA-256 · 工坊原件校验值**

`FlyingWhale.BeamAC.dll` · 1.0.5 · 143,360 bytes

```text
9c040b46d0cb79d52b38f6cf532f02ef6ff4c27490ae3bb733d084bff45cdef3
```
