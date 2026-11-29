---
id: kd_9d4eba0d-7906-4e05-b33b-ecf423025f04
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 完整方案与 P0 素材生成交接

> **续接状态｜2026-11-26**：用户认可首张战斗 HUD 概念图的整体观感，要求进一步完善完整方案与 P0 生成交接；不是逐件、逐尺寸签收。本文为**方案和生成准备**，不是已完成实现，也不是下一次生图、导入或 Play Mode 的授权。
>
> **第一阅读顺序｜更新 2026-11-28**：当前权威 HUD 画风、已弃用旧独立产物与功能组图计划，先看 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md` §0–§3；逐批路线在该文件 §3.2，B01 首批完整待审稿在 §3.3。P0 玩法／数据历史真源在本文 §1–§8。本文件后续生成批次、P0 拆件表和 G1 prompt 多为 V1 时代记录，除明确更新段落外均不得作为当前组图或生图指令重发。
>
> **当前决策入口｜2026-11-28**：本文件保留早期 HUD 功能与数值交接，可能含过期的独立框件拆法与批次建议；不得据此复用 V1 资产或继续旧批次。旧产物弃用、功能组图规划和一次／分批判断见 `memory/combat-hud-functional-art-redesign.md` 与 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md`；当前风格权威是用户指定的 `combat_hud_concept_v1.png`。
> **本文件 §0–§15 含多个旧时点状态和审批稿**：当前仅以本条与 `design/art-style-guide.md` §2.3 为准。G0 专属 HUD 概念图仍是权威；此前 G1、G2–G4、G5 和四家族板全部弃用，旧文本只供审计，不是当前待做清单或复用许可。

## 0. 2026-11-27 交接快照（历史状态；不可作为当前待办）

> **历史状态，已被后续完成记录覆盖**：本节开头关于 G1 尚未定位、暂停生产的记录对应 2026-11-26 的中间状态。G1 武装圆环之后已生成并由用户验收；G2–G4 六框体也已组图生成并通过。不要依据本节旧的“接手后最短路径”继续裁片或发起旧 G1 请求。当前 HUD 权威参考与批次状态见本文最上方、§9，以及 `design/art-style-guide.md` §2.3。

> **状态**：P0 首件（G1 武装圆环）的生成路线已由用户改选为**方案 C：裁出紧致裁片 → 当参考 → 1024² 生成 → 缩小使用**。本轮只做只读核查 + 裁片定位，**没有调用任何生成接口、没有改代码 / 场景 / Prefab / 配置、没有进 Play Mode**。停在「无法定位武装圆环」这一步，用户决定把生产交接给下一个 AI。

### 0.1 本轮用户做出的决策

| 项 | 结论 |
|---|---|
| 管线 | **方案 C**：先裁出该件的紧致裁片作为材质 / 造型参考，再大画布生成后缩小。用户判断「效果最好」。|
| 否决 | A 只做裁切包（不够用）；B 裁切 + 手工抠图当成品（不作主线）。|
| **硬要求（用户当场纠正）** | **要生成的是「空边框」，不是带技能图标的框。** 参考图里若含示意技能图标 / 红色斩击，必须先从参考里去掉，不能让模型把图标一起画出来。|
| 交接 | 执行方本会话图片通道只收文本、无法目视图像，纯像素启发式定位失败，用户叫停转交。|

### 0.2 本轮已核实的只读事实

| 项 | 结果 |
|---|---|
| 概念图 | `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536，PNG Color Type 2（RGB，无 alpha），3,333,141 bytes，SHA-256 `d0cf1c85…d01b278eb0`，与 §1.2 / §8.9 一致。|
| 版本库 | 分支 `feat/stage-select-talent-overlays`；工作区只有 `Locus/knowledge/` 文档改动 + 4 份未跟踪交接文档，**`Assets/` 无改动** → §6 的代码快照与当前一致（未逐条重跑）。|
| `_art_process/` | 由 `.git/info/exclude:24` 排除，本机可见、不保证跨机存在。|
| Editor | Edit Mode，活动场景 `Assets/Scenes/Battle.scene`（单场景），`dirty=false`，未播放、未编译。|
| 画布实测 | `HeroHUDRoot` 为 **960×1920 画布单位**，1080 宽屏下 `CanvasScaler.scaleFactor=1.125`（§1.2「基准 1080×1920」应以此为实测口径）。子件：`HudCard` 960×440、`HealthBar` 756×34、`UltPortraitButton` 160×160、`FrontItemBar` 293×96（`ItemSlot_0..3` 各 62×96）、`DefenseButton` 160×160、`LevelOrb` 60×60、`PassiveSkills` 340×139。|
| 概念图像素特征 | 唯一颜色 503,911 / 1,572,864 px（32%），块栅格检测 k=2 误差即 8.77 → **连续调渲染，不是带像素格的像素画**；但 UI 边缘是硬的（x=400 纵切：y90→91 差 360、y92-94 金边、y95-97 暗线、y98-124 红填充、y125-127 暗线、y128-133 金边、y143 已出现场景色）。|
| 有无底板 | **没有**。底栏 y1248–1440 平均亮度 103–109，画面中段约 130 → HUD 直接画在战场上，没有暗色承托或隔离带。|

### 0.3 定位失败的过程与结论（接手者不要重走）

用梯度投票做过圆检测，得到 5 个候选并逐一做径向剖面；**全部不成立**：

| 候选 | 裁切框 (x,y,w,h) | r=1.0r 处亮度 | 亮度峰值位置 | 角向色差 std |
|---|---|---|---|---|
| A | (65,1253,210,210) | 82（内侧 127）| — | — |
| B | (59,1157,86,86) | 74 | — | — |
| C | (39,1133,166,166) | 100 | — | — |
| D | (206,1084,108,108) | 89（内侧 143 更高）| 1.35r ≈ 54px | ~100 |
| E | (282,1190,108,108) | 71 | 0.6r ≈ 24px | 80–95 |

判据：真正的金属环应在某个半径出现亮度抬升，且**角向色差 std 很小**（均匀金属边约 20–40）。D、E 两条都不满足，说明命中的是战场里的圆形结构。用户另行指出 **D 与 E 是同种内容**（与「两个武装按钮分别在头像上方与右方」的布局句吻合），但这只说明语义，不修正像素坐标。

**教训**：这张 2:3 满幅概念图的 HUD 直接叠在繁杂战场上、没有底板，**不能**用彩色阈值 / 连通域 / 圆 Hough / ASCII 密度图把它分割出来；继续调阈值是浪费。必须走「人工确认坐标」或「人工裁切」，不要再用启发式猜。

### 0.4 本轮产出的文件（`Library/Locus/tmp/hud_crops/`，scratch、不入库、不保证留存）

| 文件 | 内容 |
|---|---|
| `grid_cells_bottomleft.png` | 左下操作簇 4×（x 0–512，y 1120–1500），32px 网格 + 列 A–P / 行 1–11 格标，A1 原点 (0,1120)。**交给用户指认坐标用的就是这张。** |
| `zoom_bottomleft_grid.png` | 左下操作簇 4×（x 0–440，y 1140–1500），32px 网格 + 坐标数字。|
| `overview_bottom_grid.png` | 底栏 2×（x 0–1024，y 1080–1536），64px 网格 + 坐标。|
| `cand_A.png` … `cand_E.png` | 5 个候选各 4×。**已判定作废，不要当参考用。** |
| `ref_candB_x3_nearest.png` | B 的 3× 最近邻 258×258。**已判定作废。** |

### 0.5 接手后的最短路径

1. **先拿到坐标**（唯一阻塞）。三条路，按可靠性排序：① 让用户看 `grid_cells_bottomleft.png` 报格号 / `x,y,w,h`；② 从用户手绘草图推：`Library/Locus/tmp/combat_hud_concept/user_layout_sketch.png`（540×1080，白底，墨线仅 1.85%，**干净线稿、圆在草图上可检测**），再按 x×1.896、y×1.422 映射回概念图并局部核对；③ 让用户直接裁一张图给出。
2. **裁切 → 转「环带-only」参考**：把环内图标与环外战场替换成中性灰，只保留环那一圈像素（或退一步只取一段弧），确保参考里**没有技能图标可学**——这是用户明确要求的「空边框」。
3. **更新提示词并重批**：在两参考职责段里点明「参考内部为示例内容，必须丢弃」，贴出中英全文等用户批准（草案见 §0.6）。
4. **单次生成**：参数不变 —— `gpt-image-2.6-sunburst` / `POST /v1/images/edits` / `size=1024x1024` / `n=1` / `quality=max` / `output_format=png` / `background=transparent` / **不传 `input_fidelity`**；候选目录 `_art_process/Authoring/combat_hud_p0/g1_armament_frame/` **尚未创建**。
5. **验收**：§10.7 全部照用，另加一条「**环的厚薄与弧度必须认得出自参考裁片**，退化成细线圈或厚饼即不合格」。

### 0.6 提示词改动草案（未审批，替换 §10.3–§10.6 的开头两段）

**中文新增段**：

```text
请参考提供的两张图，制作一张用于竖屏三国战场动作游戏的单独 UI 素材候选：一个影之武装槽的空心圆形外框。

