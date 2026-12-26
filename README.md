# Snap.Hutao.Extended

<img src="src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Assets/InAppLogo.png" alt="Snap.Hutao.Extended" width="120" />

由 [SnapHutaoExtended](https://github.com/SnapHutaoExtended) 独立维护的 Windows x64 胡桃工具箱，基于 [Snap Hutao Remastered](https://github.com/SnapHutaoRemasteringProject/Snap.Hutao.Remastered) 和 [Snap Hutao](https://github.com/DGP-Studio/Snap.Hutao)。保留原项目的 MIT 许可、贡献者署名及胡桃主题。

[下载安装器](https://docs.hutao.dakang233.com/download) · [GitHub 备用下载](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Static/releases/latest) · [使用文档](https://docs.hutao.dakang233.com/) · [云服务](https://hutao.dakang233.com/) · [问题反馈](https://docs.hutao.dakang233.com/statements/bug-report.html)

## 安装和更新

1. 启动 `Snap.Hutao.Extended.Deployment`。发布者为 `SnapHutaoExtended`，签名链依次经过 Dakang233 Code Signing Issuing CA 01 和 Dakang233 Root CA。
2. 仅在信任该私有 CA 时确认。安装器会把根证书和中间证书安装到本机证书存储，信任对整台电脑生效。可对照[安装说明](https://docs.hutao.dakang233.com/zh/quick-start)核验根证书 SHA-256。
3. 在设置中检查更新，或重新运行安装器。此发行版有独立的 [App Installer 清单](https://static-hutao.dakang233.com/_assets/Snap.Hutao.Extended.appinstaller)、`snap-hutao-extended.exe` 别名和 `snap-hutao-extended://` 协议。卸载时请在 Windows 的已安装应用中选中 Snap.Hutao.Extended。

## 旧数据迁移

首次启动的“数据文件夹”页会列出检测到的 Snap.Furina、原版和 Remastered 数据目录。也可以手动选择包含 `Userdata.db` 的目录。保留独立的目标目录，核对来源后再点击“导入旧版数据”。跳过导入即可全新使用。

导入会读取一致的数据库副本并升级结构，保留祈愿、成就等记录。重启时替换目标数据库，已存在的目标库会备份为 `Userdata.before-import-*.db`。请重新登录并配置实时便笺。源文件不会删除，多个存档库也不会自动合并。卸载应用前请另存默认数据目录中需要保留的文件。

## 开发

在装有 .NET 11 SDK 和 Windows SDK 的 Windows 上运行 `dotnet tool restore` 和 `dotnet cake --publishAot=false`。项目保留兼容的源代码命名空间。图标从本地无字版原画生成，安装 Pillow 后运行 `python scripts/Export-ExtendedIcons.py`，可使用 `--font` 指定字体。发布前使用 [Test-PackageRuntime.ps1](scripts/Test-PackageRuntime.ps1) 校验资源和运行时。

```powershell
dotnet test src/Snap.Hutao.Remastered/Snap.Hutao.Remastered.Test -c Release
dotnet run --project src/Snap.Hutao.Remastered/Snap.Hutao.Database.Schema -c Release -p:SkipDatabaseGeneration=true -- . --verify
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
