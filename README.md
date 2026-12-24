# Flying Whale — Deek · 大肥鱼

[English](#english) | [中文](#中文) | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659) | [MIT](LICENSE)

## English

**[Workshop source 1.0.5](https://github.com/ZL-seapower/SeaPower-FlyingWhale/tree/97c7c8672f7755b63a27a1469580fe93b9ddf198)** · **1.0.6 on this branch**

**Flying Whale Beam 1.0.6** is the C# plugin for [Deek](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659), a flying blue whale in *Sea Power*. The mod adds two aircraft under **Ocean** in the mission editor. Pick **Deek** for the full-size whale or **Carrier Blue Whale** for the smaller carrier variant.

The plugin draws the laser beam, handles missile interception and changes the effects shown when a whale is shot down. Start at [BeamAC.cs](BeamAC.cs) for the plugin entry point and [BeamPatch.cs](BeamPatch.cs) for patch registration. The [project file](FlyingWhale.BeamAC.csproj) lists all ten source files in build order.

### Changes in 1.0.6

- Wait for [Keel’s startup sequence](https://github.com/SEARATS/sp-rats-keel/blob/v0.9.1/src/SeaPowerKeel/Keel.cs) to finish before installing the targeting patches. EnhancedDecoyMod can now register its own targeting logic first.
- Recognize the airborne missile check already handled by Optimal Target Distance 1.2.4. Preserve that mod’s instructions and the whale laser’s manual targeting rules.
- Look up the particle renderer directly and use the material setter with its correct signature. Laser strength, the default multiplier and weapon data are unchanged.

### Requirements

- [Sea Power](https://store.steampowered.com/app/1286220/) with BepInEx and Harmony. This release targets game version `0.9.3-261116`.
- The full Workshop mod and an Anchor Chain compatible loader. [Keel](https://github.com/SEARATS/sp-rats-keel) supports Anchor Chain plugins. Follow the [loader installation guide](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/install.md).

### Installation and settings

1. Subscribe to [Deek](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659), enable the mod and loader, then restart the game. Look for `Flying Whale Beam AC loaded` in the log and check the version shown there.
2. To try a local build, make a separate copy of the full mod under `Sea Power_Data/StreamingAssets/flying_whale/`. Put the rebuilt DLL next to `_info.ini`, keep your preferred configuration and enable only one copy.
3. Edit [FlyingWhale.BeamAC.ini](FlyingWhale.BeamAC.ini) beside the DLL and fully restart the game to apply changes.

```ini
[MissileDefense]
NativeHitRateMultiplier=8
```

The multiplier scales the game’s expected hit count for the whale laser against missiles. A value of `1` keeps the native rate. The default is `8` and the valid range is `1–32`. The final probability of interception still depends on the game simulation.

### Building

Use the .NET SDK on Windows (tested with **9.0.318**). Download `dev.zip` from [Anchor Chain V1.3.2](https://github.com/SeaPower-Modders/AnchorChain/releases/tag/V1.3.2) and extract it into a separate folder. The build only needs `AnchorChain.dll` from that archive. There is no need to install the old loader.

The project defaults to the standard Steam library and Workshop folder `1286220/3380210757`. To reproduce this release, point `AnchorChainDir` to the extracted 1.3.2 reference. Set both paths in an untracked `Directory.Build.props` at the repository root, or use environment variables or MSBuild properties of the same names.

```xml
<Project>
  <PropertyGroup>
    <SeaPowerDir>D:\SteamLibrary\steamapps\common\Sea Power</SeaPowerDir>
    <AnchorChainDir>C:\BuildRefs\AnchorChain-1.3.2</AnchorChainDir>
  </PropertyGroup>
</Project>
```

```powershell
dotnet build FlyingWhale.BeamAC.csproj -c Release
```

The DLL and configuration appear in `bin/Release/netstandard2.1/`. Use SDK 9.0.318, AnchorChain 1.3.2.0, BepInEx 5.4.23.2 and HarmonyX 2.9.0.0 for the recorded binary.

### Verification

Run [verify.ps1](verify.ps1) from the repository root in PowerShell 7.2 or later. The default check requires a byte-for-byte match. To check a second copy of 1.0.6, add `-WorkshopDll` and its path. For version 1.0.5, use the source and verification script linked above.

```powershell
./verify.ps1
```

The script checks the original SHA-256 below, then compares the two files without modifying them. The local rebuild matched every byte outside the compiler-generated COFF timestamp and module version ID (MVID). This check covers the plugin binary only.

### License

The plugin source, build files, configuration and documentation in this repository are available under the [MIT License](LICENSE). Retain the copyright and permission notices with copies or substantial portions. Game files, Workshop art and audio, and third-party libraries are outside the scope of this license.

## 中文

**[工坊版 1.0.5 对应源码](https://github.com/ZL-seapower/SeaPower-FlyingWhale/tree/97c7c8672f7755b63a27a1469580fe93b9ddf198)** · **当前分支为 1.0.6**

**飞鲸激光插件 1.0.6** 是《海权》工坊模组[大肥鱼（Deek）](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659)的 C# 插件。在任务编辑器添加飞机时，将国家筛选为**鲲溟（Ocean）**，即可找到**大肥鱼**和体型更小的**小肥鱼舰载型**。

插件负责鲸焰激光炮的光束显示、导弹拦截和鲸鱼被击毁时的特效。[BeamAC.cs](BeamAC.cs) 是插件入口，[BeamPatch.cs](BeamPatch.cs) 负责注册补丁。[工程文件](FlyingWhale.BeamAC.csproj)按编译顺序列出了全部 10 个源文件。

### 1.0.6 更新

- 等待 [Keel 完成启动](https://github.com/SEARATS/sp-rats-keel/blob/v0.9.1/src/SeaPowerKeel/Keel.cs)后再安装目标选择补丁，避免 EnhancedDecoyMod 因发现冲突而回滚。
- 识别 Optimal Target Distance 1.2.4 已处理的空中导弹判定，保留对方的逻辑和鲸焰激光炮的手动反导能力。
- 直接查找粒子渲染器，按正确参数设置材质。保留原有激光强度、默认倍率和武器数据。

### 依赖

- [《海权》游戏本体](https://store.steampowered.com/app/1286220/)、BepInEx 和 Harmony。本版针对游戏版本 `0.9.3-261116` 构建。
- 完整的工坊模组和兼容 Anchor Chain 的加载器。[Keel](https://github.com/SEARATS/sp-rats-keel) 支持加载 Anchor Chain 插件，首次使用请参阅[安装指南](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/install.md)。

### 安装与设置

1. 订阅[大肥鱼](https://steamcommunity.com/sharedfiles/filedetails/?id=3806240659)，启用模组和加载器，完全退出后重启游戏。在日志里搜索 `Flying Whale Beam AC loaded`，即可核对实际加载的版本。
2. 测试本地编译版时，将完整模组另存到 `Sea Power_Data/StreamingAssets/flying_whale/`。把新 DLL 放在与 `_info.ini` 相同的目录，保留自己的配置。订阅版与本地版只启用一份。
3. 修改 DLL 旁的 [FlyingWhale.BeamAC.ini](FlyingWhale.BeamAC.ini) 后，完全退出并重启游戏。

```ini
[MissileDefense]
NativeHitRateMultiplier=8
```

倍率作用于鲸焰激光炮拦截导弹时的预期命中次数。设为 `1` 使用原生效率，默认值为 `8`，允许范围为 `1–32`。最终拦截概率仍由游戏计算。

### 构建

使用 Windows 和 .NET SDK，本次验证版本为 **9.0.318**。从 [Anchor Chain V1.3.2](https://github.com/SeaPower-Modders/AnchorChain/releases/tag/V1.3.2) 下载 `dev.zip`，解压到独立目录。编译只需引用其中的 `AnchorChain.dll`，无需安装旧版加载器。

工程默认查找标准 Steam 库和工坊目录 `1286220/3380210757`。复现本版时，请将 `AnchorChainDir` 指向刚解压的 1.3.2 引用目录。在仓库根目录创建已被 Git 忽略的 `Directory.Build.props`，按实际情况修改下面的路径。也可使用同名环境变量或 MSBuild 参数。

```xml
<Project>
  <PropertyGroup>
    <SeaPowerDir>D:\SteamLibrary\steamapps\common\Sea Power</SeaPowerDir>
    <AnchorChainDir>C:\BuildRefs\AnchorChain-1.3.2</AnchorChainDir>
  </PropertyGroup>
</Project>
```

```powershell
dotnet build FlyingWhale.BeamAC.csproj -c Release
```

DLL 和配置文件输出到 `bin/Release/netstandard2.1/`。复现下方校验值时请使用 SDK 9.0.318、AnchorChain 1.3.2.0、BepInEx 5.4.23.2 和 HarmonyX 2.9.0.0。

### 核验

在仓库根目录用 PowerShell 7.2 或更高版本运行[核验脚本](verify.ps1)。脚本要求重编译的 DLL 与记录的 1.0.6 完全一致。若要同时比对另一份 1.0.6，请追加 `-WorkshopDll` 及其路径。核验 1.0.5 时请使用上方旧版链接中的源码和脚本。

```powershell
./verify.ps1
```

已在 Keel 0.9.1 的独立游戏任务中检查光束显示、导弹拦截和触发坠机流程后的粒子效果。这些测试用于确认功能，不代表统计拦截率。

### 许可

本仓库内的插件源码、构建文件、配置和文档采用 [MIT 许可](LICENSE)。复制或分发全部或实质部分时，请保留版权和许可声明。游戏文件、工坊美术与音频资源、第三方依赖不在本许可范围内。

---

**Release SHA-256 · 1.0.6 构建校验值**

`FlyingWhale.BeamAC.dll` · 1.0.6 · 145,408 bytes

```text
32226ba2e6d94f52fcb2603f835447af48d4bfda01a20424d728e4575b3e61bd
```



