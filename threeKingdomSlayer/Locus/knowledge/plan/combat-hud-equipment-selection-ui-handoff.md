---
id: kd_096eb685-c04f-4c75-9960-10dcc5977959
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗常驻 HUD 与波末换装界面：UI 交接

> **当前美术依据与用户决定｜2026-11-28**：专属概念图 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png` 是当前战斗 HUD 的权威布局和 UI 画风参考。此前所有独立 HUD 美术产物（含 G1、六框体、G5 和四家族候选板）均不再采纳，只保留审计。后续按功能模块重新设计；所需底／承托与边框在功能组内共同设计。波末装备／属性信息的运行时规则与内容研究仍归本线，详见 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md`。

> **历史准备记录**：用户草图只作大致位置参考，不是最终尺寸稿。本文 §8.1–§8.8 保留概念图生成前的历史准备；用户最新美术方向以文首和新功能组图交接为准。
>
> **审批与交付边界**：用户要求完善方案和 P0 生成交接，并未批准下一次素材生图、Unity 导入、工程修改或运行游戏。新对话在任何图片 / 视频生成前须展示该次实际使用的完整中英文正向与负面提示词、参考图职责及关键参数，等待用户明确批准；完全一致的已明确批准可复用，实质变化须重新审批。不得自动重试、扩大批次或把生图批准当作部署批准。