参考图 1 是从参考图 2 中裁出的同一个武装按钮圆环特写，作为本件的第一依据：以它为准确认外圈的轮廓、环的厚薄和金属 / 墨笔材质。参考图 1 里原本画在圈内的技能图、红色斩击、数字或文字都是示例内容，必须在参考里就当它们不存在，不得复制、不得残留。参考图 2 是完整的战斗 HUD 概念图，只用它理解整套 HUD 的墨色笔刷、厚重金属、暖金边缘，以及这个环与战场并置时的对比关系。两张图里的人物、敌人、战场都不要复制。这个素材是独立武装槽边框，不是玩家头像框，也不是大招进度环，内部必须是空的。
```

**English 新增段**：

```text
Using the two supplied reference images, create one isolated UI asset candidate for a portrait Three Kingdoms battlefield action game: a hollow circular outer frame for one Shadow Armament slot.

Reference 1 is a tight crop of that single armament button ring taken from Reference 2. Use Reference 1 as the primary source of the ring's silhouette, its ring thickness, and its metallic and ink material. Any skill illustration, red slash, number, or text that was drawn inside that circle is example content only: treat it as absent, never reproduce it, and leave nothing of it in the result. Reference 2 is the complete combat HUD concept; use it only for the broader HUD's dark ink-brush texture, weighty metal, warm gold edging, and how this ring reads next to the battlefield. Do not copy the characters, enemies, or battlefield from either reference. This is an independent armament-slot border, not the player portrait frame and not the ultimate-charge ring, and its interior must stay empty.
```

其余段落（只画一个闭合圆环、中心与外围真透明、正方形 PNG 等）与 §10.3 / §10.5 相同；负面词沿用 §10.4 / §10.6。**§10.1 的「唯一参考 = 整屏概念图」已被方案 C 取代，必须重新获批。**

### 0.7 本轮写入边界

本轮唯一写入：`Library/Locus/tmp/hud_crops/` 下 9 个离屏预览 PNG（3 张带网格样张 + 5 个已作废候选 + 1 个已作废放大参考；scratch，未入库）与本交接文档。**未生成图片、未改 `Assets/`、未进 Play Mode、未导入任何素材**。

## 1. 目标与当前证据

### 1.1 目标

在不大搬迁现有战斗分区的前提下，让玩家随时看清生命、大招、两件可操作武装、饰品、暗源、经验与两类待选奖励；普通敌人和 Boss 的状态清楚可辨。统一为项目的高清像素化三国战场视觉语言，并为角色详情、波末换装、暗源消耗火焰以及既有 QTE / 教学保留结构。

**必须区分**：用户确认的规则、现有工程事实、本文建议，以及待确认事项。不能因为概念图画出来就当作已决定的玩法、正式数值或可交付贴图。

### 1.2 当前概念图与可用性

- 概念原图：`_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，实际为 **1024×1536、2:3、RGB 不透明**；SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。生成事实 / 参数见 `plan/combat-hud-equipment-selection-ui-handoff.md` §8.9。
- 用户现在明确确认该图是**当前战斗 HUD 的权威布局与 UI 画风参考**。这不意味着图中的每个按钮、图标、头像、数字或最终尺寸均已逐件签收，也不等于该整屏图可以直接裁切为透明生产素材。
- 图里 Boss 曹仁与名字、敌阵、各武装 / 饰品、宝箱、状态图标、生命、经验 / 资源数字都为概念示例，不自动成为正式内容。图中玩家生命 `120/80` 只是最大 120、当前 80 的排版例子；请以真实数据填充。
- 屏幕纵横比不同：概念为 **2:3**；最初希望的 1:2 草图与常见长屏需要单独评估；现有 `Assets/Scripts/Data/UIResolutionHelper.cs` 基准为 **1080×1920**，本次只读场景主 `CanvasScaler` 也显示该基准。三者不是同一个规格，不允许把概念图当作最终像素坐标或进行简单拉伸。
- `_art_process/` 当前被本机 `.git/info/exclude` 排除；概念图在本机存在且哈希已核对，但**不保证已在版本库或另一台机器存在**。跨机器交接前核对文件与哈希；缺失时请用户提供或按真实生成记录恢复，不得以相似图片冒充。参考图如离开当前机器或失效，也需重新核验。
- 尚缺当前版本中**武装 / 饰品持有及冷却、真实 Boss、不同屏幕、QTE 与面板叠加**的完整实机画面。本次未拍摄，不能以旧截图或生成画面冒充实机。

### 1.3 画风与参考职责

总体画风方向见 `design/art-style-guide.md`。用户现明确确立本 HUD 概念图是**当前战斗 HUD 的布局和 UI 画风权威**；图中每个示意图标、文案、数值和具体对象不自动成为正式内容，单件素材仍需各自验收。

总体项目画风以 `design/art-style-guide.md` 为约束；本 HUD 专属概念图现由用户明确指定为当前 HUD 的布局与 UI 画风权威。旧 `2026-09` 原始战斗界面图不再作为当前 HUD 主参考。此前所有独立 HUD 生成产物按用户 2026-11-28 决定全部弃用，只保留审计；不得称其为近邻样本或从中提取材质、轮廓。

## 2. 用户确认的范围与优先级

| 级别 | 范围与行为 |
|---|---|
| **P0：战斗核心** | 玩家生命、大招、两个武装位置、最多四个饰品位置、暗源、经验球和属性待选次数、独立装备奖励待选次数；普通敌人血量 / Buff；Boss 血量、右侧头像、状态与既有架势信息。可用的空武装 / 饰品槽要显示。|
| **P1：辅助和查看** | 暂停、防御、护盾包裹血条及数值、玩家临时增益（包括连击增益）；角色信息 / 装备详情面板，由升级球打开、打开时暂停，且入口醒目、面板显示层级和开发顺序提前；波末装备替换面板。角色面板与换装面板的相互先后未定。|
| **P2：情境** | 连击数、蓄力 / 攻击提示、QTE、教学和对话。P2 是新视觉工作优先级，**不允许 P0 工作破坏现有功能**。|
| **P3：事件 / 模式** | 击杀事件提示沿用既有架构；无尽模式分数仅在无尽模式常驻；路线相关信息仅在选择路线等对应情境显示。|

- 战斗常态**不显示**局内铜钱、复活次数、路线 / 节点、关卡 / 波次进度、内部圈数；这不等于删掉对应玩法、奖励或存档。
- **破防不增加 HUD 条或具体数值**，按既有方向通过枪的姿态表达；不要与须保留的 Boss 架势 / 眩晕信息混为一谈。
- 玩家生命从左向右填充，受伤时右端向左缩；数字为用户指定的**最大 / 当前**，例如 `120/80`。这是玩家血条口径，不应未经确认扩展成所有敌人或 Boss 数字格式。
- 武装是**可点击主动**，最多 2 个；饰品为**被动显示**，最多 4 个，**不显示倒计时**。属性不是饰品，不占饰品槽。
- 玩家头像兼大招按钮；升级球兼角色详情入口，不新增第二个入口。详情面板属于 P1，但 P0 布局须给该入口留出独立触达区域。
- 暗源独立于大招：独立图标、数量和充能进度。其“总资源进度还是下一份进度”等**具体语义未定**；先取得可信的《影之刃零》相关实机参考并经用户确认，不能凭单张无法辨识的图断言。
- 用户补充的暗源效果：**消耗暗源发动武装时，暗源风格的火焰飞向对应装备圈，环绕并点燃该圈**。详细分层 / 触发建议见 §8；不代表本轮生产帧动画。

## 3. 布局与信息架构

### 3.1 相对位置，而非像素定稿

1. **左上 / 顶部**：暂停在左上；Boss 信息在顶部，横向血槽、右侧头像、血槽下方状态，保留架势 / 眩晕信息，不能互压。
2. **中央**：留给敌人、攻击与战场；普通敌人的短时受击血条和有则显示的 Buff 不挤占其他目标或误绑到同一个血条开关。
3. **中下**：防御按钮维持大区域；P0 绕开现有操作和射线范围，P1 再做其视觉。
4. **左下**：头像 / 大招为视觉锚点；两个武装围绕头像附近，各自有清晰外轮廓和可操作面积。升级球邻近但需独立清楚，不和武装或大招误触；不要从概念图直接推定像素与间距。
5. **底部右侧**：饰品组在右侧、玩家生命条位于饰品下方 / 头像右侧；暗源和装备待选次数有独立归属。玩家临时增益属于 P1，预留位置但不改变 P0 / P1。

P0 最终布局应结合当前实机、目标设备安全区 / 长宽比和实际输入再定。**建议**先做可测的灰盒 / 线框，再确定视觉件最终尺寸及是否拉伸；灰盒制作、拍摄或实际接线均需另行授权。

### 3.2 元件职责和显示状态

