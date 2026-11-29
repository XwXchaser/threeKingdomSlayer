---
id: kd_af29b861-3f31-4322-a03f-3b5b5eb77852
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 布局重做 · 交接（2026-11-27）

> **接手前必读**：本文是**布局**专项交接，不是整套 HUD 方案。方案与素材边界见 `plan/combat-hud-full-plan-and-p0-art-handoff-20261126.md`（§2 用户确认范围、§3 布局与信息架构、§5 拆件总表、§6 工程真源）。本文只补充那一份里**没有的、本轮新确认的口径**和**本轮踩过的坑**。

---

## 0. 交接原因（2026-11-27 晚已更正，先看这条）

> **更正说明**：本节原先写的根因是"文本格式时代攒下 9 条孤儿 tool 结果、开个新会话就能解决"——**那是错的**。按下面的实证已推翻。若在别处看到旧说法，一律以本节为准。

### 0.1 结论

**上一轮执行方（`custom/…/deepseek-flash`，自定义 provider）在这套 Locus 构建里既读不到图，也无法稳定调用工具。** 所以上一版布局是在"看不见图"的前提下凭脚本数值做的，被判"错的离谱"是必然。这不是换提示词、改文档、开新会话能绕过的问题——已经用掉一次新会话做过对照实验，结论不变。

### 0.2 证据链（不要重复验证）

| 观察 | 含义 |
|---|---|
| 每次读图，回执只有 `{byte_size, image:"attached", status:"read"}`，后面固定跟 `[1 image attachment(s) omitted because this Chat Completions endpoint accepts text only.]` | 图片在到达模型前被端点剥掉，**整轮会话里没有任何一张图真正进入上下文** |
| 切到 Responses 后报 `No tool output found for tool call call_00_ET_H1vhC8KkWW2SCvFSC0at1473` | 发出的 `function_call` 没有配对的 `function_call_output` |
| 失败发生在**全新会话的 iteration 2**（第一次工具调用之后），三次重试 elapsed 150 / 267 / 158 ms、request_id 各自不同 | 与历史无关、与网络无关；是**请求体组装**确定性地失败，API 在推理前就拒 |
| 报错 id 形如 `call_00_ET_<24位>`，与本会话工具调用的 id 家族一致；原生 OpenAI 的 id 不长这样 | 该适配层**重写过 tool call id**。Chat Completions 不校验配对所以照跑；Responses 逐字符校验 → 一端重写、另一端没跟上 → 孤儿 |

一句话：**同一个适配层两个方向都不忠实——入向把图片剥掉，出向把工具结果丢了。**

### 0.3 为什么 GPT 可以做到

GPT 走 Locus 的**原生 OpenAI provider**，和上面那个自定义 provider 是两条不同的拼包代码路径。"同一种 API 格式"只代表 HTTP 形状一样，不代表请求体是同一段代码生成的。所以不能拿"GPT 能读图"反推这条路径也通。

### 0.4 对本文其余部分的影响

- **我写的所有"目视描述"与"读图测量"作废**，不要引用（§2.2 已单独标注）。
- 只有 **§2.1 的脚本量测**（读像素产出）、**§1 用户口径**、**§3 / §5 / §7 代码事实**、**§8 工具坑**仍然有效。
- 接手方若有视觉能力，请**从图中重新量一遍**，不要沿用 §4 那版基于旧贴图原生尺寸的坐标。

---

## 1. 本轮用户做出的决定（新口径，优先于旧文档）

| # | 决定 | 说明 |
|---|---|---|
| 1 | **按屏高比例重映射** | 概念图是 1024×1536（2:3），画布 960×1920（1:2）。竖直方向按**高度**换算（系数 1.25），不要按宽度系数 0.9375 |
| 2 | **对着图摆** | 用户原话「概念图已经将这些构件的位置和大小关系都做好了，你不会对照着图片摆？」——位置**和**大小关系都照图，不要再问"武装环要不要做成圆的"这类问题（用户回："这是重点吗？"） |
| 3 | **槽位口径** | 初始 **2 武装 + 2 饰品**；更多槽位后续在局外解锁；**有多少槽位就常驻显示多少槽位**（容量驱动，不是"获得才显示"） |
| 4 | **QTE 暂不处理** | 用户："先别管QTE，后续我再给重新设计的造型内容"。不要动 `FlipPanel` / `QTEFrame` / 翻面逻辑，也不要为解决遮挡去挪它 |
| 5 | 交互偏好 | 先分析后实现；**需求没描述的东西不许落地，只能作为建议让用户选**（见 `memory/user-preference.md` 最高优先级那条） |

