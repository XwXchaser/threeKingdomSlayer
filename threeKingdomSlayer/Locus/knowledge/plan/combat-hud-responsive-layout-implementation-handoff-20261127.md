---
id: kd_d21fd862-1015-4235-b5db-4a0da719e399
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 响应式布局落地交接

> **状态：用户已认可上一轮响应式方案方向，供审阅和后续工程实施。** 本文的细化算法、触控处理与验收仍须工程验证；不是视觉素材签收，也不是“按图目测”的授权。执行方必须按本文的数字、对象路径和验收日志工作。
>
> **本文件创建范围：** 仅固化响应式布局方案与实施边界。本次写入没有修改 `Assets/`、没有回滚场景、没有进入 Play Mode；编辑器在本轮核对后已断开，实施前必须重新连接并重新读取实时状态。
>
> **美术状态覆盖｜2026-11-28**：本交接保留的灰盒布局与输入行为说明不等于旧美术资产继续有效。用户已弃用此前 G1、G2–G4、G5 及四家族 HUD 美术产物，后续 HUD 静态 UI 按功能模块重做（模块内共同设计底／承托与边框）；专属 HUD 概念图仍是唯一当前布局与画风权威。下方布局尺寸只用于各设备空间关系评估，不能当成新的 Sprite 像素规格。



---

## 0. 本轮用户决定与实施目标

用户已确认：

1. 被否的上一版 HUD 布局按“撤回后重做”处理，但只能定向撤回能确认属于该布局版本的差异。
2. 不得整文件回退 `Assets/Scenes/Battle.scene`，因为工作区还有装备 / 升级 / 测试载荷等并行改动。
3. 先采用响应式布局方案，再进入工程落地。
4. 目标是让不具备识图能力的执行方也能按明确数字完成接线；执行方不得根据截图自行猜位置、大小、锚点或降级规则。
5. `FlipPanel`、`QTEFrame`、QTE 翻面和 QTE 输入逻辑在该布局工作中不改。
6. 初始容量按用户目标为 **2 个武装 + 2 个饰品**；后续可解锁更多槽位，有多少已开放槽位就显示多少个可用槽位。概念图提供 4 个饰品的布局参考，并非已确认的系统最大容量或当前实现上限。空槽常驻显示是独立子任务，不能借布局任务顺手实现。

本轮布局的核心原则：

> **顶栏和底部操作簇分别向安全区顶部 / 底部锚定；中间战场随设备高度增加。所有圆形和方形构件使用统一等比缩放，不能用横向系数和纵向系数分别拉伸。**

---

## 1. 已核实的工程事实

以下事实来自本轮编辑器断开前的实时检查、磁盘 YAML 索引和源码读取。实施前仍需在重新连接的 Editor 中复核。

### 1.1 运行时 HUD 真源

- 活动场景：`Assets/Scenes/Battle.scene`。
- 场景中的英雄 HUD 实例：
  `Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot`。
- 场景英雄 HUD 的组件是 `HeroHUD`，`BattleHUD.sceneHeroHUD` 优先使用这个场景实例；不是只改 Prefab 就能保证场景实例同步。
- Prefab 仍然存在：`Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab`。它有 QTE 和英雄皮肤关联，修改前必须确认场景实例 overrides，不得用保存 Prefab 的方式覆盖场景未保存工作。

### 1.2 Canvas 现状

`Assets/Scenes/Battle.scene/BattleHUD(Canvas)` 当前核对到：

- `ScreenSpaceOverlay`。
- `CanvasScaler.ScaleWithScreenSize`。
- reference resolution：`1080×1920`。
- `matchWidthOrHeight = 1`（高度驱动）。
- 当前 Editor Game 状态 `1080×2160` 时，Canvas 逻辑尺寸是 `960×1920`，scale factor 为 `1.125`。
- `CanvasScalerAdapter.cs` 虽然存在，但本轮核对到的战斗根 Canvas **没有挂载它**，不能按旧文档假定它正在生效。
- `SafeAreaAdapter.cs` 虽然存在，但实际战斗 HUD **没有使用它**。不能把它直接挂到根 Canvas 后宣称安全区已经完成；需要正确处理 Canvas 局部坐标和子容器。

### 1.3 QTE 保护边界

- `HeroHUDRoot/HudCard` 当前约为 `960×440`，底边对应屏幕底部。
- `HeroHUDRoot/HudCard/FlipPanel` 是 `HeroHUDFlipCard._card`，QTE 翻面对象在这里。
- `qteFrameRect`、`qteIndicatorArea`、`HeroHUDFlipCard` 的翻面状态、CanvasGroup 和输入锁均不属于本轮布局目标。
- **不得缩放或移动 `HudCard` 本身**来实现响应式布局，因为这会同时影响 QTE。
- 可以在不改变 QTE 的前提下，通过一个独立的布局控制器计算已有视觉对象的位置；如果必须重排层级，必须保留 QTE 的父对象、尺寸、旋转和引用，并先做回读验证。

### 1.4 槽位容量与内容现状

