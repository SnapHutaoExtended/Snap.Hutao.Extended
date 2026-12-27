# 胡桃延续版 · Snap Hutao Extended

<img src="src/Snap.Hutao.Extended/Snap.Hutao.Extended/Assets/InAppLogo.png" alt="胡桃延续版" width="120" />

**胡桃非官方延续版**（Snap Hutao Unofficial Extended，简称 HutaoUE）是由 [SnapHutaoExtended](https://github.com/SnapHutaoExtended) 独立维护的 Windows x64 胡桃工具箱，基于 [Snap Hutao Remastered](https://github.com/SnapHutaoRemasteringProject/Snap.Hutao.Remastered) 和 [Snap Hutao](https://github.com/DGP-Studio/Snap.Hutao)。保留原项目的 MIT 许可、贡献者署名及胡桃主题。

[下载安装器](https://docs.hutao.dakang233.com/download) · [GitHub 备用下载](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Static/releases/latest) · [使用文档](https://docs.hutao.dakang233.com/) · [云服务](https://hutao.dakang233.com/) · [问题反馈](https://docs.hutao.dakang233.com/statements/bug-report.html)

## 安装和更新

1. 启动 `Snap.Hutao.Extended.Deployment`。发布者为 `SnapHutaoExtended`，签名链依次经过 Dakang233 Code Signing Issuing CA 01 和 Dakang233 Root CA。
2. 仅在信任该私有 CA 时确认。安装器会把根证书和中间证书安装到本机证书存储，信任对整台电脑生效。可对照[安装说明](https://docs.hutao.dakang233.com/zh/quick-start)核验根证书 SHA-256。
3. 在设置中检查更新，或重新运行安装器。此发行版有独立的 [App Installer 清单](https://static-hutao.dakang233.com/_assets/Snap.Hutao.Extended.appinstaller)、`snap-hutao-extended.exe` 别名和 `snap-hutao-extended://` 协议。卸载时请在 Windows 的已安装应用中选中「胡桃延续版」或「Snap Hutao Extended」。

## 开发资源

Debug 版可以从可信局域网读取预先校验的安装包、元数据、首启 ZIP 和图片。按[安装器仓库的镜像说明](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Deployment/blob/main/deploy/cdn/README.md)启动服务，再运行客户端。Release 构建不包含此功能，继续使用公网 R2 与 GitHub。

## 数据库与卸载

从 2.1.7.0 起，首次启动在打开用户数据库之前识别原版、Remastered、Snap.Furina 和 Extended 的已知目录。只找到一个库时会备份后直接接管。多个库按来源、大小、修改时间和完整路径列出，由用户选择，取消会退出。设置中选择包含 `Userdata.db` 的文件夹即可在重启时切换，当前库会保留。

新库默认放在 `文档\Hutao`。已有持久库继续使用原路径。应用包内的库先在 `文档\Hutao\Snap.Hutao.Extended.Backups` 保存原始数据库和日志，再完整转存到持久目录。目标已存在时使用 `Snap.Hutao.Extended.Libraries` 下的独立目录。文件位置记录保存在 `Snap.Hutao.Extended.active`。卸载应用后，文档目录、已有的外部数据目录和备份仍然保留。

接管前请完全退出旧程序。兼容的数据库直接打开。旧结构先在副本上检查和升级，再用事务升级持久库。失败时停止启动，避免创建空库。账号、便笺、祈愿与设置随库保留，登录是否需要重新验证由对应服务决定。备份包含个人数据，请勿公开上传。2.1.6.0 及更早版本的筛选式导入曾排除账号，已有此类副本时应选择仍含完整记录的原库。不同库不会自动合并。

多个库中会标注“上次使用”。如果上次选择的外接磁盘离线，请重新连接后启动。只剩数据库日志或旧备份时，先保留原件并检查原库的位置。升级时会在同一事务内将已停用的背包表和部分旧字段存入以 `__Extended_` 开头的历史表，供日后查阅。备份和历史库都可能包含个人资料，请勿公开上传。

若曾使用 2.1.6.0 或更早版本的导入功能，副本可能缺少账号。请选择原库并分别保管有新增记录的副本。不同数据库不会自动合并。

## 开发

在装有 .NET 11 SDK 和 Windows SDK 的 Windows 上运行 `dotnet tool restore` 和 `dotnet cake --publishAot=false`。主解决方案为 [Snap.Hutao.Extended.slnx](src/Snap.Hutao.Extended/Snap.Hutao.Extended.slnx)，客户端和数据库工程使用同仓的 [源生成器](src/Snap.Hutao.Extended.SourceGeneration)。项目和托管命名空间统一使用 Snap.Hutao.Extended 前缀。旧数据库标识、原生 DLL 名称、插件 WinRT 契约和服务名称保持兼容。图标从本地无字版原画生成，安装 Pillow 后运行 `python scripts/Export-ExtendedIcons.py`，可使用 `--font` 指定字体。发布前使用 [Test-PackageRuntime.ps1](scripts/Test-PackageRuntime.ps1) 校验资源和运行时。

```powershell
dotnet test src/Snap.Hutao.Extended/Snap.Hutao.Extended.Test -c Release
dotnet run --project src/Snap.Hutao.Extended/Snap.Hutao.Extended.Database.Schema -c Release -p:SkipDatabaseGeneration=true -- . --verify
```

[安装器与部署](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Deployment) · [云服务端](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Server) · [公共 API](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.API) · [文档源码](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs)

## ⚙️ 使用的技术栈 / Tech Stack

- [CommunityToolkit/dotnet](https://github.com/CommunityToolkit/dotnet)
- [CommunityToolkit/Labs-Windows](https://github.com/CommunityToolkit/Labs-Windows)
- [CommunityToolkit/Windows](https://github.com/CommunityToolkit/Windows)
- [dotnet/efcore](https://github.com/dotnet/efcore)
- [dotnet/runtime](https://github.com/dotnet/runtime)
- [ghost1372/DevWinUI](https://github.com/ghost1372/DevWinUI)
- [microsoft/vs-validation](https://github.com/microsoft/vs-validation)
- [microsoft/WindowsAppSDK](https://github.com/microsoft/WindowsAppSDK)
- [microsoft/microsoft-ui-xaml](https://github.com/microsoft/microsoft-ui-xaml)
- [quartznet/quartznet](https://github.com/quartznet/quartznet)

---

## 🙏 特别感谢 / Special Thanks

- [HolographicHat](https://github.com/HolographicHat)
- [UIGF organization](https://uigf.org)

**特定的原神项目 / Specific Genshin-related Projects**
- [Scighost/Starward](https://github.com/Scighost/Starward)
