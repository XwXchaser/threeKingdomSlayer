---
id: kd_4cdb54da-b46c-40e6-a77f-fdbaa2f30a93
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 透明底分件与生成方案（2026-11-30）

> **状态：方案稿。本文件只做拆分设计、路线与提示词准备；未调用任何生成接口、未导入 Unity、未改 prefab/场景/代码。**
> 生成前须按 §6 的提示词与 §5 的参数逐批报批；未获批准不提交。
>
> 上游交接：`plan/combat-hud-approved-crops-and-layer-generation-handoff.md`（款式选定与裁切口径）
> 裁片产物：`_art_process/Authoring/combat_hud_approved_crops_v1/`（7 张，核验见其 `crops.manifest.json`）

---

## 1. 输入：已核验的 7 张参考裁片

| # | 文件（完整路径） | 尺寸 | 说明 |
|---|---|---|---|
| 1 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop01_active_skill_action_reference.png` | 648×584 | 主动技能**动作图形**（非槽框） |
| 2 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop02_accessory_slot_reference.png` | 428×427 | 饰品**槽体**（非内部灰件） |
| 3 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop03_pause_button_reference.png` | 395×379 | 暂停键（上排左） |
| 4 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop04_defense_button_reference.png` | 387×406 | 防御键（下排左） |
| 5 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop05_ultimate_portrait_reference.png` | 448×467 | 头像框（不含大招侧弧） |
| 6 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop06_experience_orb_reference.png` | 450×465 | 经验球壳（液体未定） |
| 7 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop07_shadow_source_flame_reference.png` | 252×326 | 暗源火焰（RGBA 原样） |

前六张为 RGB 带烘焙深底（边角中位色 29–43 灰），第 7 张是 RGBA。**没有一张是可直接入 UI 的透明件。**

---

## 2. 现有落点与目标显示尺寸（HeroHUD_Zhangfei.prefab 实测）

| 模块 | 现有对象 | 现有占位图 | 画布尺寸（1080×1920 参考） |
|---|---|---|---|
| 暂停键 | `Battle.scene/PauseButton` + 子 `PauseIcon` | `hud_pause_frame.png` / `hud_pause_icon.png` | 91×93 / 38×38 |
| 防御键 | `HudCard/DefenseButton`（单 Image） | `hud_defend_shield_pixel.png` | 160×160 |
| 头像/大招 | `UltPortraitButton/PortraitFrame`、`UltBase`、`UltFill`、`Head` | `hud_portrait_frame.png`、`zhangfei_filler_base/main`、`zhangfei_head` | 130×130 |
| 经验球 | `LevelOrb`（Image + **Mask**）+ `OrbLiquid` + 文本 | `hud_orb_disc.png` / `hud_orb_liquid.png` | 43×53 |
| 主动技能/被动槽 | `ItemSlot_0..3`、`PassiveSkills/Slot_0..3` | `hud_slot_token.png` | 62×96 |
| 饰品展示槽 | **无对象** | — | 无 |
| 暗源图标 | **无 Image 字段**（`ShadowSourceBar` 运行时用纯色条 + 文本自建） | — | 条高 14 |

### 由此得到的四个硬约束

1. **经验球壳同时充当 Mask**（`LevelOrb` 上是 `Image`+`Mask`，`ShowMaskGraphic=true`）。若壳做成纯环、中心全透明，Mask 会把液体裁成环 → 必须拆成「内底圆盘（负 Mask）+ 外环装饰（不遮罩）」两件，或保留实心圆盘并把环烘进去。
2. **经验球目标只有 43×53 px**。420 px 级的静物球缩到 1/10，铆钉与纹理会糊成噪点。要按目标尺寸重画（去掉细碎装饰、放粗主轮廓），不是把参考图直接缩。
3. **槽位宽高比对不上**：主动技能槽槽位是 62×96（0.65），参考件是 648×584（1.11）。直接塞进去会横向压扁。两条路：改槽位尺寸/布局，或按 0.65 重排造型（等于重新设计）。生成先按参考比例出图，落地前必须定其中一条。
4. **成对件必须同画布同锚点**：头像外框/内填充、经验球内底/外环、饰品槽外壳/内槽内容、主动槽外壳/内槽内容，四对都要同一画布、同一中心、同一开口（内层比开口内缩 1–2 px），否则运行时叠合会露边。

---

## 3. 拆分原则

1. **只拆运行时真的需要独立的那一层**；静态件能合力一件就一件（交接 §4）。
2. **不为“以后可能要”预拆**；每次都从实际表现倒推。
3. 已经存在且已验收的内容不重做：12 件饰品图标（`Assets/Sprites/Accessories/Icons/`）、张飞头像本体（`zhangfei_head`）、技能图标（`Assets/Sprites/31Reward/icon/`）。大招填充层改为新生成（见 §4）。
4. 冷却遮罩、数字、按压反馈、禁用态、就绪脉冲全部由运行时控制，不进图。
5. 本批全部是**固定尺寸**显示，不做九宫格（模型生成的边宽很难一致，九宫格会放大缺陷）。

---

## 4. 分件表（最小必要件）

| 模块 | 件 | 内容 | 目标像素 | 出图尺寸 | 路线 | 前置/阻塞 |
|---|---|---|---|---|---|---|
| 主动技能槽 | 2 | ①外壳：扣掉中央白色动作图形，中央透空 ②内槽内容：新生成暗红内底 | 62×96（比例见 §2 约束 3） | 1024² ×2 | B | 槽位 0.65 与参考 1.11 不一致 |
| 饰品展示槽 | 2 | ①外壳：扣掉内部灰色示意件 ②内槽内容：新生成中性内底 | 无落点 | 1024² ×2 | B | 工程里没有显示它的 UI 对象（只影响落地） |
| 暂停键 | 1 | 底座＋暂停符号**整体一件，不拆** | 91×93 | 1024² | B | 落地时需禁用 `PauseIcon`，否则符号重叠 |
| 防御键 | 1 | 底座＋盾形整体 | 160×160 | 1024² | B | 单 Image，直接替换 |
| 头像/大招 | 2 | ①外框（**含大招侧弧**）②内部填充物（竖直填充层） | 130×130 | 1024² ×2 | B | 两件必须同画布同锚点（§2 约束 4） |
| 经验球 | 2 | ①内底圆盘（当 Mask）②外环＋承托＋角标座 | 43×53 | 256² ×2 | B | 两件同画布；液体不做 |
| 暗源火焰 | 1 | 图标 | 24–32 | 128² | A 优先 | 无 Image 落点，需先加图标字段 |

合计 **11 件**。不拆：大招外环以外的充能特效、经验球液体、技能图标、饰品内容图。

---

## 5. 两条技术路线

### 路线 A：从裁片派生（无生成成本）

- 做法：按背景中位色做边界面洪泛 → alpha；再做边缘去污（去掉背景色渗色）。
- 适用：主体与背景对比强、外形简单的件（暗源火焰已是 RGBA；动作图形是白对红，可用亮度派生）。
- 风险：金属暗部（贴背景灰的 20–35 区间）会被咬掉；外发光会在 alpha 上留一圈灰边。
- 判据：派生后目视无缺口、目标尺寸下边缘不脏。

### 路线 B：以裁片为参考重新生成透明件

- 做法：`/v1/images/edits`，`image[]` 只放该件裁片（+ 可选同族裁片做一致性参照），`background=transparent` 输出 PNG。
- 适用：结构复杂、需要干净对称轮廓的框体件（暂停/防御/头像框/经验球/饰品槽）以及被内容遮住、无法从裁片恢复的内槽底。
- 风险：模型会改细节（铆钉数量、边宽、开孔位置）；对称结构容易走形；描述越细越容易被“自由发挥”。
- 判据：轮廓 IoU、部件数、开孔是否保留、目标尺寸下辨识度（§7）。

**建议顺序**：先用路线 A 把零成本的那件（暗源火焰）判掉，再拿暂停/防御两件走路线 B 试水，确认模型对“对称框体”的服从度后再批量。

---

## 6. 生成参数与统一约束

| 字段 | 值 |
|---|---|
| 模型 / 接口 | `gpt-image-2.6-sunburst` / `/v1/images/edits` |
| `image[]` | 每件只放对应裁片（1 张）；**不放**整屏概念图，避免把布局和示例图标带进来 |
| `n` | 1 |
| `size` | 方形件 **1024×1024**；带侧弧或长条件允许 **1536×1024 / 1024×1536**，避免主体贴边被切。落盘按 §4 目标像素的 3–6 倍缩 |
| `quality` | `max` |
| `input_fidelity` | **不发送**（同路由与 `quality=max` 同发有稳定 502/503 记录） |
| `background` | `transparent`（**不保证被执行**，见 §6.1） |
| 提交前探针 | 每批先 `GET /v1/models`（零计费）确认模型在列表；不在就停 |
| 自动重试 | 0；失败保留响应与错误码后汇报（重试规则见 §6.2） |

统一约束（每条提示词都要带）：

- 只重绘该件本身；不改比例、不改朝向、不改装饰数量与位置。
- 背景完全透明（主体外 alpha=0）；不要地面、投影、环境光、外发光、光晕、暗角。
- 不要文字、编号、标签、水印、边框线、棋盘格、九宫格参考线。
- 不要 3/4 视角、侧视、透视、倾斜；正面平视、居中。
- 不要模糊、噪点、喷绘渐变、塑料高光；保持原图的硬边与色块。

### 6.1 路由与后端（抄自 `skill/gpt-image-generation.md` §226–230）

- 该接口是**多后端路由**：G1/G2 会执行 `background=transparent` 并返回原生 RGBA；**B 后端一定返回无 alpha 的 RGB（color_type=2）**，且不执行透明。
- **判定**：读 PNG `color_type` + 看响应是否回显 `background` 字段。`color_type=2` 即判 B 后端。
- **处置**：拿到 B 时**不要连发**（同时段大概率仍是 B），隔 ≥10 分钟再试；不要堆「禁止棋盘格」类提示词补救（实测无效）。
- Alpha 最大值 254 **不算失败**；要看主体内部是否大面积半透明、边缘是否污染。

### 6.2 失败处置

| 错误 | 含义 | 处置 |
|---|---|---|
| 400 | 参数/内容问题 | 保留响应正文再判断，不盲改参数 |
| 502 / 503 / 504 | 上游路由故障（不是内容拦截） | 不改词、不立即重发；等 ≥10 分钟，人工触发一次 |
| 连续两次 503 | 上游持续不可用 | 本件改成「不透明底 + 键控」路线或改期 |

- 同一件**一天最多 2 次手动重试**，每次记 request id。
- 成本：`gpt-image-2.6-sunburst` 每张 1024² 约 **7024 image tokens**（2.5 约 1756，约 4 倍）；每批先数件数再提交。

---

## 7. 逐件提示词

> 每条都须在提交前原样展示；这里的文本即候选文本，改动后需重新报批。

### 7.1 暂停键（整体，不拆）

**中文正向**
```
以图1中左侧暂停按钮为唯一造型依据，重绘整枚按钮（底座与暂停符号一体）：外圈金属包边、内凹底槽、四角固定铆钉与边缘缺口，以及中央两条竖杠组成的暂停符号。保持图1的正视角度、圆形比例、包边层数、铆钉位置，以及符号的宽度比例、圆角与斜切端头、两条竖杠的间距全部一致。符号与底座是同一枚按钮的一体关系，必须画在同一张图里；不要拆成两张、不要漏画符号。主体居中，四周留出约 6% 空白。除按钮本身外画面其余区域完全透明。
```
**English positive**
```
Using image 1's left pause button as the sole design reference, redraw the whole button with its base and pause glyph as one piece: the outer metal rim, the recessed inner well, the four corner rivets and edge notches, and the two-bar pause glyph in the center. Keep image 1's front view, circular proportion, rim layering and rivet positions, and match the glyph's width ratio, its rounded and beveled ends and the gap between the two bars. The glyph and the base belong to one button and must be drawn in the same image; do not split them and do not omit the glyph. Center the subject with about 6% empty margin. Everything outside the button must be fully transparent.
```
**负向（中）**：符号与底座分开成两张、漏画暂停符号、符号偏移或尺寸改变、额外铆钉、装饰增多或减少、非对称、椭圆变形、3/4 视角、侧视、透视、地面、投影、外发光、光晕、暗角、背景色、棋盘格、九宫格线、文字、数字、模糊、噪点、渐变喷绘、塑料反光、主体被裁切
**Negative (EN)**: glyph and base split into two images, missing pause glyph, shifted or resized glyph, extra rivets, added or removed ornaments, asymmetry, ellipse distortion, three-quarter view, side view, perspective, floor, cast shadow, outer glow, halo, vignette, background color, checkerboard, nine-slice guides, text, numbers, blur, noise, airbrushed gradient, plastic specular, cropped subject

### 7.2 防御键（整体）

**中文正向**
```
以图1中左下防御按钮为唯一造型依据，重绘整枚按钮：外圈盾形包边、内层盾面、中央盾徽、边缘铆钉与底托。保持图1的正视角度、盾形比例、包边层数、盾徽位置与铆钉数量一致。主体居中，四周留出约 6% 空白，其余区域完全透明。这是按下的基态，不要画按下变形、高亮或发光。
```
**English positive**
```
Using image 1's lower-left defense button as the sole design reference, redraw the whole button: the shield-shaped outer rim, the inner shield face, the central emblem, the edge rivets and the base plate. Keep the same front view, shield proportion, rim layering, emblem placement and rivet count as image 1. Center the subject with about 6% empty margin; everything else fully transparent. This is the resting state: no pressed deformation, no highlight, no glow.
```
**负向（中/EN）**：按下变形、高亮、发光、光晕、剑、长枪、其它武器、文字、数字、额外铆钉、非对称、椭圆变形、3/4 视角、透视、地面、投影、背景色、模糊、噪点、渐变喷绘、被裁切
**Negative (EN)**: pressed deformation, highlight, glow, halo, sword, spear, other weapons, text, numbers, extra rivets, asymmetry, ellipse distortion, three-quarter view, perspective, floor, cast shadow, background color, blur, noise, airbrushed gradient, cropped

### 7.3 头像框·外框（含大招侧弧）

**中文正向**
```
以图1左侧头像框为唯一造型依据，重绘外框组件整体：方形头像框主体（外圈包边、四角护角、四边装饰节奏）+ 位于框一侧的大招侧弧（弧形能量轨与它的连接件）。侧弧的起止位置、外扩幅度、粗细与框的连接关系按图1还原，不要省略、不要另加第二条弧。中央头像开口保持空的透光（不要画人物、不要画填充色块）。正面平视、居中，四周留出约 6% 空白，其余透明。
```
**English positive**
```
Using image 1's left portrait frame as the sole reference, redraw the frame assembly as a whole: the square portrait frame (outer rim, four corner guards, matching decorative rhythm on each side) plus the ultimate side arc on one side (its curved energy rail and the connector that joins it to the frame). Reproduce the arc's start and end, its outward reach and thickness, and how it attaches to the frame; do not omit it and do not add a second arc. Keep the portrait opening empty and see-through (no character, no fill block). Front view, centered, about 6% margin, everything else transparent.
```
**负向（中）**：人物、头像、脸、内部填充色块、充能液体、第二条弧、弧缺失或断开、弧与框分离、文字、数字、进度条、额外装饰、非对称、变形、3/4 视角、透视、地面、投影、外发光、背景色、棋盘格、模糊、噪点、被裁切
**Negative (EN)**: character, portrait, face, inner fill block, charge liquid, second arc, missing or broken arc, arc detached from frame, text, numbers, progress bar, extra ornaments, asymmetry, distortion, three-quarter view, perspective, floor, cast shadow, outer glow, background color, checkerboard, blur, noise, cropped

### 7.4 头像框·内部填充物（大招填充层）

**中文正向**
```
以图1头像框内部区域为唯一造型依据，单独重绘这一层填充物：一块自下而上竖直填充的色块，轮廓与头像框内开口完全吻合（四周内缩 1–2 px，避免叠在框边上），顶部保持一条清晰的水平分界线，颜色取图1内部同一套朱红／暗金色调，纯色块硬边。不要画外框、侧弧或任何装饰。居中，其余完全透明。
```
**English positive**
```
Using image 1's portrait opening as the sole reference, redraw only this fill layer: a block that fills vertically from the bottom up, whose outline matches the frame opening exactly (inset 1–2 px on all sides so it never overlaps the frame), with one clean horizontal boundary at the top, coloured in the same deep red and muted gold as image 1's interior, flat hard-edged blocks. Do not draw the frame, the side arc or any ornament. Centered; everything else fully transparent.
```
**负向（中）**：外框、侧弧、装饰、横向或斜向填充、渐变雾、外发光、溢出内开口、圆形或异形轮廓、文字、数字、阴影、背景色、模糊、噪点、被裁切
**Negative (EN)**: frame, side arc, ornaments, horizontal or diagonal fill, gradient haze, outer glow, spilling outside the opening, round or irregular outline, text, numbers, cast shadow, background color, blur, noise, cropped

### 7.5 经验球·内底圆盘

**中文正向**
```
以图1中左侧经验球为唯一造型依据，只重绘球体内部的底圆盘：实心圆盘、边缘一圈内凹的承托环，颜色取图1球内暗金色液面之下的底盘色调。圆盘必须完整闭合、无镂空。正面平视、居中，直径占画幅约 80%，其余透明。不要画外圈的包边、角标或液体。
```
**English positive**
```
Using image 1's left experience orb as the sole reference, redraw only the inner base disc: a solid disc with a shallow recessed ring at its edge, colored like the plate beneath the orb's liquid in image 1. The disc must be fully closed with no holes. Front view, centered, diameter about 80% of the canvas, everything else transparent. Do not draw the outer rim, the badge or any liquid.
```
**负向（中/EN）**：镂空、开孔、外圈包边、角标、液体、液面、发光、文字、数字、刻度、透视、倾斜、椭圆、投影、背景色、模糊、噪点、被裁切
**Negative (EN)**: holes, cut-outs, outer rim, badge, liquid, liquid surface, glow, text, numbers, ticks, perspective, tilt, ellipse, cast shadow, background color, blur, noise, cropped

### 7.6 经验球·外环与承托

**中文正向**
```
以图1中左侧经验球为唯一造型依据，重绘球体的外环装饰与承托：外圈金属包边、顶部与底部的承托爪、右侧的小角标座。环体是闭合的空心环，中心完全透明，环宽约为外径的 12%。保持图1的层数、装饰位置与配色；正面平视、居中，外径占画幅约 85%，其余透明。
```
**English positive**
```
Using image 1's left experience orb as the sole reference, redraw its outer ring and mounts: the metal rim, the top and bottom mounting claws, and the small badge seat on the right. The ring is a closed annulus with a fully transparent center; ring width about 12% of the outer diameter. Keep the same layering, ornament placement and palette as image 1. Front view, centered, outer diameter about 85% of the canvas, everything else transparent.
```
**负向（中/EN）**：实心圆盘、中心填充、液体、液面、角标文字、数字、额外装饰、非对称、变形、3/4 视角、透视、投影、外发光、背景色、模糊、噪点、被裁切
**Negative (EN)**: solid disc, filled center, liquid, liquid surface, badge text, numbers, extra ornaments, asymmetry, distortion, three-quarter view, perspective, cast shadow, outer glow, background color, blur, noise, cropped

### 7.7 饰品展示槽·外壳（扣掉内部灰件）

**中文正向**
```
以图1中左侧饰品槽为唯一造型依据，重绘槽体外壳：外圈包边、内凹承托、边缘铆钉与底部小挂钩。把槽内那个灰色示意物件彻底去掉：槽内不画任何内容物、不填底色，中央保持完全透明。保持图1的正视角度、比例、包边层数与装饰位置。正面平视、居中，四周留出约 6% 空白，其余透明。
```
**English positive**
```
Using image 1's left accessory slot as the sole reference, redraw the slot shell: the outer rim, the recessed mount, the edge rivets and the small hook at the bottom. Completely remove the grey placeholder object that sits inside the slot: draw no content inside it, fill no colour, and keep the center fully transparent. Keep image 1's front view, proportion, rim layering and ornament placement. Front view, centered, about 6% margin, everything else transparent.
```
**负向（中）**：槽内灰色物件、任何内容物、内底填充、文字、数字、额外铆钉、装饰增减、非对称、变形、3/4 视角、透视、地面、投影、外发光、背景色、模糊、噪点、被裁切
**Negative (EN)**: grey placeholder inside the slot, any content, inner backing fill, text, numbers, extra rivets, added or removed ornaments, asymmetry, distortion, three-quarter view, perspective, floor, cast shadow, outer glow, background color, blur, noise, cropped

### 7.8 饰品展示槽·内槽内容（新生成）

**中文正向**
```
新生成一块饰品槽的内槽内容：略小于槽开口的实心底板，边缘一圈内凹承托，中央略深，颜色取深褐／暗铁灰的中性暗部，纯色块硬边、无渐变无高光。外形必须与外壳开口吻合（四周内缩 1–2 px），方形或圆角方形均可但边缘必须干净闭合。居中，除这块底板外画面完全透明。不要画外壳、包边、铆钉或挂钩。
```
**English positive**
```
Create a new inner-slot backing for an accessory slot: a solid plate slightly smaller than the slot opening, with a shallow recessed ring at its edge and a slightly deeper center, in neutral dark brown and dark iron grey, flat hard-edged blocks with no gradient and no specular. Its outline must match the shell opening (inset 1–2 px on all sides); square or slightly rounded square is fine, but the edge must be clean and closed. Centered; everything except this plate must be fully transparent. Do not draw the shell, rim, rivets or hook.
```
**负向（中）**：外壳、包边、铆钉、挂钩、槽内实物、饰品、刀剑、文字、数字、装饰花纹、渐变、高光、发光、溢出开口、背景色、模糊、噪点、被裁切
**Negative (EN)**: shell, rim, rivets, hook, actual accessory inside, weapons, text, numbers, ornament pattern, gradient, specular, glow, spilling outside the opening, background color, blur, noise, cropped

### 7.9 主动技能槽·外壳（扣掉中央动作图形）

**中文正向**
```
以图1中右侧主动技能槽为唯一造型依据，重绘槽体外壳：外圈包边、内凹承托、边缘装饰与缺口。把槽中央的白色斜向动作图形彻底去掉，同时不要保留它底下的红色内衬：中央保持完全透明的透空。保持图1的正视角度、比例、包边层数与装饰位置。正面平视、居中，四周留出约 6% 空白，其余透明。
```
**English positive**
```
Using image 1's right active-skill slot as the sole reference, redraw the slot shell: the outer rim, the recessed mount, the edge ornaments and notches. Completely remove the white diagonal action figure in the middle, and do not keep the red backing behind it: the center must stay fully transparent. Keep image 1's front view, proportion, rim layering and ornament placement. Front view, centered, about 6% margin, everything else transparent.
```
**负向（中）**：白色动作图形、任何技能图标、红色内衬、内底填充、文字、数字、额外装饰、装饰增减、非对称、变形、3/4 视角、透视、地面、投影、外发光、背景色、模糊、噪点、被裁切
**Negative (EN)**: white action figure, any skill icon, red backing, inner fill, text, numbers, extra ornaments, added or removed ornaments, asymmetry, distortion, three-quarter view, perspective, floor, cast shadow, outer glow, background color, blur, noise, cropped

### 7.10 主动技能槽·内槽内容（新生成）

**中文正向**
```
新生成一块主动技能槽的内槽内容：略小于槽开口的实心底板，颜色取暗红／砖红，边缘一圈内凹，中央平整，纯色块硬边、无渐变、无高光、无图标。外形必须与外壳开口吻合（四周内缩 1–2 px），边缘干净闭合。居中，除这块底板外画面完全透明。不要画外壳、包边或任何图形。
```
**English positive**
```
Create a new inner-slot backing for an active-skill slot: a solid plate slightly smaller than the slot opening, in dark red and brick red, with a shallow recessed ring at its edge and a flat center, hard-edged flat blocks with no gradient, no specular and no icon. Its outline must match the shell opening (inset 1–2 px on all sides) and stay clean and closed. Centered; everything except this plate must be fully transparent. Do not draw the shell, rim or any figure.
```
**负向（中）**：动作图形、技能图标、外壳、包边、装饰、渐变、高光、发光、溢出开口、文字、数字、背景色、模糊、噪点、被裁切
**Negative (EN)**: action figure, skill icon, shell, rim, ornaments, gradient, specular, glow, spilling outside the opening, text, numbers, background color, blur, noise, cropped

### 7.11 暗源火焰

优先走路线 A：现有 RGBA 裁片已带 alpha，只需判缩小辨识。
若判不合格，重画提示词：

**中文正向**
```
以图1中的红橙色火焰为唯一造型依据，重绘同一枚火焰图标：同样的火舌数量、同样的内焰与外焰分界、同样的底部缺口。把细碎的火星与边缘碎屑去掉，只保留能在大幅缩小后仍然可读的主轮廓；纯色块、硬边，不做体积光。火焰居中，占画幅约 75%，其余透明。
```
**English positive**
```
Using the red-orange flame in image 1 as the sole reference, redraw the same flame icon: same number of tongues, same inner/outer flame separation, same notch at the base. Remove the tiny sparks and edge debris and keep only a main silhouette that stays readable when heavily downscaled; flat blocks, hard edges, no volumetric light. Center the flame at about 75% of the canvas; everything else transparent.
```
**负向（中/EN）**：额外火星、烟雾、光晕、体积光、射线、爆炸、文字、多个火焰、渐变喷绘、模糊、半透明雾、背景色、被裁切
**Negative (EN)**: extra sparks, smoke, halo, volumetric light, rays, explosion, text, multiple flames, airbrushed gradient, blur, translucent haze, background color, cropped

---

## 8. 验收（可量测，不靠感觉）

1. **透明**：四角 8×8 区域 alpha 全 0；主体外 2 px 环 alpha ≤ 8。
2. **轮廓**：与裁片派生的粗掩码做 IoU，≥ 0.90（火焰 ≥ 0.85，它本来就细）。
3. **部件数**：连通域数与该件设计一致 —— 暂停整体 1（符号与底座连通）、防御 1、头像外框 1（含侧弧，中央 1 个开孔）、头像填充 1、球外环 1（环形）、球内底 1（实心）、饰品外壳 1（中央开孔）、饰品内底 1、主动外壳 1（中央开孔）、主动内底 1、火焰 1。
4. **比例**：宽高比与裁片相差 ≤ 3%。
5. **配色**：与裁片主色中位色差 ΔE ≤ 8。
6. **缩小辨识**：缩到 §4 的目标像素后，1:1 目视仍能读出结构（暂停可读为暂停、盾可读为盾、球可读为球）。
7. **落盘记录**：每件记录源裁片、输出 SHA-256、尺寸、生成参数与请求/响应归档路径。
8. **无平白矩形**：主体内不得出现「填充率 ≥0.95 且面积 ≥ 主体 3%」的单色矩形块（暂停键那两条纯白矩形就是典型）；符号类细节要有倒角/明暗，不能是硬边纯色块。
9. **符号比例**：关键细节相对主体 bbox 的占比要与裁片相差 ≤10%（参考暂停符号 111×127、按钮 371×355 ⇒ 29.9% × 35.8%）。
10. **主体占比**：记录生成件主体 bbox 占画布比例；落地时按**主体 bbox** 归一化，不按整张画布铺满（生成件留白通常比概念板大）。
11. **后端判定**：`color_type=6` 且四角 alpha=0 才算透明成功；`color_type=2` 直接判失败（B 后端），不进验收。

---

## 9. 批次与顺序

| 批次 | 内容 | 成本 | 目的 |
|---|---|---|---|
| 0 | 暗源火焰缩小辨识（现有 RGBA 直接缩） | 0 | 先把零成本那件判掉 |
| 1 | 暂停整体 + 防御整体 | 生成 | 试水模型对“对称框体+开孔”的服从度，决定后续是否值得批量 |
| 2 | 头像外框（含侧弧）+ 内部填充物 | 生成 | 成对件同画布同锚点 |
| 3 | 经验球内底 + 外环 | 生成 | 成对件；需按 43×53 重画粗轮廓 |
| 4 | 主动技能槽外壳 + 内槽内容 | 生成 | 扣图标后中央应彻底透空 |
| 5 | 饰品槽外壳 + 内槽内容 | 生成 | 生成可做；显示位置待补 |
| 6 | 暗源火焰重画（仅当批次 0 判不合格） | 生成 | 备选 |

每批提交前先跑零成本 `GET /v1/models` 探针；失败按 §6.2 处置，不连发。

---

## 10. 已定与待定

**已定（用户 2026-11-30）**：暂停键不拆（1 件整体）；经验球拆内底+外环；头像框**含大招侧弧**，且外框与内部填充物分两件输出；主动技能槽与饰品槽都要把内部内容扣掉，并新生成内槽内容。

**仍需定（不影响先出图，影响落地）**：

1. 主动技能槽位是否改成参考比例（现 62×96=0.65，参考 1.11）？不改就得按 0.65 重排造型。
2. 饰品槽将来放在哪个界面、多大？工程里目前没有显示它的 UI 对象——只影响落地，不影响生成。
3. 经验球内底直径与外环内径的配合（建议内底 = 内径 −1 px，避免叠影）。
4. 暗源火焰先直接缩现有 RGBA 还是重画（批次 0 先量再决定）。

---

## 11. 已知问题对照（2026-11-30 复查；来源 `memory/known-issues.md`、`skill/gpt-image-generation.md`、`skill/session-image-payload-discipline.md`）

### 11.1 与既有规则冲突 / 原方案漏写（已修正到 §6.1、§6.2、§8）

| 来源 | 既有规则 | 对方案的修正 |
|---|---|---|
| `skill/gpt-image-generation.md` §226–230 | 接口是多后端：G1/G2 执行透明，**B 后端一定返回无 alpha 的 RGB**，且拿到 B 时不该连发 | 新增 §6.1（判定 color_type + 等待策略）；§8 第 11 条 |
| 同文件 §692 | 502/503/504 是**上游路由故障**，不是内容拦截 | 新增 §6.2（不改词、等 ≥10 分钟、一天最多 2 次手动重试） |
| 同文件 §231 | 模型可用性每天会变，`GET /v1/models` 零计费 | 每批提交前探针（§6 表新增行） |
| 同文件 §192 + 2026-11-06 复检 | 项目统一 `quality=max`；2.6 每张约 7024 image tokens（2.5 约 1756） | §6.2 增加成本行 |
| 同文件 §224 | Alpha 最大值 254 不算失败，要看主体半透明与边缘污染 | §8 第 11 条 |
| `skill/session-image-payload-discipline.md`、`known-issues` #8/#9 | 单请求体上限 128 MB；截图内联会把会话跑废；被判敏感会永久卡死 | 验收图**只写盘 + 脚本统计**，不读进对话 |
| `known-issues` #22 | `DefenseButton.SetMuted` 会把图标压成 `_unavailableColor`（0.6 灰） | 新图在静音/不可用态的观感列入实机验收 |

### 11.2 本次新踩的坑（已固化进方案）

1. **UGUI `Image` 没有 sprite 会渲染成纯色方块**：暂停键的白色块就是我把 `PauseIcon.sprite` 置空造成的（38×38 白方块）。
   ⇒ 部署规则：**隐藏某一层一律 `SetActive(false)`，禁止把 sprite 置空**。
   已修：`PauseIcon` 恢复 `hud_pause_icon.png` + GameObject 停用。
2. **"平白矩形"能通过机器验收**：暂停键烘入的两条 106×357 / 100×357 纯白矩形（填充率 0.99/1.00、比参考大 16%），在四角/连通域/宽高比/ΔE 上全部合格，但人眼一眼看出是贴上去的白板。⇒ §8 新增第 8、9 条。
3. **生成件留白比概念板大**：参考裁片主体占 94%（371/395），生成件只有 81%（831/1024）。直接按 RectTransform 铺满会整体偏小 ⇒ §8 第 10 条（按主体 bbox 归一化）。
4. **成对件对位**：外框 954×992、填充物若只占画布 60%，直接叠会偏；落地时必须按主体 bbox 归一化后再对位。

### 11.3 核对后**当前不成立**的旧问题

- `known-issues` 第 14 轮记录「场景里有两个 FrontItemBar」：实测现在 prefab 1 个、场景 1 个，重复已消失。接槽位美术前仍建议用 `FrontItemBar.ResolveForSkills()` 校验一次。
- `DefenseButton._availableColor` 实测为纯白（正常态不染色），只有静音/不可用时才压到 0.6 灰。

### 11.4 记账

| 批次 | 件 | 结果 | 耗时 | image tokens |
|---|---|---|---|---|
| 1 | 暂停键（整体） | 200 / 已验收 | 109.3 s | 7024 |
| 1 | 防御键（整体） | 200 / 已验收 | 60.4 s | 7024 |
| 2 | 头像外框（含侧弧） | 200 / 待验收 | 44.0 s | 7024 |
| 2 | 内部填充物 | 503 ×4（`upstream_unavailable`，1.6–4.3 s 快速失败） | 2.4 / 1.6 / 4.3 / 1.6 s | 0 |

> 填充件的四次失败与「外框成功」逐字段对比：**model / size / quality / background / output_format / n / 参考图 sha256 全部相同，只有 prompt 不同**；服务端回包 `param` 为空，属 upstream_unavailable，非参数校验错误。
>
> **E1 实验（同一 prompt、同一参考图，只去掉 `background=transparent`）：仍然 503（1.42 s）** ⇒ 透明参数不是原因，参数假设排除；剩余变量只剩 prompt 请求内容（“画一块几乎无细节的纯色平板”）。

## 12. 产物路径

- 裁片：`_art_process/Authoring/combat_hud_approved_crops_v1/`（7 张 + `crops.manifest.json` + 对照图）
- 生成件：`_art_process/Authoring/combat_hud_transparent_v1/<job>/`；审计原图与 request/response/status 在 `C:/Users/Administrator/Pictures/gptGen/combat_hud_transparent_v1/<job>/`
- 初检：`_art_process/Authoring/combat_hud_transparent_v1/_check/`（`batch1_check.json`、`batch2_check.json` 与对照图）
- 提交脚本：`Tools/visual_brief/submit_combat_hud_transparent_batch{1,2}.py`、`check_combat_hud_transparent_batch{1,2}.py`、`crop_combat_hud_approved_crops_20261130.py`、`hud_batch0_flame_scale_check.py`
- 提示词真源：`Tools/visual_brief/prompts/combat_hud_*.{txt,cn.txt,negative.txt}`
