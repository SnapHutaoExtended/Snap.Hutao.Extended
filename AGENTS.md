# Snap.Hutao.Extended 开发约定

通用的任务分派、文件写入边界、接口联动和交接要求见[工程手册](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs/blob/main/docs/zh/development/engineering/index.md)及[开发与 Agent 协作规范](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs/blob/main/docs/zh/development/engineering/collaboration.md)。在多仓工作区可直接读取同级 Docs 仓库中的 `docs/zh/development/engineering/`。本仓库工作见[客户端与插件维护](https://github.com/SnapHutaoExtended/Snap.Hutao.Extended.Docs/blob/main/docs/zh/development/engineering/client.md)。

- 从 `src/Snap.Hutao.Extended/Snap.Hutao.Extended.slnx` 和插件 SDK 对应解决方案进入。复用已有 WinUI/WinRT、MVVM、依赖注入、资源与测试设施，遵循仓库格式和版权。
- 改动数据库时用隔离副本验证。发现已有用户库先备份和验证，可直接读时原地接管，包私有目录按持久化流程处理。保留源数据、账号记录和回滚依据。
- 普通游戏注入默认关闭，仅在用户开启本地开关后由服务器实时授权、下载并校验租约与 Authenticode 签名；离线、未登录或服务器拒绝时降级普通启动。保持独立的 Embedded Yae 用户流程，注入缓存只清理专用目录。修复游戏、账号或采集功能时以隔离配置和授权范围为界。
- 更新、元数据、安装包和版本字段由跨仓任务负责人协调。涉及首启、包依赖或 UI 的交付在 Windows Sandbox 检查实际入口。