以当前工作区源码为准，`AccessoryLoadout.Capacity` = 角色基础 `passiveSlotCount`（有效时至少 1；无配置时默认 2）+ `TalentCapabilities.ExtraPassiveSlot`；`ActiveSkillInventory.Capacity` 同样由角色基础主动槽数 + `ExtraActiveSlot` 得到。**两者都不是固定最大 4**。`PassiveSkillRow` 当前依持有的 `_passives` 而非容量来填充 `_slots`，且有 `+N` 溢出；容量及数据过滤不在灰盒阶段修复范围。

### 1.5 当前对象与脚本真源

| 功能 | 当前对象 / 脚本 | 实施注意 |
|---|---|---|
| 玩家 HUD | `HeroHUDRoot` / `HeroHUD.cs` | 场景实例优先；字段是直接引用 |
| 玩家头像 / 大招 | `HeroHUDRoot/HudCard/UltPortraitButton` | `UltimateButtonUI` 和大招事件不能改行为 |
| 玩家生命 | `HeroHUDRoot/HudCard/HealthBar` 及其子 Image | 当前代码仍是双半条模型；布局任务不应顺手重写血量逻辑 |
| 武装 | `HeroHUDRoot/HudCard/FrontItemBar` / `FrontItemBar.cs` | `LayoutSlots()` 会写槽位位置，必须确定唯一布局真源 |
| 防御 | `HeroHUDRoot/HudCard/DefenseButton` / `DefenseButton.cs` | 长按按下 / 松开语义、静音和破防锁不改 |
| 经验球 | `HeroHUDRoot/HudCard/LevelOrb`、`levelOrbTarget` | 经验宝石飞行目标必须继续指向真实 `levelOrbTarget` |
| 饰品 / 被动 | `HeroHUDRoot/HudCard/PassiveSkills` / `PassiveSkillRow.cs` | 只调整容器位置；容量、空槽、溢出语义另行处理 |
| 暂停 | `BattleHUD(Canvas)/Combat/Overlay/Pause/PauseLayer/PauseButton` | 只调整安全区位置，不改暂停逻辑 |
| Boss 容器 | `BattleHUD(Canvas)/Combat/Enemy/Boss/BossBars` | 运行时实例化 Boss 条；保留多 Boss 逻辑 |
| Boss 条 | `Assets/Prefabs/UI/BossHealthBar.prefab` / `BossHealthUI.cs` | 当前没有 Boss 肖像字段；不能用假肖像补概念图 |
| 暗源 | `ShadowSourceBar.cs` | 运行时创建独立 Canvas；不能假设会自动跟随新的布局 |

---

## 2. 响应式几何模型

### 2.1 设计坐标系

固定定义：

```text
DesignWidth  = 960
DesignHeight = 1920
```

这是 1080×2160、`match=1` 时的 Canvas 逻辑尺寸，也是概念图映射后的布局参考系。

表中所有位置都是**设计坐标**，不是物理屏幕像素，也不是可以直接复制到任意 `RectTransform.anchoredPosition` 的值。

### 2.2 安全区转换

执行方必须先得到 `Screen.safeArea`，再把它从屏幕像素转换到战斗根 Canvas 的局部坐标。不能把 `Screen.safeArea.x/y/width/height` 直接当作 Canvas 单位。

推荐流程：

1. 取得 `BattleHUD(Canvas)` 的根 `RectTransform`。
2. 用该 Canvas 对应的相机规则，将安全区的左下、右上屏幕点转换到根 Canvas 局部坐标。
3. 得到 `safeLocalRect`，记录：
   - `safeLocalRect.xMin`
   - `safeLocalRect.yMin`
   - `safeLocalRect.width`
   - `safeLocalRect.height`
4. 所有布局目标均相对 `safeLocalRect` 计算。

ScreenSpaceOverlay 下 camera 参数使用 `null`；如果未来改为 ScreenSpaceCamera，必须使用 Canvas 的实际 `worldCamera`，不得硬编码。

### 2.3 统一等比缩放

在 Canvas 局部单位中计算：

```text
layoutScale = safeLocalRect.width / DesignWidth
layoutOriginX = safeLocalRect.xMin
```

`layoutScale` 只由布局控制器使用一次。不得再叠加 `UIResolutionHelper.UIScale`，也不得把 `CanvasScaler.scaleFactor` 再乘一次。最终设备像素的缩放已由 Canvas 本身处理；`layoutScale` 是**Canvas 局部坐标中的比例**。

结果是：

- 安全区宽度决定整个 HUD 的统一尺寸和组内间距；所有设计坐标在水平方向填充安全区。
- 同一安全区宽度而高度不同的设备，控件屏幕像素尺寸及其距对应上、下安全边的屏幕像素偏移相同；新增或减少的高度主要留在中部战场。
- 不擅自加入按高度限制 `min(widthScale, heightScale)`、最小缩放阈值或另一套缩放系数；特别短的屏幕发生冲突时按 §2.5 报告，不私改设计。
- 圆形仍是圆形，方形仍是近方形。