> **当前美术交接入口**：本文件保留战斗 HUD／换装行为、奖励语义与工程边界；静态 UI 新资产的范围、弃用 V1 产物决定和功能分批方案，以 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md` 为准。任何旧 Sprite 引用均不构成视觉复用授权。
>
> **历史授权（创建本交接的上一轮，非本轮生成许可）**：当时用户仅要求创建交接文档，任务处于分析与规划阶段；本文不授权直接改脚本、场景、Prefab、资产或运行游戏。当前概念图方案及另行审批边界见顶部与 §8；批准生图不等于批准部署。
>
> **历史事实时点（创建交接时）**：交接创建前 Git HEAD 为 `f6a0b6bf`、工作区干净；`Assets/Scenes/Battle.scene` 为 active、Edit Mode、未 dirty。本次概念方案的最新工作区与编辑器快照见 §8.1；后续须重新核对。对实际来源与历史设计若有冲突，以用户最新口径及现行代码 / 实例为准。

## 1. 任务与交付边界

目标是让玩家在战斗和波末选择中，看得清自己当前有什么、哪些可以使用、从奖励中将获得 / 替换什么，同时使画面符合项目的新三国战场美术方向。具体形式须讨论，**本交接不是已批准的最终布局 / 美术稿**。

包含：

1. **战斗常驻 HUD**：生命、经验与待选奖励、大招、防御、影之武装槽、饰品槽、暗源和无尽分数等；最新信息取舍与优先级见 §8.2。
2. **三选一与换装**：区分装备、饰品与属性的玩家语义，明确新候选与旧件比较、品质 / 等级 / 效果、满槽引导、选中和跳过。三选一本身和换装交互不能与真实奖励规则脱节。
3. **风格与可读性**：真实战斗画面、QTE / 对话 / 暂停等状态、常见竖屏比例、遮挡与触控安全；设计确认后才考虑素材及工程落地。

**不包括**默认改玩法、决定武装数值 / 正式池、重做局外主武器界面、增加背包 / 商店、修改 QTE 机制或改变奖励节奏。用户只要求这两条线分交接，不意味着已经批准所有后续工作。

## 2. 一定要沿用的玩法与文案语义

- **“装备”**：用户要求换装界面把旧“主动”称为“装备”，这里指**影之武装**，不是局外使用的主武器。**“饰品”**是可换下的占槽效果，把旧“被动”改称“饰品”要基于实际语义分类。
- **属性不是饰品**：属性来自经验升级、不占装备槽、不能像饰品一样替换。属性卡使用“属性”标签是本线可讨论的方案，但至少绝不能误标为“饰品”。V1 消耗道具也保留符合 V1 规则的独立语义。
- **玩家可见**：装备 / 饰品有普通、精良、传说品质和等级；不同品质、等级的效果可能不同。池内抽取档位与品质 / 等级独立，内部圈数不应展示给玩家。经验属性也有品质，具体效果与概率仍由内容线和用户决定。
- **空槽**：点击新候选后直接装备。**已有同款**：点击后直接以新品质 / 等级 / 效果替换原槽，不是自动升级 / 合成。**异款且同类满槽**：点击上方候选后，下面列出同类旧件，点一个旧件立即替换。
- 名单打开时上方候选仍可点击；切到另一件后要**按该新候选重新执行规则**：若仍为满槽异款，刷新下方同类旧件；若已有同款或有空槽，则可能直接完成，不得假定所有切换都停留在比较态。
- 下方名单中的**“跳过”**放弃本次装备奖励，保留旧件、不给补偿，继续队列。不要新增重抽、双击、额外确认，或把跳过解释为“跳过当前候选但保留本次选择”；若交互设计需要新增行为，先给用户明确审议。
- 触摸新候选卡 / 旧件当前都有**点按即确认**语义；不能简单提案“点一下旧件看详情”，因为那一下就会替换。想做详情、预览或额外确认，须考虑如何不破坏已定流程，并与用户确认可能的交互变更；也可先研究不改变操作语义的展示形式。
- 全部装备奖励在属性升级前处理，同类型按到达顺序；两种奖励各自同次按种类去重。装备不刷新当前完全相同变体，但其他品质 / 等级的同款可能出现。装备三选一不保证武装 / 饰品同时出现。**不新增保底、开局免费装备或可见圈数。**
- 最新玩法真源 `design/gameplay-progression-loop.md` §3.3–§3.4；最新局部验证见 `plan/equipment-draw-priority-acceptance-20261125.md`。旧 P0 文档中禁止切候选 / 禁止跳过等内容已过时，不能覆盖新规则。

## 3. 当前 HUD 构成与必须保护的接线

这是本会话对源码和 Editor 的只读快照，不等于已拍到当前实机画面；实施前重新检查当前场景实例、Prefab 来源与覆盖。

| 模块 / 入口 | 当前已核对的职责 | 后续注意 |
|---|---|---|
| `Assets/Scripts/UI/BattleHUD.cs`、`Assets/Scripts/UI/HeroHUD.cs` | BattleHUD 优先用场景中的 `sceneHeroHUD`；英雄 HUD 提供生命、大招、经验球、QTE 挂点、复活等 | 当前 Battle 的 `sceneHeroHUD` 为 `HeroHUDRoot`；不能仅改 Prefab 就假定场景实例已跟随，须查 overrides 和影响范围 |
| `Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab`、`Assets/Scripts/UI/HeroHUDFlipCard.cs` | 场景中的 `HudCard` 来源于该 Prefab，当前展示版本 V3；V2 主动规则下随 QTE 活动翻面 | 保护 QTE 判定框与指示器挂点、翻面、时序、输入锁；旧 `design/bottom-hud-flip-card.md` 有更早 Boss 进入就翻面的说明，不能不看版本照搬 |
| `Assets/Scripts/UI/FrontItemBar.cs` | V3 的前排道具 / 主动技能槽；主动库存变化、冷却与 QTE 状态驱动，并提供教学定位 | 保持真实图标、槽序、冷却、点击、教学指向和输入锁；名字是历史名，不表示 V2 只显示消耗品 |
| `Assets/Scripts/UI/PassiveSkillRow.cs` | 右侧饰品 / 机制型被动图标、等级与溢出；按定义身份和等级更新 | 属性不应混入饰品排；已有注释称属性在左侧，但较新 `BuffDisplayPanel` 代码已停用左侧属性图标排，不能仅按旧注释声称现在能看到属性 |
| `Assets/Scripts/UI/BuffDisplayPanel.cs` | 左侧旧属性图标排当前不再使用；另承载旧道具 / 主动槽和 QTE 锁定接口 | 保持 V1 / 教学兼容。是否新做“已获得属性”展示、何种形式仍待用户决定，不应自动恢复旧排 |
| `Assets/Scripts/UI/ShadowSourceBar.cs` | 运行时创建暗源数值条，定位到主动栏附近 | 暗源与大招能量是不同资源；目前 10 份基础武装资产的 `shadowCostLevels` 为空，消耗为 0。首批是否启用 / 如何消耗待讨论，UI 不能伪造资源不足状态 |
| `Assets/Scripts/UI/DefenseButton.cs` | 按住防御、松手退出；教学还区分隐藏与静音、射线吞吐 | 保护按下 / 松开、预输入和防御区域的手势隔离；图标变暗不是把所有不可用原因当成同一状态 |
| `Assets/Scripts/UI/EndlessHud.cs` | 无尽模式分数、节点名和局结束面板，运行时创建独立 Canvas | 最新口径：战斗常驻仅无尽分数，节点 / 路线信息不常驻；内部圈数不进 HUD / 结算，不新增独立退出按钮或圈结算，退出走原暂停菜单 |

**易误认信息**：`HeroHUD` 等级球里的数字目前是**待选择的奖励次数**，0 时不显示，不是角色等级。经验球填充与数字不是同一种信息；不要以图形名称自行解释成“当前等级”。

HUD 状态可从玩家任务出发设计：普通战斗；武装就绪 / 冷却；存在输入锁、对话或 QTE；波末选择；持有 / 未持有饰品。若未来有非零暗源消耗，再区分资源不足。品质 / 等级是否常驻于每个槽位尚未确定；用户新确认升级球也承担角色详情按钮，打开时暂停，面板优先级提高，详见 §8.2。

## 4. 奖励与换装界面现状 / 已知缺口

### 4.1 分类标签不能全局替换

`Assets/Prefabs/UI/UpgradeChoicePopup.prefab` 的三张卡现在分别带有“主动”“被动”标签。`Assets/Scripts/UI/UpgradeCard.cs` 只按 `category == ActiveSkill` 显示主动，其余非 Item 显示被动，**经验属性也会走非主动标签**。因此不能只把 Prefab 里的“被动”文字全改成“饰品”，否则属性卡被错标。

需要以**本次奖励种类 + 内容真实语义**设计类别展示：影之武装 → 装备、占槽效果 → 饰品；属性不显示饰品，V1 道具不被误分类。确切属性标签与视觉造型需用户确认。`Assets/Scripts/Data/UpgradeRewardKind.cs` 中 `UpgradeRewardClassifier` 提供现有语义分类，但其“空 statId 机制”并不全是目前可装饰品；新 UI 不能仅凭任何一条旧枚举名称猜测。

### 4.2 当前旧件信息不足

`Assets/Scripts/UI/EquipmentReplaceListView.cs` 在运行时建立下方旧件条目，现有图标、名称、品质 / 等级，但**没有旧件具体效果**；是临时造型，不是最终美术。上方 `UpgradeCard` 显示新变体的品质、等级、效果 / 冷却，因此玩家需要额外记忆旧件作用。

建议在 UI 方案中回答：新候选是什么、旧件是什么、每件的关键效果 / 资源与冷却有何不同、当前点击将发生什么、何时能够跳过。以什么样的卡片 / 详情区 / 文字密度呈现，仍由用户审议。注意不把新旧件的属性按视觉相近强行计算“优劣”，也不展示尚不存在的数值。

### 4.3 卡面真实性高于换皮

当前代码与资产静态检查发现：

- 染病描述模板有 `{1}`、抡斧劈砍和追命锁链有 `{0}` 未见默认格式化器对应替换；资产描述还含 `**` 标记，不能假设 TextMeshPro 自动按 Markdown 加粗。
- 火龙舌的精良 Lv.1 / 传说 Lv.2 测试卡写了“灼烧暴击”，`ActiveSkillRunner` 的现行效果却从 Lv.3 起才开启。染病模板中写死的持续时间也应核对等级数据。
- `UpgradeCard` 的属性视图沿用当前 → 下一级预览；数值来源有逐级累计与射程覆盖等不同情况，不能套一套固定比较文案。

这些是需双方共同处理的风险，不等于本线可自行调整武装效果或数值。界面实施验收时，卡上的内容、品质、等级、冷却 / 消耗、条件和结果必须与真实运行效果一致；内容尚未确认时只用清楚标注的示例占位。

### 4.4 候选数量风险

`Assets/Scripts/Core/UpgradeChoiceManager.cs` 的 `EffectiveChoiceCount` 会加运筹天赋的候选数，而 `Assets/Scripts/UI/UpgradeChoicePopup.cs` 目前固定绑定 3 张卡。第 4 个候选可能抽出来却不显示，这是**静态风险，尚未实机复现**。另见 `Assets/ScriptableObjects/Talents/TalentTree_Stats.asset` 中运筹节点。方案需向内容 / 核心线反馈并核对该模式是否生效，不私自删天赋或承诺四选一已验证。

## 5. 美术与真实画面取证

- 新画风以 `design/art-style-guide.md` 为准：高清像素化三国战场、墨色笔刷底、金属边缘、清晰高对比文字，兼顾战斗节奏；该文用户概念图与已验收 1011 Idle 是新风格基准。旧 HUD / `31Reward` 等素材可用于识别技术接线和历史视觉，**不定义新画风**。
- 查图从 `memory/visual-library.md` 与 `_art_process/VisualLibrary/index.csv` 入手。`_art_process/VisualLibrary/shots/battle_overall_scene.png` 拍摄于 **2026-11-03**，早于这批装备抽池 / 换装实现；即便旧索引仍标 fresh，也不能当作当前新 HUD / 满槽换装的实机画面。可明确标“历史截图”讨论，不得冒充现状。
- 当前缺少最新的普通战斗 HUD、武装冷却 / 饰品持有、装备三选一、**同类满槽换装**以及相关 QTE 状态截图；正式定布局之前，应在用户允许的前提下遵守视觉库抓取流程，保护 Unity 现场和真实存档，采集 / 登记可追溯的当前实机图。**本交接未拍摄、未进入 Play**。
- 图像 / 视频生成前：提交完整中文 + 英文提示词、负面词、参考图各自职责、尺寸、质量、透明度 / 时长（适用时）、目标和验收点，等待用户明确批准；参数或提示词实质变化需再批准。GPT Image 项目偏好 `quality=max`，具体规范见 `memory/user-preference.md`。用户未批准之前不得提交生成或远程服务请求。

## 6. 内容线与界面线的接口和并行办法

| 界面需要 | 内容 / 核心线负责提供或确认 | 本线可先独立做什么 |
|---|---|---|
| 奖励类别 | 影之武装、饰品、属性、V1 道具的实际语义；种类 / 变体身份 | 制定“装备 / 饰品”、属性不误标的层级和标签方案 |
| 新 / 旧变体 | 名称、图标、品质、可见等级、效果、目标、触发、冷却 / 消耗及其真实来源 | 用明确标注的示例信息设计布局、长短文案、满槽比较和可读性 |
| 属性 | 本次增量、累计结果、作用对象 / 上限 | 讨论卡片怎么说明“这次得到什么”，是否需要随时查看已有属性 |
| 技能使用状态 | 就绪、冷却、资源、输入 / 对话 / QTE 锁的可靠数据，首批暗源仍未定 | 先设计状态视觉与层次，不假装资源不足功能已启用或把所有灰态混为一谈 |
| 候选 / 槽位规则 | 空槽、同款原槽、满槽异款、上方切换 / 跳过；实际扩槽数量与候选数 | 设计相应视觉引导及不同数量的版面，不更改已定点击语义 |

**两线可独立**做调研、信息清单、效果方案、草图与文案；不需要等对方把所有正式数值或美术做完。正式落地前应同步共同字段和更新时点，特别是**名称 / 类别 / 品质 / 等级 / 效果描述 / 冷却 / 消耗 / 状态与持有身份**。

避免同时写同一文件：UI 线优先 `Assets/Scripts/UI/` 和 UI Prefab；内容线优先各池资产、定义资产和效果 / 抽池核心。`UpgradeDefinition`、描述格式化器、`UpgradeChoiceManager`、`Assets/Prefabs/UI/UpgradeChoicePopup.prefab` 等是共享接缝；任何一线准备修改前先约定谁负责、何时交接，读取对方最新差异，不能以 `git restore`、整文件覆盖或 `Save All` 清除对方未提交工作。该分工不构成修改授权。

## 7. 继续讨论时建议产物与验证

按新对话用户要求选择，不自动实施：

1. **信息架构**：列常态、技能冷却 / 锁定、QTE、奖励、满槽、暂停下各元素职责与交互；把必有 / 可延后 / 待用户决定分开。
2. **线框与文案**：在真实竖屏画面上标区域，设计装备 / 饰品标签、新旧候选比较、直接装备 / 同款立即替换 / 满槽点旧 / 切候选 / 跳过提示；给出可选方案而非宣称用户已确认。
3. **分辨率与输入检查**：常见长宽比、刘海 / 安全区、字号、按钮触达、文本溢出和多 Canvas 遮挡 / 射线。`design/ui-resolution-adaptation.md` 为历史参考，当前是否已修须重新核实。
4. **获批实施后**：检查所有目标实例与 Prefab overrides，利用 Unity API 修改结构化资产并保存正确目标；保护数据接线、QTE 指示器、暂停与对话输入、教学定位、V1 道具，以及既有游戏演出“暂停冻结、UI 继续”的规则。
5. **按获批范围验收**：真实数据与显示一致；空槽 / 同款 / 满槽及切候选、跳过可用；连续奖励队列不丢；候选数量、不同槽位数、长文案 / 不同分辨率无隐藏或遮挡；QTE / 对话 / 防御按住松开 / 教学 / V1 不回归。隔离真实存档并在用户允许时做运行与视觉验证，最终由用户游戏验收主观可读性和手感。

创建本文时只写了交接；后续整屏概念图已生成并获用户对整体观感的正面反馈，见 §8.9。正式新 HUD、新换装外观、拆件素材、内容数值与完整实机验收都**尚未完成**；新方案入口见 `plan/combat-hud-full-plan-and-p0-art-handoff-20261126.md`。

## 8. 2026-11-26 最新：Battle HUD 布局概念图生成交接

### 8.1 当前状态与授权（概念生成前的历史快照）

> 以下保留当时的原始准备情况，**不是当前成图状态**；概念图后续已按用户批准的变化生成，见 §8.9。下一次生成仍须对实际方案另行审批。

- **用户明确请求**：将本节方案写入交接，用户将在**别的对话发起生成**。本对话只准备文件，**没有调用生图 API、没有生成概念图、没有部署 Unity、没有进入 Play Mode**。
- **进度与交付**：用户画了草图并确认它只作“大致布局位置参考”；首张完整战斗概念图的参考职责、中文 / 英文提示词和参数已在本对话展示供审阅，用户要求写交接，**不代表已明确批准调用生成接口或验收最终画面**。生成后先交用户目视反馈；未获明确实施授权不得导入 Unity、改脚本 / 场景 / Prefab / 存档或重新布置 UI。
- **后续审批**：发起对话须先重新展示本节完整中英文正向、负面提示词、三图职责和参数，等用户明确批准后提交一次。若实际参考图、提示词、模型、尺寸 / 画幅、质量、透明度或数量有实质变化，先展示变化并重新取得批准。用户已在发起对话明确批准完全相同方案并要求生成时，可复用该批准。不得自动重试或顺手生成额外版本。
- **工作区快照**：检查时 `HEAD=f6a0b6bf`；Git 有并行修改 `Locus/knowledge/plan/pre-launch-content-backlog.md`，以及本交接与 `Locus/knowledge/plan/shadow-equipment-accessory-attribute-content-handoff.md` 两个未跟踪文档。不要覆盖或清理其他对话的工作；发起生成 / 落地前重新核对 Git 与 Editor。最近只读 Unity 回报 `Assets/Scenes/Battle.scene`、Edit Mode、`dirty=false`；后续仍需复核。
- **画面证据**：尚未取得当前版本包含已装备武装 / 饰品及 Boss 的完整正式战斗截图。已选实机参考是 2026-11-23 的**历史战斗截图**，只能用于镜头和空间比例，不可冒充当前状态或当作最终布局验收。用户说现有场景和敌人可以不采用，只保留项目画风方向。

### 8.2 本轮用户确认的范围、优先级与未决点

本对话目标：先讨论并观察 **Battle 画面 UI 布局与样式**，确定给玩家显示的内容，再出美术概念、资源并部署；**波末装备替换面板原目标为 P1**，单独讨论，不要求本次概念图绘制该面板。以下是用户确定的优先级，不等于同时授权实现：

| 优先级 | 用户确认内容 |
|---|---|
| **P0 · 战斗核心** | **生命**：水平从左往右填充，失血时右端向左缩；槽内数值按用户再次确认的 **最大 / 当前**，如最大 120、当前 80 显示 `120/80`。**大招**：充能进度、是否可释放，玩家头像兼大招按钮。**武装 / 饰品**：两个可点击武装按钮围绕大招头像，最多 2 个；饰品最多 4 个、被动、不显示倒计时；可用的空槽要显示，武装和饰品均需比当前更易看，武装尤其需容易点击。**暗源**：独立图标 + 数字 + 充能进度，参考《影之刃零》，不沿用当前细横条；当前项目是连续值，具体进度 / 单位语义先看可靠参考再定。**升级球**：经验进度 + 待选属性升级次数，同时可点开角色信息；**待选装备次数**独立显示，只数波末武装 / 饰品奖励选择次数。**敌人状态**：普通敌人受攻击时才显示血条，Buff 有则常态显示且不依赖血条显隐；Boss 顶部常驻血槽、右侧头像、血槽下方状态 UI；当前已有 Boss 架势信息应保护。 |
| **P1 · 辅助 / 查看** | 防御按钮、暂停按钮；护盾状态包裹玩家血条并显示护盾数字；**角色信息 / 装备详情面板**由升级球打开，打开时暂停，可查看当前角色数值 / 装备及其详情。用户再次明确“提升显示优先级”是 **入口更醒目 + 面板显示层级更高 + 开发顺序提前**。临时增益图标统一承接连击加成。波末装备替换面板也属于原任务 P1；其与角色面板的具体开发先后未定。 |
| **P2 · 情境** | 连击数；蓄力 / 攻击提示；QTE、教学与对话。敌人 / Boss 状态已升入 P0，不能留在 P2。 |
| **P3 · 事件 / 模式** | 击杀数仅事件提示，沿用现有架构；无尽分数仅无尽模式常驻。路线 / 节点信息不常驻，只在路线选择情境显示如难度、敌人等相关信息；不显示关卡 / 波次进度。 |

**明确不显示于战斗常态**：局内铜钱、复活次数、路线 / 节点信息、关卡 / 波次进度、内部圈数。只改变 UI 取舍，不等于删除铜钱、复活或路线玩法 / 存档。破防值既有规则是**不做 HUD 条、不显示具体数值**，通过枪的姿态表现。

**布局方向**：不大搬迁现有 UI 大分区，以用户手绘草图为相对关系依据；暂停左上、Boss 顶部（头像在血槽右）、敌人在中间、防御中下、玩家 HUD 底部；头像 / 大招在左下，两个武装环绕头像，升级球邻近但要有独立的清楚边界、可触控面积和间隔以避免误触；饰品在右侧、生命槽在饰品下方 / 头像右侧；暗源、玩家临时增益和待选装备数要有清晰独立归属。**不照搬草图线框、圆形、尺寸或文字**，可为触控和可读性适度微调；不要额外新增角色信息按钮（升级球已承担该功能）。

**待用户后续裁决**：暗源的“总资源进度 vs 下一份进度”及参考细节；未开放饰品槽与可用空槽如何区分；暗源及待选装备数量的精确落点；Boss 架势在血槽组的具体排布；普通敌人疾病 / 灼烧等负面状态是否统一使用 Buff 图标与具体显隐；多个 Boss 同屏是否出现；具体像素尺寸、形状、风格 / 资源、角色面板与替换面板先后。草图中 `装备按钮1` 重复两次是**两个独立武装**，不是要求只画一个。

**工程差异，不擅自改玩法**：

1. 当前 `Assets/Scripts/Core/ActiveSkillInventory.cs` 的容量 = 基础 + 天赋“巧思”，`Assets/ScriptableObjects/Talents/TalentTree_Stats.asset` 仍配置主动 `+1`（理论可到 3）；饰品基础 2 + 当前“博学”1（这份配置到 3，不等于已达 4）。用户最新 **武装最多 2 / 饰品最多 4** 是 UI 容量方向，后续落地需与内容线协调天赋、持有状态与已有存档，不能偷偷删除 / 限制。
2. `Assets/Scripts/UI/HeroHUD.cs` 目前血量左右向中间收缩；场景生命文字目前关闭；`Assets/Scripts/UI/BattleHUD.cs` 部分刷新用基础生命而非动态 `PlayerState.MaxHealth`，上限变化与护盾路径存在静态显示风险，尚未实机复现。本次不修改。
3. 现行升级球用 `PendingChoiceCount`，把属性、装备、V1 道具混在一起；用户新口径要求分开。装备箱到玩家才入装备队列，装备奖励优先于属性；候选短缺 / 无有效候选可能导致实际选择数量与队列数不一致，不能把待选次数当成已获得件数。
4. 当前场景武装外框约 `62×96` 画布单位，内部图标约 `48×48`；源码 `BuffIcon.Setup` 会把图标设为射线目标，外框当前未开启射线目标，存在命中区域比视觉外框小的**静态风险**。未来核对实际射线与触控，不能只放大贴图；也不能让放大点击区抢敌人攻击 / 防御输入。
5. 普通敌人 `EnemyHealthBar` 的加攻图标已独立于血条，但疾病 / 灼烧状态条与血条根当前耦合；Boss `Assets/Prefabs/UI/BossHealthBar.prefab` 当前无头像字段。只读找到 `Assets/ScriptableObjects/Dialogue/BossDialogueProfile_104.asset` 及其对话头像，不代表其他 Boss 已接对应头像。
6. 当前图片为静态设计示例，**不能证明**真实屏幕尺寸下的可触达、计数、显隐、暂停、素材状态或玩法效果；真实运行验证需要另行授权、保护存档并检查相邻状态。

### 8.3 历史整屏概念图请求的输入、参数与输出（仅审计，不可复用参考清单）

> 下列三张图及分工是 **2026-11-26 已完成的整屏概念图请求记录**，只说明当时怎么生成了 `combat_hud_concept_v1.png`。其中 2026-09 旧战斗画风图是历史输入；该整屏成图现已由用户明确指定为当前 HUD 权威参考。未来 HUD 组图不得因此重新选用旧图替代当前权威图。真实请求记录在 §8.9。

**当时的历史生成目标**（已完成，不是待执行任务）：制作一张竖屏 Boss 战画面，展示 Boss 信息、战斗区域、玩家 HUD、暗源、待选装备、状态、防御与暂停，评估相对布局和整体气质；数值与图标均为示例。原计划 1:2，实际获批并生成的结果为 1024×1536，见 §8.9。

旧参考职责只记录当时上下文，不是当前 HUD 参考清单：

| 顺序 | 图与 Windows 绝对路径 | 角色 | 已核对尺寸 / SHA-256 |
|---|---|---|---|
| 1 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\Library\Locus\tmp\combat_hud_concept\user_layout_sketch.png` | **用户原始草图**，唯一主要布局参考；只继承 UI 大致相对位置，不逐像素临摹、不复制圆形与线框。 | `540×1080`、RGB；`bf49a52dfb691c49829580601d7302bd4bd70e0e759df4d60728c0e31a66cb60`。来自本对话用户消息，字节核验一致。 |
| 2 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\Library\Locus\Screenshots\locus_game_20261123_182539_360.png` | **2026-11-23 历史实机截图**，只参考竖屏战斗视角、敌人比例及战斗空间；不复制截图旧 HUD、调试文字、铜钱，不把它当当前版本完整画面。 | `640×1280`；`2690a9dbc330c655338d1758900fb59924eb9f1d864cf966dd19b30c4cf771ff`。 |
| 3 | `C:\Users\Administrator\Downloads\微信图片_20260928101136_13_455.png` | **项目战斗画风参考**，只取高清像素化三国、材质、色彩、墨笔 / 金属 UI 气质；不复制其旧 HUD 布局或大斩击。 | `1024×1536`；`a41aa2bcb271ea404f9e9e8577844d56f19ed25a6222bfe509579c97d6a02b7f`。 |

**临时路径风险与可恢复步骤**：参考 1、2 在 `Library/`，可能被 Unity / Locus 清理或机器切换丢失；参考 3 是本机 Downloads，另一机器也未必有。不得静默替换。原对话为 `locus://session/e275ebcd-13f6-435c-8bf9-6de63cd6954f`：用户草图来自消息 `e713fdea-3f91-46b6-b4ef-3388d558bb17`，历史战斗图来自工具消息 `54b75373-6608-4366-989a-3f5dfe48dd2b`，都在消息 `images[0].data` 里。可按 `H:/locus/locus-python-sdk/docs/sessions.md` 用只读 `locus.read_session` 分页找到对应消息，**解码到 `Library/Locus/tmp/combat_hud_concept/` 前先检查目标是否已存在，避免覆盖**；解码后按本表验证完整 SHA-256、尺寸和参考身份。会话权限 / 图片数据不可用或哈希不符时，不得用相似图冒充，需向用户说明并索取正确参考。参考 3 优先按上面路径与哈希核验，缺失时从用户已确认的原始概念图重新定位 / 询问；改变实际参考须重新审批。