| 区域 | 数据与行为 | 静态 / 动态分离 | 未决或工程注意 |
|---|---|---|---|
| 玩家生命 | 当前、动态上限；按 `最大/当前` 文本展示；左到右填充 | 外框、底槽、填充、文字分别控制 | 上限变化及血量为 0、超过范围的展示与现有数值系统对齐；P1 护盾独立叠层、数字和生命不混淆。|
| 大招头像 | 玩家头像是按钮；大招进度、可释放状态来自真实大招系统 | 头像图、固定外框、进度环、就绪效果分开 | 人物头像不固化进通用外框；就绪不能仅由贴图推断。|
| 影之武装 ×2 | 实际装备图标；空可用槽可见；可点击；冷却倒计时 | 底槽 / 外框、图标、冷却罩、倒计时、按下反馈、暗源火焰分别控制 | 不把冷却与输入锁、资源不足混为同一种原因；现有代码 / 天赋仍可能有 3 槽，见 §6。|
| 饰品 ×4 | 真实持有物件；被动展示、空可用槽可见 | 通用底槽 / 外框与每件物件图标分开 | 当前饰品池和图标在并行设计；未开放槽是否显示、样式和品质 / 等级是否常驻均待定，不做倒计时。|
| 暗源 | 当前资源数字及进度；独立于大招 | 图标、承托、进度承载与数字分离 | 连续资源的显示、是否取整、进度语义、起始位置未定；不得把概念值当配置。|
| 经验球 | 经验进度；只计**待选属性升级次数**；点击为 P1 角色面板入口 | 球体外框、进度层、计数角标、按钮范围分开 | 现有总计数混有装备和 V1 道具，须改数据接口；0 的显示方式与正在弹出的次数口径需确认。|
| 待选装备 | 仅计波末待选择的武装 / 饰品奖励次数，与经验球计数分开 | 识别图 / 角标底与数字分开 | 箱子飞到玩家入队后才是待选；是否展示当前正在弹的奖励、无候选跳过时如何变化需定义；小宝箱只是概念示意。|
| 普通敌人 | 受攻击时显示血条；有 Buff 时常显且不依赖血条显隐 | 血条显示根和状态显示根独立；图标 / 血量为数据 | 目前疾病 / 灼烧与血条根耦合，状态条是否改图标、显示何种负面状态待定，不改伤害机制。|
| Boss | 交战时顶部常驻血槽、右侧对应头像、下方状态；保护架势 / 眩晕 | 通用外框 / 底槽 / 血量、头像框 / 头像、状态承托分开 | 缺头像时如何显示、多个 Boss 并存、状态排布及血量文字口径均待定。|

### 3.3 状态变化与互斥

- **空、已装、冷却**由真实持有和计时决定；不可使用的原因可不同，具体区别表现待设计，不能把资源不足伪装成正在冷却。
- **大招就绪 / 未就绪**用真实能量和输入状态，不可由概念图 `85%` 或颜色决定；角色头像和进度环不应被合成一张不可替换的图。
- **普通敌人 Buff 与血条独立**：至少覆盖“有 Buff、没受到攻击”和“受击显示血条”的组合；疾病 / 灼烧状态具体以用户确认的展示方式为准。
- **Boss** 只在实际 Boss 场景显示对应信息；Poise / 眩晕阶段必须可见，不要用概念里的文字 `韧性 75%` 当作最终方案。
- **QTE / 教学 / 对话 / 暂停 / 奖励面板**仍遵循现有输入与层级机制；P0 不重新定义它们的交互。新 HUD 需要对这些情境预留空间并回归。

## 4. P1 面板与其他阶段的完整边界

### 4.1 角色信息 / 装备详情面板（P1）

- 入口为升级球；打开时暂停游戏内容，面板自身应能交互；关闭后不能解除别的系统仍持有的暂停 / 输入锁。沿用并核实现有 `GameplayPause`、暂停和输入门语义，不为新面板重写一套不兼容暂停。
- 内容是**实际角色属性、当前武装 / 饰品及其详情**；字段、分组、长描述、查看方式及关闭细节需要根据真实数据与用户讨论，不编造暴击、攻速等值或加入额外行为。
- 升级球入口的醒目程度、面板显示层级和开发顺序均按用户要求提高；具体视觉与波末换装面板先后未拍板。P0 静态件只预留可见独立入口与安全空间。

### 4.2 波末装备选择 / 满槽替换（P1）

保留既有用户规则：有空槽或已有同款时按对应规则直接装备 / 原槽替换；满槽异款时点击候选后列同类旧件，点击旧件立即替换；切换候选要重新执行新候选的规则；跳过是放弃**本次**装备奖励、保留旧件且无补偿。不能自行新增二次确认、重抽或把点击旧件改为看详情。详见 `plan/combat-hud-equipment-selection-ui-handoff.md` §2、§4 及 `design/gameplay-progression-loop.md`。

两块面板可以共享视觉语言和少量底框，但不是同一功能、布局或数据模型；P0 生成不包含整张面板。真实效果文本 / 品质 / 等级 / 冷却必须由内容线与实际行为对齐。

### 4.3 P2 / P3 与既有系统保护

QTE 翻面和指示器、教学手势与目标定位、对话、防御按住 / 松开、V1 道具、经验宝石飞行目标、无尽模式分数都需作为后续回归项；**不是本次要重做或生成的素材**。不靠新 HUD 遮挡、删除、伪造数据或改变其规则。

## 5. P0 功能模块清单（旧功能盘点，生产依 2026-11-28 功能组决策）

> **执行边界**：此表用于盘点功能与动态／静态职责；原 V1 产物全部弃用。静态模块应按功能共创底／承托和边框；本表保留的旧组件描述不得解释为通用框件生成清单。

下列是**功能层清单**，不是已经定稿的生产贴图列表。最终功能模块需要先结合权威 HUD 图与屏幕目标尺寸审阅；批次可以把一个模块内相近尺寸的完整组件放在同一张候选图中，若头像小件与长血条争抢像素预算则拆为关联子批。尺寸、边框宽度、格位、候选数量均待具体分批方案确认。

| ID | 功能模块（盘点） | 同功能静态视觉需共同设计 | 运行时独立层／边界 |
|---|---|---|---|
| P0-A | **主动技能槽模块 ×2** | 同一功能模块中共同设计槽底／承托、边框与组装效果；槽母版候选数量待组图方案定 | 具体技能内容图、冷却、倒计时、按压态和暗源特效可替换；旧 G1／V1 圆环不复用。|
| P0-B | **防御／暂停控制模块（首批范围待确认）** | 分别依据防御、暂停各自的控制功能设计所需承托、边缘和符号；二者几何可单独成批 | 长按防御、暂停、静音／禁用状态仍按真实工程行为处理，不改变交互。|
| P0-C | **玩家头像／大招功能模块** | 头像承载、外边缘及进度环关系按一套功能组件共同设计；最后验证头像和动态环可替换 | 不固定武将肖像、百分比和就绪火光；不复用旧 G2 圆框。|
| P0-D | **经验球／详情入口功能模块** | 球体主体与承托／边缘关系按独立功能设计；与头像／大招组件做同板风格比较但不强行共用外框 | 不烘 `EXP`、百分比或待选数字；不复用旧 V1 经验球框。|
| P0-E | **玩家生命功能模块** | 血槽底／承托、边缘端部与可扩展结构按生命功能共同设计，单独核对横向像素预算 | 生命填充和 `最大/当前` 文本由运行时提供；不复用旧 V1 长条。|
| P0-F | **饰品槽功能模块** | 槽底／承托与边缘按完整槽位设计，复用规则以新方案确定；不沿用旧 V1 饰品框 | 不嵌具体饰品物件、品质、等级或冷却。|
| P0-G | **暗源资源功能模块** | 暗源识别图形及其所需承托／边缘作为一套功能构图共同设计；若需要刻画完整和下一份进度，进度底轨另由语义与程序需求定 | 不复用 G5 v1；数字、进度和消耗动画分层，暗源进度语义未定。|
| P0-H | **装备奖励待选功能模块** | 装备识别主体与其必要的静态承托／数量角标底作为一套奖励入口构图共同设计；可视读性和与经验入口的区分先在组图验证 | 奖励数量仍由 TMP；不沿用旧宝箱占位图的画风，也不直接假定宝箱是最终类别符号。|
| P0-I | **Boss 信息功能模块** | Boss 头像承托／边缘与血槽底／边缘按信息模块一起设计；各件像素比例和长条预算单独核算 | 不嵌具体肖像、名字、数值、血量和 Poise 填充；不复用旧 V1 Boss 框件。|
| P0-J | **普通敌人血条／状态功能模块** | 新美术方案按权威 HUD 概念图核查并按功能组重设计；状态与血条应视实际屏幕关系共同评估，可按像素预算拆批。 | 不更改疾病／灼烧机制，不擅自决定图标替换程序条；旧 V1 边框弃用。|
| P0-K | **动态数字／遮罩／进度与状态数据显示** | 默认通过 TMP、Image.fill 或既有运行时对象表达；若权威图中存在需重做的固定符号，先归入对应功能模块讨论 | 不由生成图虚构数值、持续时间、冷却、填充或状态机制；不拦射线。|

**范围说明**：防御／暂停虽各有控制功能，旧 HUD 独立产物同样不再采纳；它们是否放入首批视觉组图待用户确认。天赋页、波末完整换装面板和 QTE 专页不因“所有 HUD 静态标记”自动纳入。