如果实际安全区非常窄，导致控件物理尺寸或可读性不可接受，记录设备、安全区、屏幕像素尺寸和截图交用户判断；**目前没有获批的最小触控尺寸或最小 layoutScale 数值**。

### 2.4 顶部 / 底部锚定

底部构件使用：

```text
localX = layoutOriginX + designX * layoutScale
localY = safeLocalRect.yMin + designY * layoutScale
```

顶部构件的 `designYFromTop` 是距离安全区顶部的距离，使用：

```text
localX = layoutOriginX + designX * layoutScale
localY = safeLocalRect.yMax - designYFromTop * layoutScale
```

不允许直接把 `(localX, localY)` 填进任意父节点下的 `anchoredPosition`：这些坐标属于根 Canvas 的局部空间，而对象可能仍是 `HudCard` 等其他 RectTransform 的子节点。建议计算路径是 `battleCanvasRect.TransformPoint(new Vector3(localX, localY, 0))` 得世界中心，再经**目标对象的实际父节点** `InverseTransformPoint` 得父空间中心；根据对象 pivot、`rect.center`、缩放与旋转换算 pivot 位置。设置尺寸时先处理拉伸锚点、父级缩放和子级缩放，最后通过 `GetWorldCorners` → `RectTransformUtility.WorldToScreenPoint` 验证真实屏幕框；不能假设 `sizeDelta == rect.size`。若父级非等比缩放或有旋转，应先求正确变换或报告，不可把圆默默变椭圆。

不要用：

```text
localY = Screen.height * 百分比
```

不要对原图像素直接套用单一宽度系数计算新位置。上一版失败的根因之一就是误将**概念图到设计坐标**的纵向距离压成约 0.75 倍。§3 的 `designY` 已经按概念图高度映射到基准画布，**之后**随设备宽度统一乘 `layoutScale` 是本方案的有意设计，两者不能混淆。

### 2.5 纵向空间检查

布局控制器必须记录并检查：

```text
bottomEnvelopeTop = 700     // 设计坐标，防御键顶部约 699.5
topEnvelopeBottom = 240     // 设计坐标，Boss 状态行下边约距顶 239.5
middleGap = safeLocalRect.height
            - (bottomEnvelopeTop + topEnvelopeBottom) * layoutScale
```

`middleGap` 是**设计包围盒的几何检查**，不是获批的最小战场留白要求，也不包含未定的多 Boss 扩展、装饰和触控边界。若负值、其他实际对象越界或实际顶部/底部内容碰撞：

1. 记录设备尺寸、安全区、Canvas 局部尺寸、对象名和重叠量，标记测试未通过；
2. 工程实施阶段先暂停、交用户决定，不自动调整、隐藏、换行或删除内容；
3. 不在玩家运行时静默改变布局、隐藏 HUD 或中断战斗；诊断和错误输出不应变成新的玩法兜底。

---

## 3. 设计坐标表

### 3.1 底部操作簇

以下中心点均为“距安全区左下角”的设计坐标。尺寸是视觉灰盒目标，不是正式素材导入尺寸。

| ID | 对象 | 中心 `(x,y)` | 目标尺寸 | 形状 |
|---|---|---:|---:|---|
| H | 玩家头像 / 大招 | `(158,223)` | `210×210` | 圆形 |
| L | 经验球 | `(92,419)` | `115×115` | 圆形 |
| LB | 经验球角标 | `(136,483)` | `46×46` | 圆形，跟随 L |
| W1 | 武装槽 1 | `(240,494)` | `121×121` | 圆形 |
| W2 | 武装槽 2 | `(316,361)` | `130×130` | 圆形 |
| S | 暗源位置预留 | `(103,566)` | `160×81` | 不规则横向区域 |
| R | 装备奖励次数预留 | `(382,481)` | `104×43` | 不规则横向区域 |
| D | 防御键 | `(480,630)` | `139×139` | 圆形 |
| A1 | 饰品槽 1 | `(467,311)` | `100×100` | 倒角方 |
| A2 | 饰品槽 2 | `(587,311)` | `100×100` | 倒角方 |
| A3 | 饰品槽 3 | `(707,311)` | `100×100` | 倒角方 |
| A4 | 饰品槽 4 | `(828,311)` | `100×100` | 倒角方 |
| HP | 玩家生命条 | `(608,181)` | `647×59` | 横向倒角长条 |
| HS1 | 玩家状态 1 | `(105,58)` | `52×54` | 倒角方 |
| HS2 | 玩家状态 2 | `(165,58)` | `53×54` | 倒角方 |
| HS3 | 玩家状态 3 | `(224,58)` | `53×54` | 倒角方 |

说明：

- H 的概念图下缘被状态图标部分遮挡，`210×210` 是保守灰盒值；不得凭截图猜更大的头像。
- A3、A4 是扩容空间预留，不代表初始开放 4 个饰品槽。
- S、R 当前只是布局预留，不得由本文新增暗源语义或装备计数数据。
- HP 的最终素材是否使用九宫格、拆端件或程序化中段，另行决定；本阶段先验证外框包围范围。