| 参数 | 本轮已展示的拟议值 |
|---|---|
| 模型 / 路由 | `gpt-image-2.6-sunburst`；`POST https://api.muskapis.com/v1/images/edits`，multipart `image[]`。2026-11-26 只读 `GET /v1/models` HTTP 200 且该模型在列表；不保证发起时仍可用，发起前再查；凭据从环境读取，不打印。 |
| 宽高 / 数量 | `size=1024x2048`、`n=1`，1:2 对齐草图。旧项目中其他模型曾用此规格，但**当前 2.6 路由对此尺寸尚未实测**；不支持即停止报告，不偷偷改尺寸、拉伸、裁切或重试。 |
| 品质 / 输入 | `quality=max`、`input_fidelity=high`。 |
| 格式 / 背景 | `output_format=png`；完整不透明战场画面，不需要透明；拟不传 `background` 字段，不能以此宣称透明或另行添加透明要求。 |
| 提示词 | 发起时将下列**英文正向 + 英文负面约束**合并进一次 prompt；中文为同一语义的审阅版本，不分别发两次。若接口无独立负面字段不凭空增加。 |
| 交付 | 拟创建 `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_concept_v1\`。保留生成原图、实际中英文与负面文本、参考顺序 / 哈希、真实请求参数 / 状态 / 输出尺寸 / 回读结果，不保存或打印密钥；不覆盖已有不同产物。该路径目前只是计划，**尚未创建候选成图**。 |

**《影之刃零》暗源参考边界**：本对话从游民攻略取得过参考候选 `Library/Locus/tmp/pbz_hud_reference/gamersky_11813_bottom_detail.jpg`，右下有紫色图形和数字，但无法仅凭一帧严谨确认其就是用户指定的暗源控件，也无法确认充能动态；[影之刃 Wiki「暗源」](https://wiki.biligame.com/yingzhiren/%E6%9A%97%E6%BA%90) 说明用途但不是 UI 视觉证据。用户选择“先看参考再定”，因此首图只用图标 + 数字 + **未定进度语义的视觉占位**，不以此候选冒充已确认的原游戏动态或将外部素材入库。初拟三张 `image[]` 中不包含此第三方候选。

### 8.4 本次展示的完整中文正向提示词

```text
请根据提供的三张参考图，为一款竖屏三国战场动作游戏制作一张完整的战斗 HUD 概念图。画幅为 1:2 竖屏，输出单张完整游戏画面。该图用于评估界面布局、信息主次与战场画面之间的关系，不是可直接切片部署的游戏素材。

