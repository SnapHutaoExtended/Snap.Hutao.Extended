# 客户端元数据打包

这个工具与客户端共享元数据的数据类型和读取器。输入是已审核的公开 [Snap.Metadata](https://github.com/SnapHutaoExtended/Snap.Metadata) 快照。版本号取自该快照对应的游戏数据版本。

在 Windows x64 上使用 .NET 11 SDK。先生成本仓库的托管客户端发布目录。目录内应有 `Snap.Hutao.Extended.dll`、`protobuf-net.Core.dll` 和配套依赖。请使用自己编译或已核验签名的应用目录。

在客户端仓库根目录执行下面的 PowerShell。示例中的 `7.3` 对应本次恢复的快照。

```powershell
$client = (Resolve-Path './published-client').Path
$project = 'tools/Snap.Hutao.Extended.MetadataPublisher/Snap.Hutao.Extended.MetadataPublisher.csproj'
$tool = 'tools/Snap.Hutao.Extended.MetadataPublisher/bin/Release/net11.0-windows10.0.26100.0/Snap.Hutao.Extended.MetadataPublisher.dll'
dotnet build $project -c Release -p:ClientPublish=$client
dotnet $tool $client '../Snap.Metadata/Genshin' './bundles' 7.3
```

- 默认逐语言生成 `GenshinMetadata.<locale>.hutaobin`，再打包合并文件 `GenshinMetadata.hutaobin`。每个语言包会用客户端读取器重新打开并检查各类别条目数。
- 最后一个参数可指定语言，例如 `CHS`。要从输出目录里已有的语言包重建合并文件，可改用 `--combine-existing`。缺失语言包或版本不一致会中止打包。
- 核对输出后发布到 R2 的 `static/metadata/`，保留相同目录中的 `Genshin/`、许可证和 README。每次重新打包需以新文件计算 SHA-256，保留对应快照的提交号。
- 首启默认选择自动模式，优先读取当前语言的二进制包。无法取得有效数据时会尝试 Git。手动选择 Git 的用户仍可以继续使用 GitHub 仓库。