### 3.1.1 已知交互风险：头像 H 与武装 W2

按表中视觉包围框直接作为 Unity 矩形射线区，设计坐标下：

```text
H： x [53,263]， y [118,328]       // 中心 (158,223)，210×210
W2：x [251,381]，y [296,426]       // 中心 (316,361)，130×130
交叠：x [251,263]，y [296,328] = 12×32 设计单位
```

两者视觉圆心距离约 `209.8`，大于半径之和 `170`，因此**圆形视觉无交叠不等于方形射线区无交叠**。以 `1080×2160`、无安全区内缩为例，对应约 `13.5×36` 屏幕像素的矩形重合区。

必须验证实际有 `raycastTarget` 的全部 Graphic、按钮 interactable 状态、层级排序和 `GraphicRaycaster.Raycast` 返回结果。不能仅比较按钮根 RectTransform：`BuffIcon.Setup()` 会启用图标射线，子 Graphic 或 CanvasGroup 的作用域也可能影响结果。经验球当前不一定有实际按钮，不能伪称已测到它的点击功能。

- 若真实有效射线区域互相抢点，记录双方命中对象和重叠范围；**不得宣称交互验收通过**。
- 不得自行挪动经确认的视觉坐标、随意缩小点击框或改变按钮优先级来掩盖。可将“按圆形过滤射线”或“调整视觉坐标 / 独立热区”等作为建议交用户选择；交互方案未获确认前，继续做与此无关的灰盒工作，并明确该项阻塞。
- 圆形射线过滤即便获批，也必须先核查 Image / Mask / 子 Graphic，验证按下和松开都命中预期且不影响触摸穿透。
- 可重复射线点样例：设计坐标 `(257,312)` 在两个矩形交集里；基准无内缩时对应屏幕 `(289.125,351)` 像素，分别在 H、W2 的两个视觉圆之外。另测两按钮中心及视觉圆内边缘；分别报告每点命中 Graphic、排序、可交互状态和最终事件，不能仅依据屏幕框计算就断言真实抢点。

### 3.2 顶部 Boss 区

以下 `designYFromTop` 是距安全区顶部的设计坐标。

| ID | 对象 | 中心 `(x,距顶)` | 目标尺寸 | 形状 / 备注 |
|---|---|---:|---:|---|
| P | 暂停 | `(79,102)` | `91×93` | 圆角近方 |
| B | Boss 血槽 | `(454,142)` | `616×52` | 横向两端收尖 |
| BN | Boss 名称 / 架势文字预留 | `(505,73)` | `503×55` | 仅占位，不改变文字语义 |
| BP | Boss 头像预留 | `(851,131)` | `183×162` | 近方；当前无肖像接口 |
| BS1 | Boss 状态 1 | `(249,213)` | `53×53` | 倒角方 |
| BS2 | Boss 状态 2 | `(308,213)` | `53×53` | 倒角方 |
| BS3 | Boss 状态 3 | `(368,213)` | `53×53` | 倒角方 |

Boss 区限制：

- `BossHealthUI` 当前没有肖像字段；不能在本任务里加假肖像或把曹仁肖像硬编码到通用 Boss 条。
- `Assets/Prefabs/UI/BossHealthBar.prefab` 的根 RectTransform 磁盘快照为 `300×50`，但内部视觉子节点并非单位缩放：例如 `Image_Background_fill` 为 `(3,2,2)`，`Image_Background_frame` 为 `(3.5,2,2)`，`Image_HealthFill` 为 `(3,3,3)`。因此不能仅把 Boss 根设成 `616×52` 就宣称真实血槽符合 B；必须测渲染子对象的世界 / 屏幕框，不能未经授权修改共享 Boss Prefab 来覆盖场景范围。
- 当前 `BattleHUD` 支持多个 Boss 条；不能为了贴合单张概念图而删除或只显示第一个 Boss。
- Boss 架势 / 眩晕 / 疾病 / 灼烧的现有行为必须保留。
- 如果当前模板无法表达 BN、BP 或状态行，只能建立灰盒容器并报告缺接口，不得擅自扩展 Boss 数据模型。
- 按表格矩形，B 的右边 `x=762`、BP 左边 `x=759.5`，即有 `2.5` 个设计单位的矩形包围盒交叠；概念图此处是相接边缘。先记录真实绘制框与交叠，不能把“矩形严格零交集”当作已经满足的事实，也不能偷偷改表。若真实画面出现遮挡，由用户判断是否调整。

### 3.3 现存 QTE 遮挡风险（只记录，不重新设计）

既有交接记录 `QTEFrame` 的竖直范围约为 `y=117..233`（基准 960 宽画布、从屏幕底算）；本表 HP 的 `y=151.5..210.5`，竖直范围大部分处于 QTE 范围内。按此前 Prefab 快照所示宽度 `604` 且居中估算，QTEFrame 横向约 `x=178..782`、HP 约 `x=284.5..931.5`，两矩形大幅重叠。