三张参考图的职责不同：

参考图1是用户亲手绘制的界面草图，是本次UI元素相对位置关系的主要依据。保留草图中暂停、Boss血条和头像、防御、大招头像、两个武装、饰品、升级球、暗源、玩家血条与状态图标之间的大致区域和相互关系。草图只是示意，不要求复制白底、线条、圆形占位、文字排版或逐像素尺寸。可以为了可读性和操作安全做适度微调，但不要把整套界面重新排列。

参考图2是本项目过去的一张竖屏真实战斗截图。只参考本项目的战斗视角、敌人与屏幕的比例、战场空间和底部HUD与敌人之间的关系。它不是最终美术风格或最终HUD要求；不要复制截图里的调试按钮、关卡测试文字、金币显示、旧界面图案，也不要求保留截图中的现有敌人或场景素材。

参考图3是本项目的三国战场与战斗界面美术方向。参考高清像素化的大形体、清晰色簇、暖黄土与冷铁甲、克制的朱红、墨色笔刷信息承托、金属边缘以及明确易读的文字。它只决定整体画风和材质气质，不照搬其原有的战斗HUD布局、技能数量或大面积斩击特效。

画面是一场竖屏第一人称战斗。场景具有明亮、厚重的三国战场气质：暖土道路、冷灰金属、军旗和适量战场景物，敌人位于画面中部，留出能够看清敌人和战斗空间的区域。不要将一个第三人称主角全身放在画面中央。场景和敌人可按项目画风重新设计，不要求复制现有素材。