## 6. 工程真源与实现差异（只读快照，不是改动指令）

本次只读核查时 Editor 为 Edit Mode，活动 `Assets/Scenes/Battle.scene`、`dirty=false`。场景英雄 HUD 为 `Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot`；`BattleHUD` 优先使用场景引用，`Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab` 仍有 QTE 和皮肤关联。实际动手前重新检查 Prefab 来源、实例 overrides、现有未保存工作和资产引用，不应假设只改 Prefab 就覆盖场景实例，也不应通过保存操作冲掉并行工作。

| 关注点 | 已核实的现状与缺口 |
|---|---|
| 生命 | `Assets/Scripts/UI/HeroHUD.cs` 当前双半条向中心收缩，文本是当前 / 最大且仅在对象已激活时刷新；`Assets/Scripts/UI/BattleHUD.cs` 部分初始化 / 护盾路径使用 `heroConfig.maxHealth`。用户要单向及最大 / 当前，动态上限需核对真实数据链。|
| 武装与教学 | `Assets/Scripts/Core/ActiveSkillInventory.cs` 有 `SkillEntry.id`、定义、当前冷却；`Assets/Scripts/UI/FrontItemBar.cs` 映射条目与 UI、负责技能槽屏幕坐标、QTE 锁和 V1 分支。`Assets/Scripts/UI/BuffIcon.cs` 控制图标射线、冷却及倒计时；仅放大外框不保证触控范围跟随。|
| 槽位冲突 | 现行武装基础 2 + 天赋“巧思”1，饰品基础 2 +“博学”1，用户当前方向为武装最多 2 / 饰品最多 4。必须协调内容 / 天赋 / 已有存档与实际 HUD；不能通过截断 UI 把已持有第三件武装悄悄藏起来。|
| 饰品 | `Assets/Scripts/UI/PassiveSkillRow.cs` 根据持有升级分类显示图标，并隐藏未使用槽；这与用户要求可用空槽可见不同。不能把所有非主动升级或属性都误标为饰品。|
| 计数 | `Assets/Scripts/Core/UpgradeChoiceManager.cs` 的 `PendingChoiceCount` 把属性、装备、V1 道具及当前选择混合；`HeroHUD` 当前直接读取它。`PendingLevelUps` 仅暴露排队值，当前展示的类型 / 已出队过程另有状态；分两类统计应按生命周期明确定义，不可直接把总数拆成两个猜测值。|
| 暗源 | `Assets/Scripts/UI/ShadowSourceBar.cs` 运行时创建横条，`PlayerState` 是连续浮点值并有不带来源的 `OnShadowSourceChanged`。`ActiveSkillRunner.TryActivate` 成功执行后在费用 > 0 时调用 `TrySpendShadowSource`，但当前不读取扣费返回值、也不向 UI 发带武装身份的扣费成功事件。|
| 费用现状 | 本次通过 Editor 的 `AssetDatabase.FindAssets("t:ActiveSkillDefinition")` 只读查到 **12 个**定义资产：`Assets/ScriptableObjects/ActiveSkills/` 下 10 个基础定义，及 `Assets/ScriptableObjects/Equipment/TestVariants/` 下 2 个测试变体；它们 `shadowCostLevels` 均为空，`GetShadowCost` 因此返回 0。此次快照不代表之后新增资产或最终内容配置。|
| 普通敌人 | `Assets/Scripts/UI/EnemyHealthBar.cs` 的加攻标记与血条根平级；疾病 / 灼烧在血条根下且 `hasDot` 可保持根显示。应设计独立可见性，不改变状态逻辑；死亡、对象池 / 重用及位置跟随需一并检查。|
| Boss | `Assets/Scripts/UI/BossHealthUI.cs` 与 `Assets/Prefabs/UI/BossHealthBar.prefab` 提供血、Poise、疾病 / 灼烧及名字，现无头像字段；`BattleHUD` 存在最多多条 Boss 血条的配置能力。多 Boss 目标展示仍未定，不能擅自退化。|
| 绘制层级 | `HeroHUD` 会启用前景 Canvas；`ShadowSourceBar` 有运行时建立 Canvas / 重新挂接，且不同 CanvasScaler 匹配可能不同。最终布局须检查排序、遮罩、射线及不同分辨率，不能只移动某张图。|

后续如获工程实施授权：资源配置应使用 Inspector 可追踪的引用，遵循 `design/anti-ghost-reference.md`，避免新增 `Resources.Load`、通过字符串猜配置 / 找槽等幽灵引用。与内容线协调 `UpgradeChoiceManager`、技能定义、奖励 Prefab、槽位天赋及存档等共享文件，先检查对方未提交修改。

## 7. HUD 后续实施边界（当前用户决定优先）

1. **方案核定**：逐件审阅概念与本表，决定需要生成的造型及缺失参考；真实界面 / 目标分辨率 / 安全区 / 命中区域须取证。2:3 示例不当作 1:2 定稿。
2. **画布和分层灰盒**：用户允许时在真实 HUD 语境确认大小、内容极值与点击安全；确认 P0 / P1 叠层和 QTE 保护；之后确定素材最终尺寸、各自锚点、填充方向和是否 9-slice。
3. **静态视觉件**：按功能模块分组，共同设计该功能必要的底／承托、边缘和固定标记；不再先做跨功能通用纯框。具体每组范围、像素预算、参考和完整提示词仍须单独审批。
4. **数据 / 行为对接**：用户另行授权后，协调内容线提供可靠武装 / 饰品身份、当前槽位容量、分类型待选数与真实资源、Boss 肖像和事件；解决现状差异并保护 V1 / QTE / 教学 / 防御。
5. **角色面板及波末替换（P1）**分别讨论 / 制作，遵守其各自语义。P0 视觉稿不自动授权这两套面板。
6. **帧动画独立生产**：按 §8 先定参考、造型、轨迹和时序并获批，再做飞行火焰 / 环绕点燃；不以静态图推断帧数或时长。此步骤先后与 P0 工程交付是否捆绑尚待用户决定。

## 8. 暗源消费 → 对应武装圈：表现与事件契约

### 8.1 用户提出的表现

当玩家**消耗暗源发动武装**时，一团暗源风格火焰飞向**对应的**武装圈，环绕并点燃该圈。它表达资源转化与武装发动，不是独立的火元素技能，不替代真实暗源数字或冷却反馈。

### 8.2 触发与目标（建议，需在工程方案审阅时确认）

- 建议以**武装确实发动且实际成功扣除非零暗源**作为触发，而不是仅按下按钮。冷却拦截、输入限制、资源不足、发动失败、费用为零或扣费未成功都不应伪造“已消费”。
- 现状只有 `OnShadowSourceChanged`，获取和扣费都触发，事件不携带原因 / 目标；仅订阅它不能区分武装消费。`ActiveSkillRunner` 现在忽略 `TrySpendShadowSource` 返回值，因此**不能宣称已有可靠成功扣费事件**。
- 后续接缝需明确携带本次实际消费量、武装条目身份 / 具体槽引用，并从当前有效槽映射到目标。现有 `SkillEntry.id` 和 `FrontItemBar` 映射可作为调查线索；不要靠显示列表下标或字符串名字临时猜。验证换装、槽刷新和两个武装时仍落在正确圈。
- 建议从暗源 UI 附近出发，使玩家理解资源流向；**精确起点、轨迹、是否追踪移动目标**尚待确认。实际数值更新以扣费结果为准，不等动画完成才虚构扣费；播放先后和资源反馈如何协调另行拍板。

### 8.3 动画资产 / 运行层

1. **起点 / 飞行层**：火焰本体及可能的尾迹独立于槽框，支持透明与统一锚点；不烘焙进暗源图标或武装图标。
2. **环绕层**：围绕目标圈表现；与圈、图标、冷却罩、倒计时使用可独立调序的层，始终保证图标和冷却可读。
3. **点燃反馈层**：短时点亮 / 火焰层单独控制，结束后回到实际可用 / 冷却状态；点燃不证明冷却已结束。
4. **数据层**：暗源数值 / 进度和武装冷却独立由真实状态更新；非交互火焰与装饰不接收射线。

**尚未确定**：颜色和火焰具体画法、飞行轨迹 / 时长 / 帧率 / 帧数、单次花多点是一团还是多团、同帧连续释放、暂停 / QTE / 切换场景 / 装备替换时取消或续播、点燃持续时间和层级细节。本轮不擅自定值。现有 `GameplayPause` 区分世界表现冻结与 UI 继续；该 HUD 效果在这些情境该归类为哪一种，需根据用户选择设计，不可笼统假定。

## 9. P0 素材生成批次与审批闸门（历史规划；勿当作当前待执行清单）