---

## 2. 概念图与已有量测

- 原图：`_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536，PNG Color Type 2（RGB，无 alpha），3,333,141 bytes，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。
- `_art_process/` 被本机 `.git/info/exclude` 排除，不保证跨机存在；缺失时让用户提供。
- 同目录另有 5 次 attempt 的 request/status JSON，可回溯生成参数。

### 2.1 可信的量测（脚本读像素产出，不是看图）

| 项 | 结果 |
|---|---|
| 武装槽 A | 圆拟合中心 (256,1140)，r≈58（直径 116–120） |
| 武装槽 B | 圆拟合中心 (338,1243)，r≈62 |
| 防御键 | 中心 (508,1032)，r≈80（直径 160） |
| 经验球 | 中心 (98,1196)，r≈52 |
| 玩家头像 | 圆拟合不可靠（落在 (142,1412) r178），**必须视觉复核** |
| masked 版与原件差异 | 仅 x 201–392 / y 1084–1300，即两个武装槽内芯被抹成 `#808080`；对应 §0.3 里被判废的候选 D/E —— **那两个坐标其实是对的**，失败只发生在"取环"这一步（圈内红色斩击搅乱径向剖面） |

`Library/Locus/tmp/hud_crops/g1_concept_armament_interiors_masked_v1.png` 是用户提供的同族参考，槽内已抹平，**适合当量测底图**。

### 2.2 已知不可靠的量测

- 我此前报的"暂停按钮 x39..128 / Boss 条 y94..136 / 状态图标 y170..219 / 饰品槽 100px 见方 / 生命条 310..1000×50"等**全部来自读图**，不可信，请在新会话里用视觉重核。
- 金色阈值分割会吃到战场地面（一个连通域 533,413 px 铺满 y659–1535），**不要用彩色阈值切这张图**。

---

## 3. 工程现状（本轮已核实的只读事实）

画布与坐标：

- `BattleHUD(Canvas)`：ScreenSpaceOverlay，CanvasScaler ref 1080×1920，**match=Height**；屏幕 1080×2160 → 画布 **960×1920** 单位，scaleFactor 1.125。宽屏 16:9 时画布宽变 1080。
- 场景英雄 HUD：`Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot`，是 `Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab` 的**实例**（331 条 override）。
- `BattleHUD.sceneHeroHUD` **已指向** `HeroHUDRoot` → 运行时用的就是场景实例，**不是** prefab 副本。改场景即可生效。
- `HeroHUDRoot/HudCard` 的矩形正好是 **y 0..440、x 0..画布宽**，即 **HudCard 底边 = 屏幕 y=0**，其子物体可以直接用"距屏幕左下"的坐标摆。
- **翻转的是 `FlipPanel`（`HeroHUDFlipCard._card`），不是 HudCard**。所以 HealthBar / UltPortraitButton / FrontItemBar / DefenseButton / LevelOrb / PassiveSkills 都是 `FlipPanel` 的**兄弟**，QTE 翻面时不会跟着转。

各元件当前的锚点/尺寸（本轮改前）：

| 元件 | anchor | pivot | size | pos |
|---|---|---|---|---|
| HealthBar | (0,0)-(0,0) | (0,0) | 710×34 | (210,118) |
| UltPortraitButton | (0,0) | (0,0) | 160×160 | (29.7,169.1) |
| FrontItemBar | (0,0) | (0,0.5) | 293×96 | (184,252) |
| DefenseButton | (0.5,0) | (0.5,0) | 160×160 | (0,440) |
| LevelOrb | (0,0) | (0,0) | 60×60 | (30,92) |
| PassiveSkills | (1,0.5) | (1,0.5) | 340×139 | (-40,32) |
| PauseButton | (0,1) | (0,1) | 88×88 | (19,-19) —— 已在左上，符合概念 |

贴图规格（都是 `Image.Type.Simple`，**border 全 0，没有九宫格**，拉伸会变形）：