UI按参考图1的大致关系组织：

1. 左上角放一个暂停按钮。

2. 顶部为Boss信息组：横向Boss生命槽，Boss头像位于血条右侧，Boss状态图标位于血条下方。保留Boss架势信息，与血量和状态区形成清楚的层级，不挡住暂停按钮。Boss头像仅作示例，不指定最终Boss形象。

3. 屏幕中央保留战斗空间。画面中的一名普通敌人可用示例血条表现“受到攻击时显示血条”；一枚敌人Buff图标位于对应敌人附近，视觉上与血条能够分别存在。示例状态不代表新增战斗机制。

4. 防御按钮位于中下方、战斗区和底部玩家HUD之间，保持草图的整体位置关系。

5. 左下方是玩家头像兼大招按钮，大招充能状态围绕或结合头像展示。两个影之武装按钮分别位于头像附近，参考草图中一个偏上、一个偏右的关系。两个按钮尺寸明显易于触控；它们与头像靠近成组，但彼此边界清楚。可以用一件武装就绪、一件武装冷却中的示例展示，冷却数字只作排版示例。

6. 升级球位于头像附近，能够显示经验进度和待选择的升级数量，同时是打开角色信息的按钮。它与大招头像应有清楚的独立轮廓及可操作间隔，避免视觉上看成同一个按钮。不要额外增加第二个角色信息按钮。