这是静态几何风险，不代表已验证实际 QTE 运行时一定被遮挡：层级、遮罩、翻面状态和场景 override 均需另行实测。本轮不移动或改造 QTE；若后续实测遮挡，记录截图、帧状态和范围，交用户处理。不能借“保证 QTE 无重叠”擅改 QTE。

---

## 4. 推荐工程结构

### 4.1 最小侵入结构

推荐新增一个只负责几何布局的组件，例如：

```text
Assets/Scripts/UI/CombatHudResponsiveLayout.cs
```

挂在：

```text
Assets/Scenes/Battle.scene/BattleHUD(Canvas)
```

组件只持有 Inspector 直接引用，不通过 `GameObject.Find`、`Transform.Find`、Resources、字符串 ID 或对象名猜对象。

建议字段分组：

```text
Canvas / RectTransform
- battleCanvas
- battleCanvasRect
- safeAreaLayoutRoot

顶部
- pauseRect
- bossBarsParent
- bossTitlePlaceholder
- bossPortraitPlaceholder
- bossStatusRects

底部
- heroHudRoot
- heroPortraitRect
- levelOrbRect
- levelOrbBadgeRect
- defenseRect
- healthBarRect
- passiveRowRect
- statusRects
- shadowSourceAnchor
- rewardCountAnchor

武装
- frontItemBar
- weaponSlotRects[0..1]
```

上述字段分组是建议，不要求创建空白占位对象或加入生产版调试开关。几何日志和测试覆盖可以通过非持久的验证脚本完成。

字段名称只是实现建议；落地时必须让 Inspector 中每个引用都可追踪，不能由代码按名称搜索。

### 4.2 不得把布局控制器挂在 QTE 对象上

不得把响应式驱动脚本挂到：

- `HeroHUDRoot/HudCard/FlipPanel`；
- `qteFrameRect`；
- `qteIndicatorArea`；
- `HeroHUDFlipCard`。

不得修改：

- `HudCard` 的尺寸、位置、旋转；
- `FlipPanel` 的尺寸、位置、旋转；
- `HeroHUDFlipCard._card`、`_frontFace`、`_backFace`；
- QTE CanvasGroup 的交互状态。

已有 HUD 元件如果继续作为 `HudCard` 的子项，控制器应通过坐标转换设置其父空间位置；如果确实需要新增布局根，必须只承载非 QTE 元件，并验证所有 `HeroHUD` / `HeroHUDFlipCard` 直接引用仍然有效。`HudCard` 已有 CanvasGroup、GraphicRaycaster 和排序职责；不能为整理层级而让新父节点改变旧对象的输入门、排序或显隐作用域。

### 4.3 位置唯一真源

一个对象只能由一个系统写位置：

- `CombatHudResponsiveLayout` 写顶层 HUD 对象的容器位置和尺寸；
- `FrontItemBar` 写其内部武装槽位置；或者由布局控制器写槽位位置，二选一；不能两个都写。
- `PassiveSkillRow` 负责内容显隐和顺序，不应每帧重写外部容器的响应式位置。
- `ShadowSourceBar` 当前运行时独立创建和定位；本阶段 S 仅为位置预留。若要真正接入 S，应单独核查其父级、Canvas 与行为，不能未经批准更改资源语义或新建第二个运行时显示。
- Boss 实例的内容刷新仍由 `BossHealthUI` 负责，Boss 容器的位置由 HUD 布局负责。

### 4.4 FrontItemBar 特别处理

当前 `FrontItemBar.cs` 已有一组工作区修改：新增 `_slotAnchoredPositions` 及其布局逻辑。这组逻辑与上一版被否的布局直接相关；旧值不能原样当作新布局真源，但字段可在确认使用情况后复用。

实施时必须：

1. 先检查该字段、所有代码与序列化使用、场景 / Prefab overrides，确认哪些属于被否版本，未知内容保留；可复用时不必先删字段。
2. 当前 Prefab 磁盘快照中 `FrontItemBar` 有 `ItemSlot_0..3` 四个槽；W1/W2 只确定前两个的位置。第三武装槽和 V1 道具额外槽的位置尚未给定，不能藏掉或自行发明坐标；保持现有内容及行为，若其与新布局冲突则记录并请用户决定。
3. 不再把被否的旧坐标当作 W1/W2 新布局来源；若替换或移除序列化字段，必须先处理现有序列化数据及引用。
4. 选择一个明确真源：
   - 方案 A：响应式布局组件调用 `FrontItemBar` 的公开布局 API；
   - 方案 B：`FrontItemBar` 持有设计坐标配置，响应式组件只提供 scale / safe origin。
5. 保留技能条目身份、冷却、点击、QTE 锁和教学取点接口。
6. 重新调用布局后，回读每个槽位的实际屏幕包围框，确认不是只移动了外框而图标 / Button 仍在旧位置。

不得只把四个 `BuffIcon` 子对象手动拖到概念图位置，因为 `RefreshActiveSkillSlots()` 和 `LayoutSlots()` 会再次写回。

---

## 5. 被否版本的定向撤回边界

### 5.1 允许处理的高置信度 HUD 差异