> **状态更新｜2026-11-28 用户决定**：G0 专属 HUD 概念图仍为当前权威布局／UI 画风参考；此前生成的 G1、G2–G4、G5 v1 及四家族候选板全部不采纳，保留审计但不复用。后续不再按“通用边框全集”生产；静态视觉改按功能模块组合底／承托与边框。单张全套图可用于概览，但生产质量尚未证明；当前建议按功能与像素预算分批，逐批路线与首批待审稿见 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md` §3.2–§3.3。

| 批次 | 产物／目的 | 当前状态与边界 |
|---|---|---|
| G0 | 专属 HUD 整屏概念图 | **保留为当前权威布局与 UI 画风参考**；图内各单件仍未逐一签收。|
| 旧 G1 | 武装通用空圆环外框 | 历史上曾验收；按用户最新决定**不采纳、不复用**，仅保留审计。|
| 旧 G2–G4 | 六件静态边框组图 | 历史上曾通过；按用户最新决定**不采纳、不复用**，不得作为新轮廓/风格参考。|
| 旧 G5／四家族板 | 暗源图标与剩余状态／奖励候选 | **不采纳、不复用**；保留失败记录。|
| 新功能组图 | 主动技能、资源、装备／奖励、生命／Boss、战斗状态等完整功能模块 | 当前提案见 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md` §3.2–§3.3；范围与画幅仍逐批确认。每个模块按自身功能组合必要底／承托与边框；B01 仅备好待审 prompt，不是生图授权。|
| G6（后续独立） | 暗源火焰飞行／环绕点燃动画 | 尚未制作；仍需明确动作参考、拆层、时序／中断规则与完整审批。|

批次是**建议的可追踪工作分组，不构成已审批的连续生产、最终排序或每组必生一图**。每次生图前重新列实际中英文本、输入参考、模型、尺寸、背景、数量及验收，获得明确批准；提示词或关键参数变更需要重新批准。不得自动重试、换模型 / 参数、生产其他版本、导入 Unity 或在失败后自动调用去背服务。

## 10. G1 首件：武装通用圆环外框——历史审批稿（已弃用，仅审计，不可重发）

> G1 当时生成后曾获用户验收，但用户 2026-11-28 已明确弃用全部旧独立 HUD 产物；下方内容只用于追溯，不是当前待执行提示词、素材复用依据或生图许可。实际请求和参考图见 `_art_process/Authoring/combat_hud_p0/g1_armament_frame/g1_armament_frame_v1.request.json`。当前 HUD 整体布局／画风权威仍是专属概念图；本节任何旧参数均不自动适用于新任务。

### 10.1 生成目标与参考职责

**目标**：单独生成 1 张可供后续技术规整的“空心武装槽通用外框”视觉候选。它只负责两个可点击武装各自的外边框；不是头像 / 大招环、不是带技能内容的按钮、不是暗源飞行动画，也不是已经导入游戏的最终 Sprite。

- **下方是生成前的旧提案，不是实际输入记录**：当时曾拟仅用 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`；之后用户改选紧致裁片方案，G1 实际请求使用的是环带中性灰裁片与两个武装槽内芯遮罩后的 HUD 概念图。准确输入及 SHA 以 `_art_process/Authoring/combat_hud_p0/g1_armament_frame/g1_armament_frame_v1.request.json` 为准；不得把这个已完成的历史提案复制为新请求。
- 本项目总体视觉约束以 `design/art-style-guide.md` 的文字为准。若要新增其他参考图、将概念裁成新参考、修改提示词或参数，**先向用户展示真实变更并重获批准**；不能把历史战场截图当作当前实机。
- 图片可能仍不精确或无法原生透明；输出只作为候选，需要验证后人工 / 程序化规整，不能承诺模型一定遵守几何或透明要求。

### 10.2 G1 历史请求参数（不可复用）

> 以下只供复盘 2026-11-27 已完成的 G1 请求；实际值以 `.request.json` 为准，不构成新任务建议或生成授权。

| 参数 | 当时的审批提案（历史） |
|---|---|
| 模型 / 方式 | 提议 `gpt-image-2.6-sunburst`，`POST /v1/images/edits`，`image[]` 只附参考 1。该模型和路由仅在本机 2026-11-26 概念图请求中用过；单件 / 透明支持不得假定。|
| 尺寸 / 数量 | `size=1024x1024`，`n=1`。这是**候选生成画布**，不是最终游戏显示尺寸或最终导入尺寸；本次该路由与画布组合是否可用未验证，若不支持就停止报告。|
| 质量 / 输出 | `quality=max`、`output_format=png`。拟不传 `input_fidelity`；多参考图配 `high` 过去发生 502，不能推断单图一定失败，也不要擅自换参数重试。|
| 背景 | 拟请求 `background=transparent`，要求中心镂空和主体外围为真实透明；该路由是否返回原生透明**未验证**。若接口不支持或回 RGB / 棋盘像素，报告失败或候选不合格，不自动改背景或外送去背。|
| 提交 | 中文版本供用户审阅；实际请求使用**英文正向 + 英文负面约束**合并为一次 prompt，不新增未经验证的独立负面字段。先确认凭据和实际路由可用；不写入 / 打印密钥。|
| 候选路径建议 | 待实际批准后，新建不覆盖旧内容的 `_art_process/Authoring/combat_hud_p0/g1_armament_frame/`；记录原始 PNG、实际提示词、输入哈希、请求参数、尺寸、Alpha 统计、状态及模型返回的非敏感信息。该路径当前只是建议，不代表目录已建或素材已生成。|

**历史审批文本，仅用于复盘 G1**。G1 已完成；不要复制或重新发送以下内容作为新生成请求。

### 10.3 中文正向词（G1 历史审批稿）

```text
请参考提供的战斗 HUD 概念图，制作一张用于竖屏三国战场动作游戏的单独 UI 素材候选：一个影之武装槽的空心圆形外框。

参考图仅用于理解左下方玩家头像上方那个武装按钮的外圈材质，以及整套 HUD 的墨色笔刷、厚重金属、暖金边缘、高清像素化三国战争气质。不要复制画面中的人物、敌人、战场、红色斩击技能图案、任何数字或文字。这个素材是独立武装槽边框，不是玩家头像框，也不是大招进度环。

只画一个正面朝向观察者、居中的闭合圆形外框。采用清晰且稳定的圆形轮廓、厚重但克制的金属边缘、少量有方向感的暗色墨笔纹理；局部高光帮助与战场区分，但不要让装饰影响轮廓。缩小到手机游戏按钮大小时，圈形和明暗分层仍然清晰。外框保持规整，使两个武装槽能够复用同一个母版，并可在其内侧独立放置任意技能图标和冷却显示，在其外侧叠加另做的环绕火焰。

画布中只有这一件外框，居中并四周留透明余量。外框的圆形中心必须是真实透明镂空，外框之外也必须是真实透明；不要画底板或按钮内面。请输出正方形 PNG，透明背景，不带文字、数字、标注或多件拼版。图片是候选素材，不要包含 Unity 编辑器界面或游戏画面。
```

### 10.4 中文负面词（G1 历史审批稿）

```text
不要人物头像、技能图标、武器、红色斩击、火焰、能量光环、冷却遮罩、倒计时、百分比、名称、文字、品质 / 等级标记或任何功能标识。不要内衬底板、中心色块、不透明中心、投影地面、背景、边框外底色、假透明棋盘格或白色 / 彩色光晕。不要多个按钮、不同方案拼图、透视倾斜、强烈不对称装饰、切断画布边缘、夸张外伸尖刺、手机模型、水印、科幻霓虹、仙侠、软萌塑料质感、照片写实或无意义的碎像素噪点。
```

### 10.5 Full English positive prompt (approval draft)

```text
Using the supplied combat HUD concept image as a visual reference, create one isolated UI asset candidate for a portrait Three Kingdoms battlefield action game: a hollow circular outer frame for one Shadow Armament slot.

Use the reference only for the material language of the armament button ring above the player portrait at the lower left, and for the broader HUD's dark ink-brush texture, weighty metal, warm gold edging, and high-definition pixel-art Three Kingdoms war atmosphere. Do not copy the characters, enemies, battlefield, red slashing skill illustration, numbers, or text. This is an independent armament-slot border, not the player portrait frame and not the ultimate-charge ring.

Depict exactly one closed circular outer frame, centered and facing the viewer straight on. Give it a clear, stable circular silhouette, substantial but restrained metallic edging, and a small amount of directional dark ink-brush texture. Local highlights may separate the border from the battlefield, but ornament must not obscure the silhouette. The ring and its light-dark separation must remain readable when reduced to the size of a mobile game button. Keep the border regular enough that the same master can be reused for both armament slots; any skill icon and cooldown display will be added independently inside it, and a separately produced flame may later orbit outside it.