7. 暗源使用独立图标和数字，位于玩家操作区附近，表现为与大招、经验不同的资源。暗源的具体充能形式尚未决定，本图只做可识别的视觉占位，不把具体资源数值或规则画成既定结论。

8. 玩家头像右侧显示四个饰品槽位的示例，允许其中有已装备与空槽，用于观察最大布局容量。饰品是被动显示，不画冷却倒计时，不表现为要点击释放的武装按钮。

9. 饰品下方、玩家头像右侧是一条横向玩家生命槽。生命从左向右填充，示例当前生命80、最大生命120，槽内数字严格按“120/80”显示；红色填充长度对应当前生命比例。数值仅作排版示例。为之后可能在生命槽包裹护盾状态留出空间，本图不需要展示护盾。

10. 在玩家头像下方放少量临时增益图标作为布局示例，包括已有连击加成可使用的状态位置；不要把临时增益误画成额外的武装或饰品槽。待选择装备奖励数量放在武装区域附近的独立小位置，不覆盖某一件武装图标，也不与升级球的待选升级数字混为一谈。

整体保持战斗画面主体清楚、UI信息易读。可交互的武装、大招、升级球和防御应有清楚的视觉区分与间隔；饰品和状态是信息展示。不要为装饰把HUD画成遮挡战场的大块厚面板。UI材质统一、文字区域安静，颜色与造型服务战斗功能。