以下项目在当前 `Battle.scene` 差异中与上一版布局直接相关，执行方应在重新连接 Editor 后按对象路径核验，再逐字段撤回或替换：

- `HeroHUDRoot/HudCard/FrontItemBar` 的自定义 `_slotAnchoredPositions` 数组及场景 override。
- `FrontItemBar.cs` 中为该数组新增的字段与布局分支。
- `HeroHUDRoot/HudCard/PassiveSkills` 的锚点、pivot、位置和尺寸改动。
- `HeroHUDRoot/HudCard/LevelOrb` 的位置改动。
- `HeroHUDRoot/HudCard/UltPortraitButton` 的位置改动。
- `HeroHUDRoot/HudCard/HealthBar` 的拉伸锚点、位置和尺寸改动；但血量填充方向需先核对行为需求，不得仅凭 YAML 行号回退。
- 与上述对象一一对应的槽位 RectTransform overrides。

### 5.2 不得回退的内容

当前工作区还有大量非 HUD 改动，包括但不限于：

- 装备 / 饰品 / 升级定义资产；
- `AccessoryLoadout`、`EquipmentLoadout`、`ActiveSkillInventory`、奖励选择和升级系统；
- `TestLoadout` 资产、`TestLoadoutApplier`、`TestLoadoutService` 及其场景对象；
- `Enemy`、`PlayerState`、攻击和状态系统改动；
- 其他已存在的计划文档和设计文档。

**禁止：**

```text
git checkout -- Assets/Scenes/Battle.scene
git restore Assets/Scenes/Battle.scene
用旧版本整个 Battle.scene 覆盖当前文件
保存 Prefab 以“顺便修复”场景实例
```

无法证明归属的差异必须保留，并在交接报告里列出。

---

## 6. 灰盒阶段边界

灰盒阶段只验证：

- 安全区内外；
- 坐标、尺寸、等比缩放；
- 顶部 / 底部锚定；
- 对象之间是否重叠；
- 点击对象的实际 Raycast 范围；
- 现有事件和教学取点是否仍指向正确对象。

灰盒阶段不实现：

- 新 P0 美术素材；
- 图片生成或去背；
- 空槽常驻显示；
- 饰品容量模型和存档迁移；
- Boss 肖像数据接口；
- 暗源火焰飞行 / 点燃动画；
- 玩家血量系统或双半条逻辑重构；
- QTE、新翻面、新教学行为；
- 任何未在本文或用户需求中定义的自动隐藏、自动换行、自动跳过、自动压暗或超时兜底。

灰盒可使用程序化圆、倒角方和线框，但必须标记为测试件，不能当成最终美术交付。

---

## 7. 实施顺序

### 阶段 0：重新连接与保护现状

1. 确认 Unity Editor 已连接、处于 Edit Mode、活动场景为 `Assets/Scenes/Battle.scene`。
2. 重新执行 `git status --short`，记录当前差异。
3. 通过 Unity 直接读取场景对象路径、Prefab 来源和 overrides。
4. 对第 5 节的 HUD 差异逐项建立“对象路径 → 属性 → 当前值 → 处理动作”表。
5. 若任何对象无法唯一定位，停止，不用名称猜测。

### 阶段 1：实现安全区几何层

1. 新建或复用仅服务战斗 HUD 的安全区布局根。
2. 不改变 `BattleHUD(Canvas)` 的全局 CanvasScaler，除非后续有独立批准。
3. 实现安全区屏幕坐标到 Canvas 局部坐标的转换。
4. 实现 `layoutScale`、`layoutOriginX` 和顶部 / 底部坐标公式。
5. 分辨率改变或安全区改变时重新计算；不要在 `Update` 中每帧写所有 RectTransform，只有输入尺寸发生变化时更新。
6. 输出一次诊断日志，包含：屏幕尺寸、safeArea、Canvas rect、scaleFactor、safeLocalRect、layoutScale、layoutOriginX。

### 阶段 2：接入已有 HUD RectTransform

按以下顺序接入，避免一次改完无法定位问题：

1. 暂停；
2. 玩家头像 / 大招；
3. 经验球及角标；
4. 防御键；
5. 两个武装槽；
6. 饰品容器；
7. 玩家生命条；
8. Boss 容器；
9. 暗源与奖励计数的布局预留。

每接入一组就回读实际屏幕矩形，不要等全部完成才验证。

### 阶段 3：清理上一版临时武装定位

1. 按第 4.4 节检查 `_slotAnchoredPositions` 的代码和序列化使用，再移除或复用为新的唯一布局 API；旧数值不能继续生效。
2. 保留 `FrontItemBar` 的条目、冷却、输入和教学接口。
3. 运行时刷新技能条后再次检查槽位位置。
4. 检查 V1 道具模式与 V2 主动技能模式，不能只测当前测试载荷。

### 阶段 4：保存与冷编译

1. 所有场景 / Prefab 结构修改通过 Unity API / Editor 保存，不做原始 YAML 手改。
2. C# 修改保存后使用 hot reload；涉及序列化字段、Inspector 引用或测试发现时使用完整 recompile。
3. 编译完成后回读场景和 Prefab，确认引用、GUID、对象层级没有断裂。
4. 如果 Editor 断开，报告断开原因和最后成功落盘的文件，不把工具调用成功误报为已保存。