The canvas contains only this one frame, centered with transparent padding on all sides. The circular center must be genuinely transparent and hollow, and the entire area outside the frame must also be genuinely transparent; do not draw a backing plate or button face. Output a square PNG on a transparent background with no writing, numbers, annotations, or multi-item layout. This is an asset candidate, not a Unity Editor screenshot or a game scene.
```

### 10.6 Full English negative constraints (approval draft)

```text
No character portrait, skill icon, weapon, red slash, flame, energy halo, cooldown overlay, countdown, percentage, name, lettering, quality or level marker, or other functional symbol. No inner backing plate, colored center, opaque center, ground shadow, background, colored matte outside the frame, painted checkerboard transparency, or white/colored fringe. No multiple buttons, alternate concepts in one image, tilted perspective, strongly asymmetric ornaments, clipped canvas edges, exaggerated outward spikes, phone mockup, watermark, sci-fi neon, xianxia motifs, cute plastic styling, photorealism, or meaningless scattered pixel noise.
```

### 10.7 首件验收

- **内容**：仅一件闭合圆环；形状稳定、中心为空；无角色 / 斩击 / 文字 / 冷却 / 火焰；不能把“没有按钮底”误判为遗失武装图标，图标本来就独立。
- **技术**：PNG 可解码、实际尺寸与批准一致；读取真实 alpha，分别核查**外周、四角、圆心镂空**以及环本身的非透明像素；记录 alpha 范围和透明 / 半透明比例。RGB、只有四角透明但中心不透明、把棋盘格画入像素、全透明或整图一个色块均不能当透明外框通过。
- **视觉**：深浅底、实际手机缩小尺寸、与概念图并排核查；环的亮暗、金属和墨笔清楚，无彩边、污边、底色、被截断的装饰。再由用户审阅造型；机器通过不等于美术通过。
- **可用性边界**：这只是视觉候选。实际最终尺寸、锚点、图标遮罩、点击热区、与大招 / 升级球的间距和动画轨迹，必须在布局 / 工程验证后决定；不要自行导入。

## 11. 资产交付与 Unity 接线约束（未来获授权时）

1. **文件类别分开**：保存原始生成候选、实际提示词和参数 / 哈希；单独保存人工或程序规整后的候选与预览；只有用户验收且授权后才进入正式 Unity 资源目录。不要覆盖原图、旧候选或他人文件。
2. **透明与几何**：每件按职责核查画布、内容包围盒、透明边缘 / 空心、对称性、拉伸区域、像素风采样；条形件按目标长度实测两端与中段，不以概念整图裁出的一条作为默认成品。
3. **引用与拆层**：外框 / 底槽 / 填充 / 图标 / 数字 / 状态 / FX 分别可控；不得为方便把当前头像、技能图标或例子数字烘焙到通用框。纹理导入的 filter、压缩、PPU、9-slice border 等以对应目标和实测为准，旧方案具体数值不自动沿用。
4. **交互**：实际点击区域独立于装饰、数值与 FX 的射线；UI 不能抢到攻击手势或相邻按钮，装饰 / 血条 / 状态不拦输入。武装圈、头像和升级球在窄屏需分别验证。
5. **修改安全**：检查场景实例、Prefab 来源、所有引用 / overrides 与用户未保存内容；用 Unity API 修改结构化资产，保留 GUID 和 Inspector 引用；避免 `Save All` 覆盖其他对话修改。Prefab、Scene 与多 Canvas 的实际保存目标在实施授权后单独核对。
6. **交接证据**：记录目标场景和对象、真实数据来源、输入区域、实际尺寸与对齐、截图的状态和日期、构建 / 运行验证范围及未覆盖项；不要以设计稿或历史截图冒充验证。

## 12. 后续验收矩阵（不表示本轮已验证）

### 12.1 P0 视觉 / 数据

- 玩家生命以真实最大 / 当前、左到右填充；测满血、失血、上限变化和生命归零；护盾属 P1，但不应遮住 P0 文本。
- 两武装均验证空可用槽、持有、就绪、冷却、连续点击及交换对应关系；尝试释放时，被拦截或发动失败不能错误扣费 / 开始冷却，成功与否按真实规则核对。正常冷却流逝和其他暗源获取属于各自独立的数据变化。饰品覆盖 0、部分、达到**实际获批上限**的状态，无冷却数字；未开放槽按最终确认样式展示。
- 经验进度及待选属性次数、装备待选次数独立；覆盖入队、正在选择、选择完成、连续选择、跳过、无候选、V1 道具并存与波末切换。**先确认显示是否计入当前弹窗**，再判定数值，不能把错误假设写成通过条件。
- 普通敌人：无状态 / 受击 / 有 Buff 但未受击 / Buff 与受击重叠 / 状态结束 / 敌人死亡及复用；分别确认血条和 Buff 显隐。疾病 / 灼烧具体显示方式依用户决定。
- Boss：真实身份、血量、头像、状态、Poise / 眩晕、死亡 / 切场景；多 Boss 若游戏可发生，按用户确认后的策略测；不得以单张曹仁概念图代替实际资产验证。
- 暗源：资源值随真实增减变化；**待火焰动效获批并实施后**，验证费用 > 0 且成功扣费时动画目标正确，失败、费用 0、冷却 / 输入拦截不误播。当前所有已查定义为空费用，真正正费用案例须待内容配置或授权隔离测试，不能伪称已测。

### 12.2 输入、叠层与兼容

- 在实际目标设备 / 常见长宽比、安全区和字体缩放下检查 HUD 不裁切、文字可读、战斗主体未被遮挡；重点测试两武装、头像、大招和升级球各自命中范围，以及误触 / 敌人攻击 / 防御手势竞争。
- 测 QTE 翻面与判定区、教学技能指向、对话输入、暂停恢复、角色面板 / 奖励面板优先级、V1 道具和无尽分数；不以 P2 / P3 顺延为由允许回归。
- 分别验证运行时 Canvas 的缩放和排序、mask、fill、raycast、图像缺失与场景切换；确认退出 / 重新进入不残留视觉或引用。具体缺图兜底方式需按数据规则另议。
- 游戏运行或截图需用户另行授权，保护存档和场景；自动 / 脚本结果应和真实画面分开说明，最终由用户实际操作验收点击手感和美术观感。

## 13. 未决项与责任接口

| 决策 / 信息 | 影响 | 责任与状态 |
|---|---|---|
| G1 圆环首件是否按 §10 生成 | 后续材质语言 / 首次付费请求 | **待用户明确批准**；仅文档不构成批准。|
| 1:2 等长屏与真实目标设备 / 安全区、最终按钮热区 | 位置、缩放、误触 | 缺当前实机 / 设备取证；不从 2:3 概念图硬算。|
| 暗源总进度 / 下一份进度与可靠参考 | 进度形态、静态素材和数据映射 | **用户先看可靠参考再定**；当前候选不能证明其所示是暗源。|
| 火焰时长、帧数、轨迹、多点、连续触发、暂停 / 中断 | 动画生成和播放器行为 | 已确认方向，细节待用户决策；先只预留层。|
| 现行 3 / 3 与目标 2 / 4、天赋 / 存档 | 是否能展示 / 保留全部已装备内容 | 内容线 + 用户；不得静默截断或清除持有。|
| 两类待选计数包含当前弹窗吗、0 显示、无候选 | 队列生命周期与数字 | UI + 核心线讨论并提用户确认。|
| 未开放 vs 可用空槽、装备品质 / 等级常显 | 视觉状态与数量 | 用户确认；可用空槽本身必须可见。|
| Boss 头像来源 / 缺失、多 Boss 与架势摆位 | 数据和布局 | 内容 / 美术线 + 用户；保留现有多 Boss 支持风险。|
| 敌人疾病 / 灼烧等状态形式与图标清单 | 独立显隐及素材数量 | 只确认 Buff 显示与血条独立；具体负面状态待用户确认。|
| 角色面板字段与 P1 两面板先后 | 面板方案与接口 | 用户 / 内容线；不能以伪造属性填充。|
| 武装 / 饰品的正式图标与跨线材料风格 | HUD 数据与具体视觉 | `plan/general-accessory-icon-object-concepts-handoff-20261126.md` 等并行线；本图不等于该线全套定稿。|

## 14. 新对话接手检查表

1. 先读本文件，再按需读 `plan/combat-hud-equipment-selection-ui-handoff.md` §2、§4、§8.9、`design/art-style-guide.md`、`memory/user-preference.md` 及对应内容线交接；旧 `plan/combat-ui-reference-image-generation-plan-20261030.md` 的旧槽数、方向、铜钱、白边像素和批次不是本轮新需求。
2. 查看 Git 未提交状态、文档 / 图片是否存在和 SHA-256、编辑器真实场景与 dirty 状态，保留并行内容；不要清理 `_art_process/` 或覆盖别人的工作。缺当前实机图要明说。
3. 将 **G1 完整中英提示词和负面词、参考 1、参数、目标 / 验收**展示给用户审阅。除非用户已对完全一致的方案明确批准并要求生成，否则等待批准。若实际模型、尺寸、透明、参考、文本或数量变化，要重新审批；不得自动重试或扩大到 G2 以后。
4. 若仅讨论 / 修订本方案，只改获授权的文档，不擅自生成、改工程或进入 Play。若用户之后要求部署 / 测试，再检查依赖、现态和授权，并单独报告实际结果。

## 15. G2–G5 其他静态件：历史逐件中英文生成草稿（已弃用，仅审计）

### 15.1 使用方法与统一条件

本节让下一对话有完整、可审阅的逐件初稿，**并非要求一次生成九件，也非对具体形状的最终批准**。先看 G1，后续由用户选择某一件；每次只提交当次批准的那一件。若样式、尺寸、参考、先后顺序或内容改变，需更新完整方案并重新审批。

**一件图的完整提示词构造**（无需模型自行补句）：中文 = §15.2 中文公共正向 + 该件中文正向；中文负面 = §15.3 中文公共负面 + 该件中文负面；英文同理用 §15.2 / §15.3 的英文和该件英文。发起前应将**拼接后的全文**、参考图、参数和验收点一起展示，等待明确批准；不是只给用户看“套公共模板”。实际请求拟用英文正向 + 英文负面合并为一次 prompt。

- **拟用参考**：优先仅附 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`；只参考该件附近的相应视觉风格与整套墨笔 / 金属语言，不复制概念中的真实人物、示例图标或数字。若 G1 后用户确实认可新武装圈，可提议增加 G1 原图作为同族材质参考，**但新增参考及其职责必须另行审批**；没有实际文件时不得假设它存在。
- **拟议参数**：与 §10 同样建议 `gpt-image-2.6-sunburst` 的 `edits`、`quality=max`、`output_format=png`、`background=transparent`、`n=1`、不传 `input_fidelity`；每件候选画布暂以 `1024x1024` 为审阅提案，横向细条可能需要另议画布。**单件透明和该尺寸对本路由未验证**；实际画布、透明能力和模型应重新核实并单件批准。不能用生成画布尺寸直接当游戏里最终尺寸。
- **统一验收**：逐件验证 PNG、尺寸、alpha 及非空主体；指定镂空件还需验证中央透明；浅 / 深底、手机缩小后的人眼可读性，检查无棋盘底、脏边或溢出画布；图中文字 / 数字 / 身份不能被烧录。条形框还要验两端和中段能否规整、延展，细节见各件。透明不合格就报告，未经授权不换服务自动去背。
- **目录**：候选、实际提示词 / 请求、参考哈希与结果记录拟分别放在 `_art_process/Authoring/combat_hud_p0/` 下相应的单件子目录；目录目前未创建，且 `_art_process/` 本机被排除，不保证跨设备共享。最终进 `Assets/` 需要另行授权与目标路径确认。