只输出一张完整的竖屏游戏画面概念图，不要手机外壳、多方案拼版、说明线或设计标注。图中数字、技能图标和敌人均为示例，最终内容、尺寸和资源需要后续确认。
```

### 8.5 本次展示的完整中文负面约束

```text
不要把用户草图当作要原样描摹的最终造型；不要改变暂停、Boss、玩家信息和防御的大区域关系；不要额外增加武装槽、饰品槽、角色信息按钮或其他功能入口。不要显示局内铜钱、复活次数、路线节点、波次进度或内部圈数。不要给饰品画倒计时。不要把升级次数和装备奖励次数合并为一个数字。不要用巨大的角色立绘、武器或斩击特效遮住敌人和UI。不要把全部底部UI做成厚重大面板，不要让头像、升级球和武装按钮相互覆盖。不要出现落地页开始按钮、关卡选择、商店、任务栏、充值或额外导航。不要手机外壳、多画面拼版、设计标注、无关文案、乱码标签、水印、照片写实、软萌糖果塑料风、科幻霓虹或随机马赛克噪点。
```

### 8.6 Full English Positive Prompt

```text
Using the three supplied reference images, create one complete portrait battle-HUD concept for a Three Kingdoms battlefield action game. The canvas is 1:2 portrait. This image is for reviewing overall layout, information hierarchy, and how the interface coexists with the battle scene. It is not a production sprite sheet or a directly deployable Unity asset.

The three references have distinct roles:

Reference 1 is the user's hand-drawn interface sketch and is the primary reference for the relative positions of UI elements. Retain the approximate regional relationships among pause, the Boss health bar and portrait, defense, the player ultimate portrait, two armament buttons, accessories, the upgrade orb, Shadow Source, player health, and status icons. The sketch is schematic: do not copy its white background, rough lines, circular placeholders, typography, or pixel-exact sizes. Adjust spacing and sizing moderately for readability and safe interaction, but do not rearrange the whole screen.

Reference 2 is an older real gameplay screenshot from this project. Use it only to understand the portrait combat viewpoint, the enemies' scale on screen, the combat area, and the relationship between the battlefield and the bottom HUD. It is not the final art style or final UI layout. Do not copy its debug buttons, stage-test text, coin counter, or old UI graphics. Existing scenery and enemy art are not mandatory to reproduce.

Reference 3 is the project's Three Kingdoms battlefield and combat-UI style concept. Use it for substantial high-definition pixel-art forms, organized color clusters, warm earth against cool iron armor, restrained vermilion, dark ink-brush information backings, metal edging, and clean legible numbers. It defines visual language and materials, not the final arrangement or number of buttons. Do not copy its existing HUD layout or large slash effects.

Show a portrait, first-person battle. The world should feel like a bright but weighty Three Kingdoms battlefield, with an earthen road, cool gray metal, military banners, and restrained battlefield scenery. Place enemies in the central combat area and leave them readable. Do not place a full-body third-person player character in the middle of the screen. Scenery and enemies can be reinterpreted in the project's art direction rather than copied from current assets.

Arrange the interface according to the approximate relationships in Reference 1:

1. Place one pause button at the upper left.

2. Create a Boss information group at the top: a horizontal Boss health bar, a Boss portrait to the right of the bar, and Boss status icons below the bar. Preserve a readable Boss poise indicator as part of the Boss information group. Keep this group distinct from the pause button. The portrait is illustrative and does not decide the final Boss design.

3. Keep the middle of the screen available for combat. One ordinary enemy may have an example health bar to illustrate the state after being attacked. Show an example enemy buff icon near that enemy, visually independent from the health bar. This is a presentation example, not a new combat mechanic.

4. Place the defense button in the lower-middle area between the battle space and the player HUD, maintaining the sketch's overall relationship.

5. Place the player portrait, which is also the ultimate button, at the lower left. Show ultimate charge on or around the portrait. Place exactly two Shadow Armament buttons around the portrait, one approximately above and one approximately to its right, following the sketch. Make both clearly large enough to read and operate. They belong to one action group but their boundaries are distinct. One may be ready and the other on cooldown; the cooldown number is an illustrative layout sample only.

6. Place the upgrade orb near the player portrait. It displays experience progress and the number of pending level-up choices, and it also opens the character information panel. Give the orb and ultimate portrait distinct silhouettes and a clear gap so they do not appear to be the same button. Do not add a second character-information button.

7. Show Shadow Source as a distinct resource icon and number near the player action area, visually distinguishable from ultimate charge and experience. Its exact charge representation is undecided; use a recognizable visual placeholder without establishing a specific resource rule.

8. Show four illustrative accessory slots to the right of the player portrait, with a mixture of equipped and empty slots if useful to review maximum layout capacity. Accessories are passive information: no cooldown numerals and no appearance suggesting that they must be tapped to activate.

9. Beneath the accessories and to the right of the player portrait, place one horizontal player health bar. The fill grows from left to right. For the example, maximum health is 120 and current health is 80, so the text inside the bar must read exactly “120/80”; the red fill represents the current-health proportion. The values are for layout review only. Leave room for a future shield treatment around the health bar, but do not show a shield in this image.

10. Place a few illustrative temporary-buff icons below the player portrait. This area can include the existing combo-buff category, but it must not look like extra armament or accessory slots. Place the count of pending equipment rewards in a separate small information position near the armament area; do not cover an individual armament icon or merge this count with the upgrade orb's pending level-up number.

Keep enemies and the battle scene readable. Clearly distinguish and separate the interactive armament, ultimate, upgrade orb, and defense controls; accessories and status icons are informational. Avoid making the bottom HUD a large heavy panel that blocks the battlefield. Use consistent UI materials and calm, readable text areas; visual treatment should support function.