### 阶段 5：分辨率与行为验收

按照第 8 节矩阵运行验证。未通过时只修复对应几何或引用，不顺手改玩法。

---

## 8. 数值验收矩阵

### 8.1 无特殊安全区的基础矩阵

至少使用以下 Game View / 运行时尺寸：

| 尺寸 | 竖屏比例 | 预期重点 |
|---:|---:|---|
| `1080×1920` | 16:9 | 较短屏；仍按安全区宽度等比缩放，检查圆形与中部留白 |
| `1080×2160` | 18:9 / 2:1 | 基准；Canvas 逻辑宽约 960，layoutScale 约 1 |
| `1080×2340` | 19.5:9 | 逻辑宽变窄、layoutScale 变小；组合后的控件屏幕像素尺寸保持一致 |
| `1080×2400` | 20:9 | 同上，检查饰品 / 血条横向空间 |
| `1080×2520` | 21:9 | 长屏边界，记录 Canvas / 布局两级缩放及实际物理尺寸 |

每个尺寸必须记录：

```text
Screen.width / Screen.height
Screen.safeArea
Canvas.rect
Canvas.scaleFactor
safeLocalRect
layoutScale
layoutOriginX
middleGap
```

### 8.2 独立算术对照值（设计目标，不是已运行结果）

无安全区内缩、CanvasScaler 继续 `match=1` 时，各尺寸理论结果如下；`px/design` 是根 Canvas 像素缩放与 `layoutScale` 的乘积。与实测不同应先检查 Game View 实际尺寸、Canvas 的刷新时序和 safeArea，而不是修改设计表迎合输出。

| 分辨率 | 理论 Canvas 宽 | Canvas scaleFactor | layoutScale | px/design | 理论中间空隙 px |
|---|---:|---:|---:|---:|---:|
| 1080×1920 | 1080 | 1 | 1.125 | 1.125 | 862.5 |
| 1080×2160 | 960 | 1.125 | 1 | 1.125 | 1102.5 |
| 1080×2340 | 886.154 | 1.21875 | 0.923077 | 1.125 | 1282.5 |
| 1080×2400 | 864 | 1.25 | 0.9 | 1.125 | 1342.5 |
| 1080×2520 | 822.857 | 1.3125 | 0.857143 | 1.125 | 1462.5 |

`1080×2160` 无内缩、以屏幕左下为原点时，理论校验样本（像素，中心 / 尺寸）：

| ID | 中心 px | 尺寸 px |
|---|---:|---:|
| H | (177.75, 250.875) | 236.25×236.25 |
| L | (103.5, 471.375) | 129.375×129.375 |
| W1 | (270, 555.75) | 136.125×136.125 |
| W2 | (355.5, 406.125) | 146.25×146.25 |
| D | (540, 708.75) | 156.375×156.375 |
| HP | (684, 203.625) | 727.875×66.375 |
| P | (88.875, 2045.25) | 102.375×104.625 |
| BP | (957.375, 2012.625) | 205.875×182.25 |

非对称安全区的纯计算样本：屏幕 `1080×2160`，假设安全区 `(x=60,y=96,width=980,height=1944)`，以屏幕左下为原点，则 `px/design = 980/960 ≈ 1.020833`；H 中心约 `(221.292,323.646)`，D 中心约 `(550,739.125)`，P 中心约 `(140.646,1935.875)`。若根 Canvas 是此前检查到的居中 pivot，且 Canvas 的局部 rect 为 `(-480,-960,960,1920)`、scaleFactor 为 `1.125`，则 `safeLocalRect ≈ (-426.667,-874.667,871.111,1728)`，布局局部 scale 为 `0.907407`；这里的 x/y 是**根 Canvas 局部原点坐标**，不是距屏幕左下的无符号偏移。此例是验证用模拟输入，不声称 `Screen.safeArea` 在真实设备上取此值。

### 8.3 安全区矩阵

除全屏安全区外，至少模拟或真机验证：

1. 顶部有刘海 / 状态栏 inset；
2. 底部有导航条 inset；
3. 顶部和底部同时有 inset；
4. 左右存在不对称 inset 的设备。

如果只能在 Editor 中模拟，必须在报告中写明模拟方式，不能把它表述成真机验证。截图工具不可用时，先报告实际错误，再参考 `plan/combat-hud-layout-handoff-20261127.md` §8 的临时离屏 RT 方法；临时改变 Canvas / 相机状态后必须完整还原，不能把离屏灰盒图说成正常游戏实机图。验证要求不授权为了测试安装新包或改动全局设置；工具不可用时报告未覆盖项。

### 8.4 几何与射线断言

自动诊断至少检查：