| 用途 | sprite | 原生像素 | 当前显示尺寸 |
|---|---|---|---|
| 槽底/槽面 | `hud_slot_token` | 124×192 | 62×96（正好 1/2 缩放，清晰） |
| 经验球 | `hud_orb_disc` | 86×106 | 60×60 |
| 生命条框 | `hud_health_frame` | 756×34 | 710×34 |
| 防御键 | `hud_defend_shield_pixel` | 338×378 | 160×160（preserveAspect=true） |

---

## 4. 本轮为什么被判"错的离谱"（接手者不要重走）

已保存进 `Assets/Scenes/Battle.scene` 的一版布局（RectTransform + `FrontItemBar._slotAnchoredPositions`）被判不合格。根因三条：

1. **竖直方向套错系数**：我把概念图 x、y 都乘了宽度系数 0.9375，但概念高 1536×0.9375=1440，画布高 1920 → 所有竖直距离被压成 **0.75 倍**（防御键 32.8%→24.6%、饰品行 15.5%→11.6%、生命条 7.75%→5.5%、头像 12.4%→8.9%，横向反而都在 ±1% 内）。整簇塌在底部、挤成一团。
2. **沿用了旧贴图原生尺寸**：概念里武装环占屏宽 11.7%，实给 6.5%；饰品槽 9.8% vs 6.5%；经验球 10.2% vs 6.25%；生命条高 4.9% vs 3.5%。而且 124×192 的竖长条渲染成 62×96 是"胶囊"，根本不是圆环——形状类别都不对。
3. **工序错了**：`plan/combat-hud-full-plan-and-p0-art-handoff-20261126.md` §7 第 2 步要求"先做可测的**灰盒 / 线框**，再确定视觉件最终尺寸"。我把旧的小占位图挪位置当交付，旧贴图的原生尺寸本来就不该算进布局。

**那版改动目前仍在磁盘上，没有撤回。** 动手前先问用户：撤回重做，还是在上面改。

---

## 5. 空槽常驻显示（独立子任务，未实现）

用户口径：**初始 2 武装 + 2 饰品，有多少槽位就常驻显示多少**（不是获得才显示）。
文档口径：`combat-hud-full-plan…` §2 P0「可用的空武装 / 饰品槽要显示」、§3.2。

现状"获得才显示"的根因是三条独立路径，**共同病根是"空"和"没有"在数据模型里是同一件事**：

| # | 位置 | 行为 |
|---|---|---|
| 1 | `Assets/Scripts/UI/BuffIcon.cs:330-351` `ResetSlot()` | 结尾 `gameObject.SetActive(false)`；同时 `_frameImage.sprite=null; enabled=false`、`_iconImage.enabled=false` → 即使不隐藏也画不出框 |
| 2 | `Assets/Scripts/UI/FrontItemBar.cs` `RefreshActiveSkillSlots()` | 先把 4 个槽全 `ResetSlot()`（全隐藏），再只对已获得条目 `SetActive(true)` |
| 3 | `Assets/Scripts/UI/PassiveSkillRow.cs:166` `FillSlots()` | `i >= _passives.Count` 时 `slot.root.SetActive(false)` |

容量来源：

- `ActiveSkillInventory.Capacity = Mathf.Max(1, heroConfig.activeSkillSlotCount) + TalentCapabilities.ExtraActiveSlot`（默认 2）
- `AccessoryLoadout.Capacity = hero.passiveSlotCount`（默认 2）

要做成常驻空槽，必须先把"槽位容量"与"已装备条目数"分开，并给 `BuffIcon` 一个真正的空态（框亮、脸暗、图标禁用）；`ResetSlot` 的"清空 = 关掉"要拆成"清内容"和"改可见性"两件。

**连带**：`PassiveSkillRow._overflow`（"+N" 折叠）建立在"只显示已有的"这个前提上，改成常驻空槽后语义要重新定义（超出的被动往哪放）。

---

## 6. 建议的接手顺序

### 6.1 第一步：确认你自己能看图