Output one complete portrait game-screen concept only, without a phone frame, multi-option presentation board, measurement lines, or design annotations. All numbers, skill icons, and enemies are illustrative; final contents, dimensions, and production assets will be decided later.
```

### 8.7 Full English Negative Constraints

```text
Do not trace the user's sketch as final art. Do not change the overall regions of pause, Boss information, player information, or defense. No extra armament slots, accessory slots, character-information buttons, or unapproved interface entries. No in-run coin counter, revive count, route-node label, wave-progress display, or internal loop number. No cooldown numerals on accessories. Do not merge pending level-up choices and pending equipment rewards into one number. No giant character illustration, weapon, or slash effect obscuring enemies or UI. No bulky bottom panel covering the battlefield; no overlapping player portrait, upgrade orb, or armament buttons. No landing-page start button, stage selection, shop, task strip, recharge control, or extra navigation. No phone frame, multiple concepts on one sheet, annotation lines, unrelated text, gibberish labels, watermark, photorealism, cute candy-plastic style, sci-fi neon, or random mosaic noise.
```

### 8.8 候选图审核重点与后续边界

1. **结构数量**：是否遵循用户草图的大区域关系；Boss 头像在血条右、状态在血条下；只有 2 个武装 / 4 个饰品示例，不多出按钮、不出现铜钱 / 复活 / 圈数 / 进度等已排除信息。
2. **操作辨识**：大招头像、升级球、两个武装和防御是否清楚区分；升级球与大招、两件武装之间视觉边界是否足够清晰。**视觉可读不等于触控实测通过**。
3. **底部空间**：饰品 + 生命 + 玩家状态是否拥挤，生命 `120/80` 与填充方向是否按用户口径；升级待选数与装备待选数能否区分；没有为美观挡住战斗。
4. **Boss 与普通敌人**：顶部血量 / 架势 / 头像 / 状态清晰且不压暂停；普通敌人 Buff 有独立空间；静态样张不能证明受击显隐与持续状态逻辑。
5. **风格与证据**：遵循项目画风，不把历史场景 / 敌人强制当最终资产；错误文字、乱码、数量错误、遮挡或模型自行改布局要如实报告。**概念图由用户审阅，不是 UI 定稿或可部署拆件**。
6. 文件确实落盘后，校验 PNG、宽高 / 画幅与输入哈希，保留原图和实际请求记录；直接展示图并提供 Windows 绝对路径。失败 / 连接中断要如实报告，不自动重试。随后是否修改提示词、再生成或部署由用户决定。

### 8.9 生成结果（2026-11-26 执行，保留的一张正式概念图）

**状态**：已生成并保存 1 张正式概念图；用户后续对整体观感给予正面反馈，但尚未逐件、逐尺寸确认。未导入 Unity、未改任何脚本 / 场景 / Prefab / 资产、未进入 Play Mode。最新 P0 生产交接见 `plan/combat-hud-full-plan-and-p0-art-handoff-20261126.md`。

| 项 | 实际值 |
|---|---|
| 产物 | `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png` |
| 尺寸 / 格式 | `1024×1536`、PNG Color Type 2（RGB，不透明）、`3,333,141` bytes |
| SHA-256 | `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0` |
| 请求 | `POST /v1/images/edits`，`gpt-image-2.6-sunburst`，`size=1024x1536`，`quality=max`，`output_format=png`，`n=1`，不传 `background`（回显 `opaque`），**不传 `input_fidelity`** |
| 结果 | HTTP 200，133.63s，usage total 9869（input 4381 / output 5488） |
| 参考图 | 三张按 `image[]` 顺序实际附带；提交前逐张校验 SHA-256 与尺寸，与 §8.3 表一致 |
| 提示词 | §8.6 + §8.7 原文，仅改画布一句（见下）；中文版未发送 |
| 记录 | 同目录 `attempt1–5` 的 `request/response/status`、`prompts/`、`probes/` |

**与 §8.3 已批准方案的差异（均已单独获批）**：

1. `size`：`1024x2048` → `1024x1536`。原尺寸两次提交均 502；用户 2026-11-26 批准改用 1024x1536。
2. 画布句：`prompt_en_positive_canvas2x3.txt` 把 “The canvas is 1:2 portrait.” 换成 2:3（1024x1536）满幅、不做上下留边的表述；其余文本逐字未改（与 §8.6 比对仅此 1 行不同）。
3. `input_fidelity`：`high` → 不发送。探针证明「多图 + `input_fidelity=high`」是本轮唯一稳定失败组合，用户批准去掉。

**失败与探针证据（同一条 edits 链路、同令牌）**：

| 编号 | 参考图 | quality | input_fidelity | 结果 |
|---|---|---|---|---|
| 正式 1（1024x2048） | 3 | max | high | 502，33.6s |
| 正式 2（1024x2048，原样重发） | 3 | max | high | 502，44.2s |
| 正式 3（1024x1536） | 3 | max | high | 502，29.3s |
| P1 三图 + 短词 | 3 | max | high | 502，30.7s |
| P2 单图 + 完整提示词 | 1 | max | high | 502，16.1s |
| P3 只换尺寸 | 1 | 默认 | – | 200，37.4s |
| P4 尺寸 + max | 1 | max | – | 200，106.8s |
| P5 尺寸 + fidelity | 1 | 默认 | high | 200，34.1s |
| P6 三图 + max + fidelity（健康路由复测） | 3 | max | high | 502，51.7s |
| P8 三图 + max，无 fidelity | 3 | max | – | 200，124.2s |
| 正式 4（1024x1536，无 fidelity） | 3 | max | – | **200，133.6s** |

结论（仅代表 2026-11-26 该中转站状态）：`size=1024x2048` 未验证即失败；`1024x1536`、`quality=max`、`input_fidelity=high` 单独都可用；**三张参考图叠加 `input_fidelity=high` 会稳定 502**（单图 + high 可用，三图去掉 high 可用）。另有一次误判成本：为验证 multipart 而发的 `size=1x1` 参数探针没有被接口拒绝，反而真实出图（响应只打印未落盘），属计划外计费一次。

**未验证 / 后续**：

- 生成者当时的会话通道只接收文本，无法目视读图；**用户之后对整体观感给予了正面反馈**，但这不等于 §8.8 所有结构、文字、尺寸、功能或触控问题均已逐项验收。
- 图为 RGB 不透明，非可拆件素材；不构成 UI 定稿、触控实测或工程落地授权。
- 若重做当时的**整屏概念图**，实际参数和提示词必须重新向用户展示并获得批准；1024x1536 / max / 不传 input_fidelity 是这次整屏成功的历史记录，不应误当作后来任何单件素材必须沿用的画布。`input_fidelity` 的失败组合是否长期成立仍需按当日路由核实。