- 所有受控对象的屏幕包围框在 `Screen.safeArea` 内。比较保留浮点精度，验证脚本可报告最多 1 屏幕像素的取整误差；这只是测试容差，不代表真实设备屏幕边缘保证；
- 圆形灰盒在屏幕坐标下 `abs(width-height) <= 1` 屏幕像素（排除明确标注的墨迹和阴影）；超过时记录变形并判定测试失败；
- A1–A4 的中心间距和尺寸均来自设计表的统一 scale；
- W1 / W2 / H / D 的视觉矩形和 Raycast 矩形分别记录；
- W1、W2、H、D 的**实际射线响应区域**不得互相抢点；注意 H/W2 的矩形包围盒已知重叠，按 §3.1.1 测实际射线并报告，不能声称矩形本身不重叠；
- HP 的最大宽度和饰品组不重叠；
- 顶部 Boss 条与暂停无意外遮挡；与头像预留的已知 2.5 设计单位边缘交叠按 §3.2 记录并由用户审阅，不能当作自动满足严格零交集；
- `middleGap >= 0`；若不满足，标记测试失败并报告，不在运行时中断或隐藏 HUD；
- `FlipPanel`、`qteFrameRect` 的位置、尺寸、旋转和 CanvasGroup 状态在布局前后相同。

---

## 9. 行为回归清单

布局完成后不得只看静态截图，至少回归：

- 武装点击、冷却遮罩和倒计时；
- V1 道具 / V2 主动技能两条路径；
- 防御按钮按下发动、松开退出、出招中锁定、教学静音；
- 教学指向武装槽的屏幕坐标；
- 经验球的经验刷新、待选数量和经验宝石飞行目标；
- 暂停按钮及暂停面板；
- Boss 血量、架势、疾病、灼烧和死亡隐藏；
- 多 Boss 条仍按现有规则创建；
- 检查 QTE 实际表现与输入是否回退；若当前设计位置与未修改的 QTE 发生遮挡，记录并告知用户，**不为消除遮挡移动 QTE**。
- 对话、教学遮罩和胜负面板的层级没有被新布局遮挡；
- 若后续单独接入 `ShadowSourceBar`，核查它的位置、已有 Canvas 与射线行为；当前灰盒不以接入它为完成条件。

第 8.2 节的算术样本基于设计表直接计算，可给不能识图的执行方作为单元对照；它们不是实际 Unity 运行结果。实际几何、射线和截图必须在重连后获取。

---

## 10. 执行方必须提交的结果

完成一个阶段后，报告必须包含：

1. 实际修改文件列表；
2. 每个修改文件的修改目的；
3. 被撤回的 HUD 差异逐项列表；
4. 保留的并行差异说明；
5. 每种分辨率的几何日志；
6. 至少一张每种尺寸的 Game View 截图；
7. 交互回归结果；
8. 编译 / hot reload / 保存结果；
9. 未覆盖项和需要用户亲自验收的部分。

不得使用以下表述替代证据：

- “目测没问题”；
- “应该适配所有手机”；
- “工具返回成功所以已经保存”；
- “看起来和概念图差不多”；
- “我顺手加了一个兜底”。

---

## 11. 停机条件

遇到下列任一情况，执行方必须停下并报告，不得猜：

- Editor 断开且无法确认场景是否落盘；
- 场景对象路径与本文不一致；
- `HeroHUDRoot` 不是当前 `BattleHUD.sceneHeroHUD`；
- 发现新的 Prefab instance override，无法判断是不是并行工作；
- `FrontItemBar` 的槽位数量 / 顺序与当前脚本假设不一致，或第三武装 / 额外 V1 槽与新布局发生冲突且需要新位置；
- 实施方重新确认当前 `PassiveSkillRow` 的槽数组、对应配置和 `AccessoryLoadout.Capacity` 后，发现容量超出已有实际显示能力或必须修改数据语义，且不能保留现有功能；
- SafeArea 坐标无法可靠转换到 Canvas 局部坐标；
- 实际设备触控区过小、内容不能容纳或难以阅读，且需要未获批准的缩放下限 / 降级规则；
- 中间留白为负或任一受控对象越过安全区；
- QTE 对象因为重排层级而需要移动、缩放或重绑；
- 真实射线测试发现头像 H 与 W2 抢点，且需要决定圆形过滤、移动视觉或调整点击热区；
- Boss 头像需要新数据接口；
- 需要修改玩法、存档、输入门或事件语义才能完成布局；
- 需要图片生成、去背、导入新视觉件；
- 需要自动隐藏、自动换行、自动跳过或其他本文没有定义的兜底行为。

---

## 12. 当前明确不属于本交接的事项

- `FlipPanel` / `QTEFrame` 新造型和翻牌逻辑；
- P0 新美术件 G1–G5 的生成、审批和导入；
- 空武装 / 饰品槽的常驻空态代码；
- Boss 肖像数据和多 Boss 的新信息架构；
- 暗源消费火焰飞向对应武装圈的动画；
- 玩家生命条从双半条改为单向条的行为重构；
- 角色详情面板、换装面板和奖励选择面板；
- 任何未在用户需求中明确的视觉强化、自动兜底和新交互。

上述事项属于独立工作，不得因“布局已完成”自动开始；是否继续以用户后续指示为准。