把 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png` 读进来，先说出 3 个你能在图里指认的构件及其相对位置。**说不出来就立刻停**，说明你也在文本端点上，不要改去用像素脚本硬猜。

### 6.2 视觉复核概念图，产出目标坐标表

对着 `combat_hud_concept_v1.png` 逐个构件量外框（**位置 + 尺寸 + 形状**），至少覆盖：暂停、Boss 血槽、Boss 头像、状态图标行、防御键、经验球、玩家头像、武装环 ×2、饰品槽 ×4、玩家生命条。

换算到画布（按 §1 决定 1：**竖直用高度比例**，横向仍用宽度比例）：

```
x_canvas = x_img / 1024 * 960
y_canvas = (1536 - y_img) / 1536 * 1920
```

产出物建议：一张在概念图上画好目标框的标注图 + 一张坐标表，**先给用户确认，再动工程**。

### 6.3 再做灰盒

按坐标表在 `HudCard` 下摆灰盒：形状先按概念（圆环用圆、饰品用方），尺寸按概念比例；**不要**沿用 `hud_slot_token` 的原生比例。

### 6.4 最后才谈视觉件与空态

P0-A/F 的新美术件（`combat-hud-full-plan…` §5）与 §5 的空槽常驻显示都是独立子任务，需要用户单独授权。

---

## 7. 已知冲突与未决项（都还没动）

| 项 | 现状 | 归属 |
|---|---|---|
| QTE 翻牌卡 | `BackFace` 底板占 y 0..310、`QTEFrame` y 117..233，`FlipPanel` 是 `HudCard` 第一个子节点（画在最底层） | **用户明确说先不管**，等新造型 |
| 铜钱 | 战斗常驻显示铜钱（截图里右上角 `0`），文档 §2 要求"战斗常态不显示局内铜钱" | 待用户拍板 |
| Boss 血槽组 | `BossHealthBar` 300×50 贴屏幕顶端；`BossHealthUI` **没有头像字段**，概念要右侧头像 | 属 P0-I，需 Boss 头像数据接口 |
| 武装第 3 槽 | 天赋「巧思」+1，概念只有 2 环 | 用户口径是"有多少槽位显示多少"，具体方位待定 |
| 连击条 `ComboBuffStrip` | 是 `UltPortraitButton` 子节点，会跟着头像移动 | P1，未动 |

---

## 8. 工具侧注意事项

- `unity_capture_viewport` 在本机 **game / editor_window 都超时**，`scene` 模式报"Scene View 未打开"。要出图请用**离屏 RenderTexture**：把 `BattleHUD(Canvas)` 临时改成 `ScreenSpaceCamera` + 自建相机渲染到 1080×2160 的 RT，`ReadPixels` 存 PNG，再还原 `renderMode/worldCamera/planeDistance`。
  - `cam.cullingMask` 必须给 `~0`（给 0 会渲染出全空图）。
  - **销毁顺序**：先 `cam.targetTexture = null`，再 `DestroyImmediate(cam)`，最后 `rt.Release()`；顺序反了会报 `Releasing render texture that is set as Camera.targetTexture`。
  - Edit Mode 下 HUD 大量元件是隐藏的（槽位未获得、血条填充等），渲染出来只是静态件，不代表运行时画面。
  - `BattleHUD(Canvas)/Combat/Overlay/Dialogue/DialogueLayer/DialogueOverlay/BossPortraitFrame` 是一个 330×330、**sprite 为 null 的白色方块**，Edit Mode 常显并遮挡右下区域，截图前可临时 `SetActive(false)`、截完还原。
- 上一轮的临时图都在 `Library/Locus/tmp/hud_crops/`（scratch，不入库）：`hud_layout_after_v1.png`（被否的那版渲染）、`current_hud_before.png`（改前）、`compare_bottom.png`、`lay_*.png`（标尺裁图）、`vision_test.png` + `vision_test_answer.txt`（盲测）。

---

## 9. 一份可直接粘给新会话的开场说明

```text
先读 Locus/knowledge/plan/combat-hud-layout-handoff-20261127.md（§0 已更正，以更正版为准），
再读 plan/combat-hud-full-plan-and-p0-art-handoff-20261126.md 的 §2 §3 §5 §6 §7。

本轮要做的是：按 _art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png
把战斗 HUD 的布局重做一遍。硬口径在交接文档 §1；
上一版为什么被判"离谱"在 §4，别重走。

注意：上一轮的执行方看不见图，它写的所有"目视结论"都作废（§0.4 / §2.2）。
你要做的是真正对着图量：每个构件的**位置、大小、形状**都从图上取，
不要沿用 §4 里那版基于旧贴图原生尺寸的坐标。

动手前先问我：①被否的那版布局是撤回还是在其上改 ②坐标表先给我确认再动工程。
```
