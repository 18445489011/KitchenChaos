# KitchenChaos 单机关卡版

基于「Kitchen Chaos」厨房协作玩法改写而来的单机关卡版本，使用 **团结引擎（Tuanjie / Unity 2022.3.62t5）** + URP + Input System 开发。

## 环境要求

- 团结引擎 1.8.3（对应 Unity Editor 2022.3.62t5）
- 渲染管线：Universal RP 14.1.0
- 输入系统：Input System 1.14.4-t4

## 目录说明

| 路径 | 说明 |
| --- | --- |
| `Assets/Scenes` | 全部场景：主菜单、加载、主游戏场景、关卡选择 |
| `Assets/Scrips` | 核心玩法脚本：玩家、订单、关卡、声音、UI、菜谱对象等 |
| `Assets/Prefabs` | 预制体 |
| `Assets/Animations` | 动画与 Animator Controller |
| `Assets/MatAndShaders` | 材质与 Shader |
| `Assets/_Assets` | 美术、网格、贴图、音频等原始资源 |
| `_backup_old_scripts` | 早期脚本备份（不参与编译） |
| `ProjectSettings` / `Packages` | 工程与包配置 |

## 打开方式

1. 用团结引擎（或 Unity 2022.3.x）打开仓库根目录；
2. 首次导入会自动生成 `Library/`、工程文件（已被 `.gitignore` 忽略）；
3. 打开 `Assets/Scenes/2-GameSence.unity` 即可进入游戏场景。

## 注意

- `Packages/manifest.json` 中的 `cn.tuanjie.ai.generators` 指向本地路径 `file:../.codely-cli/extensions/TJGenerators/...`，属于作者本机的扩展依赖，克隆到其他机器时该包可能无法解析，改用团结引擎 IDE 自带版本或从 manifest 中移除对应条目即可。
- 仓库仅包含工程源码与资源，不含可执行打包产物。