### 15.2 公共正向词

**中文**：

```text
参考提供的战斗 HUD 概念图，为竖屏三国战场动作游戏绘制一件独立的 UI 素材候选。参考图仅用于理解本套界面的墨色笔刷、厚重金属边缘、暖色金属点缀和高清像素化战争气质，不复制整屏布局、人物、敌人、战场或任何示例数字、文字与图标。素材需正面朝向观察者，轮廓清楚，细节克制，缩小到手机游戏内仍可读；色彩和材质服务功能，不堆成厚重大面板。画布只有本次指定的一件素材，居中并留出透明边距，真实透明背景，输出正方形 PNG。请遵守以下这一件的专属要求：
```

**English**:

```text
Using the supplied combat HUD concept image as a visual reference, create one isolated UI asset candidate for a portrait Three Kingdoms battlefield action game. Use the reference only for this interface family's dark ink-brush texture, weighty metal edging, warm metal accents, and high-definition pixel-art war atmosphere. Do not copy the complete screen layout, characters, enemies, battlefield, or any example numbers, text, or icons. The asset faces the viewer straight on, with a clear silhouette and restrained detail that remains readable at mobile game size; material and color support its function instead of becoming a bulky panel. The canvas contains only the one specified item, centered with transparent padding and a genuinely transparent background, output as a square PNG. Follow the specific requirements for this item below:
```

### 15.3 公共负面词

**中文**：

```text
不要人物、战场、手机外壳、Unity 编辑器、完整 HUD、文字、数字、标注、水印、多件拼版、投影地面、不透明背景或画入像素的棋盘格。不要透视倾斜、主体被画布截断、白边 / 彩色光晕、科幻霓虹、仙侠、软萌塑料风、照片写实或无意义碎像素。额外禁止：
```

**English**:

```text
No characters, battlefield, phone mockup, Unity Editor, complete HUD, lettering, numbers, annotations, watermark, multi-item sheet, ground shadow, opaque background, or checkerboard painted into the pixels. No tilted perspective, object clipped by the canvas, white/colored fringe, sci-fi neon, xianxia motifs, cute plastic style, photorealism, or meaningless scattered pixel noise. Additional exclusions:
```

### 15.4 G2-A 玩家头像 / 大招通用外框（P0-C）

**图的职责**：只出可复用外边框；玩家肖像、进度轨道 / 填充、就绪与点击反馈均另层。圆形是基于概念的**建议**，待用户审阅。

**中文专属正向**：

```text
只画一个玩家头像兼大招按钮的空心圆形外框，区别于影之武装按钮的较小外圈。外框材质与参考图左下头像外框同族，但不要画具体人物；轮廓稳重，中心完全透明镂空，为单独的头像图层留出空间。外框与其周围留出可在后续另加充能轨道的余地，不要把进度或装饰条合成为不可变化的内容。
```

**中文专属负面**：

```text
不要头像、人物五官、充能刻度、填充进度、就绪特效、火焰、技能图标、按钮底板或不透明中心。
```

**English specific positive**:

```text
Draw only one hollow circular outer frame for the player portrait, which also acts as the ultimate button; distinguish it from the smaller armament-button rings. Its material belongs to the same family as the lower-left portrait frame in the reference, but do not depict a specific person. Keep the outline weighty and the center genuinely transparent for a separately supplied portrait. Leave room on and around the frame for a separately added charge track; do not bake progress or decorative segments into a non-adjustable state.
```

**English specific negative**:

```text
No portrait, facial features, charge ticks, progress fill, ready effect, flame, skill icon, button backing, or opaque center.
```

**单件验收**：外框中心真实透明；任意头像可单独遮罩 / 替换；静态框不能误画成满充能状态。

### 15.5 G2-B 经验球通用球框（P0-D）

**职责**：只出经验球外框；经验液面 / 进度、待选次数和可点击范围分开。圆球造型为待审建议。

**中文专属正向**：

```text
只画一个经验球的空心圆形外框，参考概念图中的小型球形按钮，以同族金属和墨色材质表达，但要与更大的头像框在尺度感和轮廓上可区分。外框中心真实透明，供单独的经验进度图层放入；保持框体完整，给以后叠加待选次数角标留空间。不要画液面或按钮文字。
```

**中文专属负面**：

```text
不要 EXP 字样、百分比、数字、等级、宝石纹样、液体填充、独立角标、人物头像或不透明球心。
```

**English specific positive**:

```text
Draw only one hollow circular frame for the experience orb. Reference the small orb-like button in the concept and keep the same metal and dark-ink family, while making its apparent scale and silhouette distinct from the larger portrait frame. Its center is genuinely transparent for a separate experience-progress layer. Keep the frame complete and leave space for a pending-choice badge to be added later. Do not draw the liquid level or button text.
```

**English specific negative**:

```text
No EXP lettering, percentage, number, level, gem illustration, liquid fill, separate badge, portrait, or opaque orb center.
```

**单件验收**：球心镂空、与头像框区分；不含球内进度或计数；进度层可从下向上填充的建议需结合最终方案再确认。

### 15.6 G3-A 玩家生命槽外框（P0-E）

**职责**：只出横向外框；底槽、左到右的红色生命填充、`最大/当前` 数字和 P1 护盾分别独立。较长横条画在方形候选画布里只是首稿提议。

**中文专属正向**：

```text
只画一个横向玩家生命槽的空心外框，以参考图底部生命槽的金属边缘和墨笔承托为风格线索。左右两端清楚收口，中间上下边缘相对平直、材质连续，为后续按最终布局规整或延长留余地。外框中心真实透明，后续将独立叠放暗色底槽、从左向右变化的生命填充和文字；两端装饰不能挤占中央读数空间。
```

**中文专属负面**：

```text
不要红色生命填充、暗色内槽、数字、血量百分比、护盾、人物头像、巨大端部饰件、中央不可延展图案或不透明中央。
```

**English specific positive**:

```text
Draw only one hollow horizontal player-health-bar outer frame. Use the metal edging and ink-brush backing of the bottom health bar in the reference as visual cues. Give both ends clear caps and keep the upper and lower edges of the middle comparatively straight and materially continuous, leaving room for later geometry cleanup or extension to the final layout. The frame's center is genuinely transparent; a dark trough, a left-to-right health fill, and text will be added separately. End ornaments must not crowd the central reading area.
```

**English specific negative**:

```text
No red health fill, dark inner trough, numbers, health percentage, shield, portrait, oversized end ornaments, non-extendable central motif, or opaque center.
```

**单件验收**：中央透明、两端未截断；实际规整前核对是否能 9-slice 或左右端件 + 中段延展，若不能则退回讨论，不凭想象标为可拉伸。

### 15.7 G3-B 饰品通用槽外框（P0-F）

**职责**：一个饰品槽外框母版，最多复用四次；底片和饰品物件独立。图中类似方形的造型只作待审建议。

**中文专属正向**：

```text
只画一个饰品展示槽的空心外框，参考概念图右下饰品排的金属槽框，以简洁、稳定、近方形的轮廓区别于可点击武装圆环。中心真实透明，后续单独放置饰品底片与任意物件图标。作为被动信息承托，细节不能让它看起来像必须点击施放的主动技能按钮；一个母版可复用到多个位置。
```

