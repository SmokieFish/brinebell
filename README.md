# 潮铃农场 · Brinebell

**把一段自由对话变成一份能跨天完成的委托**　·　Unity 6　·　C#　·　Ollama　·　Chat Completions

收完麦子，面包师麦冬请你把一份收成交给邻居。你可以先去种地、关掉游戏，第二天再交货。两晚后回到麦冬身边，她还记得欠你一份回礼。

我用 Codex 辅助开发了这个单岛农场原型，重点处理语言模型和游戏规则怎样配合。**模型可以提出任务，玩家确认后才接单。物品扣除、收件人、交货日与回礼由游戏代码核对。** 即使推理服务中断，已经接下的委托仍能继续。

[玩法与设置](GUIDE.md) · [任务和记忆逻辑](Assets/Scripts/Island.cs) · [模型接入](Assets/Scripts/Mind.cs) · [自动检查](Assets/Editor/IslandChecks.cs)

![潮铃农场的日间岛屿，农田、面包坊、集市与灯塔](docs/screenshots/island.png)

## 一次委托，四个状态

| 对话中确认委托 | 在手账里查进度 |
| --- | --- |
| ![对话面板列出物品、数量和收件人](docs/screenshots/request.png) | ![手账显示三个居民的关系和任务进度](docs/screenshots/journal.png) |

| 阶段 | 玩家看到什么 | 游戏检查什么 |
| --- | --- | --- |
| 提议 | 麦冬提出需要的农产品，卡片显示数量和收件人 | 好感至少为 8，当前没有另一份委托，当天还没领过回礼 |
| 接单 | 玩家确认，任务进入手账 | 保存委托人、收件人、物品和数量。重新谈话不会覆盖已接任务 |
| 交付 | 找到收件人，交出指定数量的收成 | 检查库存和交付对象，结算货款，写入第几天可以回访 |
| 回访 | 两天后回到原委托人身边领取回礼 | 到期才能领取，完成后清除任务。次日才允许接下一单 |

**现场演示建议**　先用离线模式收割左上角的金麦，送给麦冬，再问“这炉海盐面包还缺什么？我能帮忙吗？”按卡片要求完成交付。交货当天就回去一次，随后过两晚再去，比较两次结果。打开手账可以直接寻人。

## 我解决的三个工程问题

### 1. 模型回复和游戏状态谁说了算？

[Mind.cs](Assets/Scripts/Mind.cs) 负责组装角色信息、见闻和当前任务，解析台词、行动意图、好感变化与委托提案。[Island.cs](Assets/Scripts/Island.cs) 依据当时的世界状态处理提案。玩家在面板确认后，游戏才推进任务。对话文本本身不能直接扣除作物或发放奖励。

### 2. 请求慢了，玩家还能继续吗？

[Tide.cs](Assets/Scripts/Tide.cs) 管理交互、等待与取消。玩家可以取消请求，也能只为当前这一轮切换到离线回答。三种对话模式共用游戏状态。

| 模式 | 连接方式 | 适合验证 |
| --- | --- | --- |
| 离线 | 无网络请求 | 种植、交易、关系、委托、回礼和灯会 |
| 本机模型 | Ollama `/api/chat`，默认 `qwen3.5:4b` | 自由对话、基于目击事件的反应 |
| 兼容 API | Chat Completions，远程地址要求 HTTPS | 接口适配、配置切换、等待和取消 |

### 3. 每位居民分别知道什么？

三位居民分别保存近期四轮原话、最近十条见闻、最近一次模型摘要，以及玩家明确告诉自己的名字和爱好。测试中把偏好只告诉一名居民，随后检查其他居民的上下文，确认信息未被共享。读档后，再向听过自我介绍的居民询问玩家姓名。

## 从源码运行

1. 用 Unity Hub 打开仓库根目录，建议版本为 **6000.0.85f2**。打开 [Assets/Harbor.unity](Assets/Harbor.unity)，点击 Play。
2. 点齿轮或按 **M** 选离线模式。点击田地收割、播种和浇水，按 **J** 打开手账，按 **F5** 在地图上保存。
3. 如需本地生成式对话，先启动 Ollama 并执行 `ollama pull qwen3.5:4b`，再到设置中测试连接。仅在需要时配置远程服务。
4. Unity 菜单 **Brinebell → Run checks** 运行规则、协议、存档与模拟输入检查。**Brinebell → Build Windows** 会先运行检查，再生成 `Build/Brinebell.exe`。

## 从哪里读代码

| 想验证的行为 | 入口 |
| --- | --- |
| 先交货再回访，不能重复收取奖励 | [Island.cs](Assets/Scripts/Island.cs) 中的 `CanOffer`、`Respond`、`Deliver`、`Collect` |
| 未知行动、越界委托、空回复和密钥隔离 | [IslandChecks.cs](Assets/Editor/IslandChecks.cs) |
| 鼠标操作、自动走到交互位置与界面切换 | [PlayChecks.cs](Assets/Editor/PlayChecks.cs) · [Walk.cs](Assets/Scripts/Walk.cs) |
| 地图、人物与对话面板 | [Shore.cs](Assets/Scripts/Shore.cs) · [Village.cs](Assets/Scripts/Village.cs) |
| 像素资源与合成声音 | [资源生成脚本](tools) · [游戏内资源](Assets/Resources) |

**存档与隐私**　编辑器和正式版默认共用本地存档。对话以明文保存，连接密钥只保留在当前进程。使用远程模型时，输入、角色资料和相关记忆可能发送到该服务并产生费用。详细目录和备份方法见[设置与存档说明](GUIDE.md#存档)。

原型只支持三种农产品的备料和转交。离线对话只理解预设话题及部分自我介绍。三件信物集齐后，可以去码头参加潮灯夜。

![收集三件信物后解锁的潮灯夜](docs/screenshots/festival.png)

[相关项目：种田小村的事件记忆](https://github.com/SmokieFish/farm-npc-unity) · [小遥的检索与微调实验](https://github.com/SmokieFish/companion-lab)