**中文专属负面**：

```text
不要饰品物件、护符、图标、加号、冷却罩、倒计时、固定品质颜色、等级角标、底板或不透明槽心。
```

**English specific positive**:

```text
Draw only one hollow outer frame for an accessory display slot. Reference the metal slots in the lower-right accessory row of the concept, using a simple, stable, approximately square silhouette distinct from the circular clickable armament ring. The center is genuinely transparent; the slot backing and any accessory object icon will be placed separately. As a passive information holder, its detail must not suggest a button that must be tapped to cast a skill. One master can be reused in several positions.
```

**English specific negative**:

```text
No accessory object, charm, icon, plus sign, cooldown overlay, countdown, fixed rarity color, level badge, backing plate, or opaque slot center.
```

**单件验收**：空槽与图标后加；不把加号或某一品质边当作已定需求；四个槽占位和触控通过实际布局另测。

### 15.8 G4-A Boss 血槽外框（P0-I）

**职责**：Boss 血量框与玩家生命框独立，但材质同族；架势、状态、头像均分层。此图不决定 Boss 名字或血量文字。

**中文专属正向**：

```text
只画一个横向 Boss 生命槽的空心外框，参考概念图顶部 Boss 横条的战争感金属外轮廓，保持与玩家生命槽同族但信息层级更醒目。两端收口，中段保持连续、相对平直和可供后续规整的结构；中心真实透明，后续分开叠加血槽底与变化的血量。为血条下方单独放置 Boss 状态和架势信息留出视觉空间，不要把它们画进外框。
```

**中文专属负面**：

```text
不要 Boss 头像、人物、名字、血量、血色填充、架势刻度、眩晕提示、状态图标、固定状态栏或不透明中央。
```

**English specific positive**:

```text
Draw only one hollow horizontal Boss-health-bar outer frame. Use the martial metal silhouette of the top Boss bar in the concept as a reference. It should belong to the same family as the player-health frame but have a more prominent information hierarchy. Cap both ends and keep the middle continuous, comparatively straight, and suitable for later cleanup. The center is genuinely transparent for a separate trough and changing health fill. Leave visual space for Boss status and poise information to be placed independently below; do not draw them into the frame.
```

**English specific negative**:

```text
No Boss portrait, person, name, health values, red fill, poise ticks, stun indicator, status icons, fixed status bar, or opaque center.
```

**单件验收**：血框、Boss 头像、架势及状态互不烘焙；两端 / 中段可否拉伸必须实测；画幅不定义多 Boss 布局。

### 15.9 G4-B Boss 头像通用框（P0-I）

**职责**：顶部 Boss 肖像外框；头像由各 Boss 真实资源提供。形状参考概念，仅作为视觉提案。

**中文专属正向**：

```text
只画一个与 Boss 顶部血槽配套的空心肖像外框，参考概念图右上角肖像边框的金属材质和稳定轮廓。外框正面平整、中心真实透明，供不同 Boss 的肖像独立替换；四周装饰克制，能够与横向血槽分开摆放，而不是把二者画成一体。
```

**中文专属负面**：

```text
不要曹仁或任何人物肖像、头盔、头发、武器、名字、血槽、血量、状态图标或不透明头像区。
```

**English specific positive**:

```text
Draw only one hollow portrait frame that belongs with the Boss bar at the top. Reference the metal material and stable outline of the upper-right portrait frame in the concept. It faces the viewer straight on and has a genuinely transparent center so different Boss portraits can be replaced independently. Keep the ornament restrained and allow the frame to be placed separately from the horizontal health bar, rather than baking them together.
```

**English specific negative**:

```text
No Cao Ren or any other portrait, helmet, hair, weapon, name, health bar, health value, status icon, or opaque portrait area.
```

**单件验收**：内窗与外周真透明；横条和头像框能单独摆放；不同 Boss 的肖像缺失处理尚未定。

### 15.10 G4-C 普通敌人小血槽外框（P0-J，可选）

**职责**：先评估复用现有世界空间血条；仅当确认需要新视觉时考虑生成。状态标记和血条显示逻辑独立，此项不是新增 Buff 图标。

**中文专属正向**：

```text
只画一个适合普通敌人头顶小尺寸显示的横向空心血槽外框。外观与本套战斗 HUD 同族，但应比 Boss 血槽更简洁，缩小时仍能辨认边界。两端小而清楚，中间上下边缘平直，中心真实透明，留给独立的血槽底与生命填充；不要附带敌人状态图标。
```

**中文专属负面**：

```text
不要敌人、头像、状态图标、血量、红色填充、巨大端部装饰、额外状态条或不透明中心。
```

**English specific positive**:

```text
Draw only one hollow horizontal health-bar frame intended for small-scale display above an ordinary enemy. Keep it in the same combat HUD family but simpler than the Boss bar, with readable edges when reduced. Its end caps are small and clear, the upper and lower middle edges are straight, and the center is genuinely transparent for a separate trough and health fill. Do not attach enemy status icons.
```

**English specific negative**:

```text
No enemy, portrait, status icon, health value, red fill, oversized end decorations, extra status bars, or opaque center.
```

**单件验收**：实际敌人世界空间尺寸缩小后看得见；不能改变 Buff 的独立显隐，也不能据示意框决定状态种类。

### 15.11 G5-A 暗源独立标识图标（P0-G，条件性草稿）

**前置**：先让用户看可靠参考并确认暗源资源的视觉语义、具体图标方向；此稿仅供讨论，**不是确认紫色 / 火焰轮廓、进度样式或《影之刃零》原游戏表现**。标识图与飞向武装圈的帧动画是两种素材。

**中文专属正向**：

```text
只画一个独立的暗源资源标识图标。参考概念图底部暗源标志表现出的神秘能量气质，设计一个轮廓集中、缩小时容易辨识的单一能量符号，与大招和经验球有所区分；保留三国战场 HUD 的墨笔和像素色簇语言。图标外围真实透明，不带计数底板。此图仅是静态资源标识，不要画飞行路径、环绕武装圈或动画分镜。
```

**中文专属负面**：

```text
不要文字、数字、资源进度槽、大招进度环、装备槽、武器、完整火焰轨迹、拖尾、分镜或实景背景。
```

**English specific positive**:

```text
Draw only one independent Shadow Source resource emblem. Use the mysterious-energy feel of the Shadow Source mark near the bottom of the concept as a starting point, and design one concentrated symbol with a silhouette readable at small size and distinct from the ultimate and experience orb. Retain the ink-brush and organized pixel-cluster language of the Three Kingdoms battlefield HUD. The area around the emblem is genuinely transparent, with no numerical backing plate. This image is a static resource mark only; do not depict a flight path, orbit around an armament slot, or animation storyboard.
```

**English specific negative**:

```text
No writing, numbers, resource progress trough, ultimate-charge ring, equipment slot, weapon, complete flame trajectory, trail, storyboard, or scene background.
```

**单件验收**：只验证静态标识，不证明暗源单位或充能语义；形状 / 色彩由用户确认；飞行动画按 §8 / G6 另拟。

### 15.12 G5-B 待选数字通用角标底（P0-H，可选）

**职责**：仅在现有素材不可复用且用户确认需要新件时使用；可用程序化几何先验证。它不决定装备奖励必须用宝箱或任何具体符号，也不合并属性和装备计数。

**中文专属正向**：

```text
只画一个小型通用数字角标底片，采用与参考图同族的墨色和金属边缘，主体简洁，为单独叠加的数字保留安静、完整的可读区域。它可以放在经验球或装备奖励标识附近，但本图不画球、装备、宝箱、文字或数字。角标底片本身允许有不透明底色，底片外部必须真实透明。
```

**中文专属负面**：

```text
不要数字、文字、宝箱、经验球、装备图标、装饰性人物、第二个角标或不透明画布背景。
```

**English specific positive**:

```text
Draw only one small generic numeric-badge backing. Use the same dark-ink and metal-edge family as the reference, with a simple body and a calm, unobstructed region for a separately overlaid number. It may be positioned near the experience orb or the equipment-reward indicator, but do not draw the orb, equipment, chest, writing, or number in this image. The backing itself may have an opaque face; the canvas outside it must be genuinely transparent.
```

**English specific negative**:

```text
No numbers, lettering, chest, experience orb, equipment icon, decorative character, second badge, or opaque canvas background.
```

**单件验收**：底片可不透明但外围透明；不强加宝箱含义；字体单独测试不同位数与不同队列数据。

### 15.13 不应生图的动态层与待决项

- 玩家 / Boss 血量填充、底槽、经验填充、冷却罩、数字、输入遮罩优先评估现有实现或程序化；它们是独立可变层，不用让模型生成固定比例的状态图。
- 未开放槽样式、真实 Boss 肖像、各武装 / 饰品 / 状态图标、暗源具体进度器和装备类别标识还未定；无法靠通用提示词宣布已定或进行批量生成。
- G6 动画需独立定火焰造型、起终点、动作参考、透明方式和时序；用户逐项确认之前，不预写成既定帧数 / 时长或自动调用视频生成。

