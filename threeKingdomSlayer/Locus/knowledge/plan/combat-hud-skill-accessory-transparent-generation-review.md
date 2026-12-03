---
id: kd_cbef9395-858e-475a-be8a-8dec0c5def3c
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 技能键与饰品框｜透明成品生成方案（待审批）

> **执行状态更新｜2026-12-02**：技能键外壳和饰品槽外壳均已生成，用户已目视验收；现已接入 `Assets/Scenes/Battle.scene` 的主动技能槽 0–1 和被动／饰品槽 0–3。仅改场景实例，未改 Prefab 用途；视觉内底未制作，保留旧底面并用按开口派生的白色透明技术遮罩适配。导入 Sprite、场景重新打开验证、Play Mode 临时逻辑自检及未覆盖范围见 `plan/combat-hud-transparent-assets-handoff-20261130.md` 顶部。技能件 `.../skill_slot_shell_retry1/combat_hud_skill_slot_shell_v1_retry1.png`，SHA-256 `aad2a8ff22af4b64d6b6098f9e50aab1cdddc2026c2ff08de923a868f3bbf142`；饰品件 `.../accessory_slot_shell_v1/combat_hud_accessory_slot_shell_v1.png`，SHA-256 `8953632ceffd6b173192d6f2cf40d41378e645e92e63dd286f8f886d29b99979`；两者均位于 `_art_process/Authoring/combat_hud_transparent_v1/`。饰品图四角 8×8 中有 1 个 Alpha=1 像素的技术记录保留，用户的目视验收不等于该像素已被修改。
>
> 下文为生图前历史审批文本，原始“尚未生成／待确认”状态不覆盖本条。下一项经验球透明外环方案和图片上传节约规则见 `plan/combat-hud-image-workflow-and-experience-orb-generation-review-20261202.md`。

> 状态：仅准备方案与提示词，未调用图片生成接口，未修改或部署 Unity 资产。生成调用需用户单独明确批准；本方案的四件和两阶段安排是提案，不自动授权内底制作、后处理或部署。

## 1. 目标与范围

- 为主动技能键和饰品展示槽各制作可叠装的透明素材：外壳、内底各一件，共 **4 件**。运行时技能图标、饰品物件图标及文本／冷却等保持独立，不烘进槽体。
- 技能键：去掉参考裁片中原来的白色动作／技能图形，产物不包含任何技能图标。参考图来自用户选中动作图形的那张右侧技能槽；**用户此前只明确选了图形方向，没有明确选定整套右侧槽框**，因此以该槽框为本次候选造型参考须由用户确认，不能描述为已验收槽框。
- 饰品槽：沿用用户选定的左侧槽体方向，去掉灰色示意物，不制作具体饰品物件图标。
- 外壳：外围与中央开口真透明，仅保留外缘／承托等静态造型。内底：单独制作可贴合开口的无图标底片。最终外壳和内底必须以实际叠合结果为准，不声称模型自然能像素级对齐。
- 两对槽可分别复用，图片不包含运行时技能／装备状态、图标、冷却或数字；保留现有游戏逻辑。饰品槽目前未核实到战斗 HUD 的既有展示对象，部署需另议，不能仅通过导入图片完成。
- 当前场景 `Assets/Scenes/Battle.scene` 的前两个主动技能槽实测约为 121×121、130×130 Canvas 单位，并非旧方案仅按 Prefab 62×96 推导的窄条；这里只是场景目标预览基准，不预先修改槽尺寸、数量或布局，也不将其等同屏幕像素。

## 2. 参考图与职责

每次只上传一张，整屏概念图仍为 HUD 画风权威，但本批为保持已选款式的局部形体，拟不上传整屏图，不从旧 G1／六框体取参考。

### 2.1 技能外壳参考

- 文件：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop01_active_skill_action_reference.png`
- 648×584，RGBA 容器但 Alpha 恒为 255；深色审阅背景**不属于成品**。
- SHA-256：`604cf1681c060e7cfa3e5ec35759c139feb5331f83fc7ce9b1f18718b47f5e75`；2026-11-30 manifest 核对相同。
- 职责：仅供拟议的右侧技能键外壳造型、轮廓、材质、颜色及布局参考。中央白色动作图形是需删除的示意内容，不复制、不提取、不给其绑定具体技能；外壳款式仍待用户确认。

### 2.2 饰品外壳参考

- 文件：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop02_accessory_slot_reference.png`
- 428×427，RGBA 容器但 Alpha 恒为 255；深色审阅背景**不属于成品**。
- SHA-256：`9bd6ccc83033726377acc59177e315530f96e00c6a3fb8c3c95baea53e90f60f`；2026-11-30 manifest 核对相同。
- 职责：用户选定的左侧饰品槽主方案，作为槽形、边缘、承托及配色的唯一直接输入；灰色示意物不复制。

### 2.3 内底参考

- 技能内底只参考**经用户目视确认的本批技能外壳**；饰品内底只参考**经用户目视确认的本批饰品外壳**。这些文件尚不存在，后续提供准确路径与 SHA-256 供用户确认。
- 参考职责只限同一个外壳的中心开口、形状、相对位置和尺寸；只输出内底，不重画外壳。
- 色彩方向以用户同意的各原始参考为准：技能键暗红／砖红，饰品槽深褐／暗铁灰；具体颜色属于本次提案，成品仍须对照确认。
- 文字无法保证开口像素精确一致，即使单独生成出内底，也需要后续按外壳开口进行必要的对位／规整并做叠合验收。若实际开口或配色需要改变提示词，重新提交中英词及参数审批；不自动改用派生、覆盖或重试。

## 3. 分件及批次

| 阶段 | 件 | 图像请求 | 说明 |
|---|---|---:|---|
| 第一阶段 | A1 技能外壳、B1 饰品外壳 | 2 次，每次 1 张 | 各自使用 §2.1／§2.2 对应裁片；分别检查并由用户目视确认。 |
| 第二阶段 | A2 技能内底、B2 饰品内底 | 拟 2 次，每次 1 张 | 以前一阶段实际确认的外壳为唯一图片参考；具体输入哈希待确认后再报批。 |

第二阶段也可改为从已确认外壳开口本地派生，但这是一项**备选方案，不是已定**；颜色、制作方法和是否派生需用户另行批准。前次头像中央填充曾连续 5 次收到 503；不能因此断言内底生成必然失败，也不能推断原因。

以下是四件各自的中英文正向与负向提示词。中文用于审阅，实际按历史接口脚本将各件**英文正向＋英文负向**拼接为一次请求的 `prompt`，不假定有独立 negative-prompt 字段。第一阶段只使用 A1 与 B1。

## 4. 第一阶段 A1｜主动技能键外壳

### 中文正向

```text
使用图1中完整的技能槽作为唯一直接造型参考，重绘一件独立的技能键外壳。尽可能保持参考中的正面轮廓、宽高比例、外缘层次、承托结构、边缘装饰、缺口位置、材质和色彩，不换成另一种按钮造型。

彻底移除中央白色斜向动作图形和它背后的红色内槽面；不要留下白色残迹、斩击、武器或任何其他技能图案。中央留出与槽形相匹配的完整开口，开口内部是真正透明，不画底色，供之后独立叠加内底与可替换的技能图标。保留属于外壳边缘的包边和承托，不要为了挖空而破坏外壳轮廓。

只画一件外壳，正面平视、主体居中，四周保留适当透明安全边；主体外以及中央开口均为真正透明。保持参考的战斗 HUD 材质和清晰的形体层次，不画人物、文字或数字。
```

### 中文负向

```text
白色动作图形、原有技能图标、任何技能符号、斩击、武器、人物、内槽红底、中央实心填充、图标残影、额外槽体、多个方案、额外或缺失的装饰、改变主体比例、变形、斜视、透视、主体裁切、投影、外发光、光晕、彩色背景、棋盘格、九宫格线、文字、数字、水印、模糊、噪点、塑料质感。
```

### English positive

```text
Use the complete skill slot in image 1 as the sole direct design reference and redraw one isolated skill-button shell. Match the reference's front-facing silhouette, aspect ratio, layered outer rim, support structure, edge ornaments, notches, material, and palette as closely as practical; do not replace it with a different button design.

Completely remove the white diagonal action figure in the center and the red inner backing behind it. Leave no white traces, slash, weapon, or any other skill imagery. Leave a complete opening that follows the slot shape; the opening itself must be genuinely transparent, with no backing color, so a separate backing and a replaceable skill icon can be overlaid later. Retain the edging and support that belong to the shell; do not damage the outer silhouette to create the opening.

Draw exactly one shell, front view, centered, with a reasonable transparent safety margin. Both the region outside the shell and the central opening must be genuinely transparent. Preserve the reference's combat HUD material and readable structural layering. Do not draw characters, text, or numbers.
```

### English negative

```text
white action figure, original skill icon, any skill symbol, slash, weapon, character, red inner backing, solid center fill, icon residue, extra slot, multiple alternatives, added or missing ornaments, changed subject proportions, distortion, angled view, perspective, cropped subject, cast shadow, outer glow, halo, colored background, checkerboard, nine-slice guides, text, numbers, watermark, blur, noise, plastic material.
```

## 5. 第一阶段 B1｜饰品展示槽外壳

### 中文正向

```text
使用图1中的饰品槽作为唯一直接造型参考，重绘一件独立的饰品展示槽外壳。尽可能保持参考中主槽的正面轮廓、宽高比例、外缘层次、承托结构、边缘装饰及其位置、材质和配色，不换成另一种槽体造型。

彻底移除槽内灰色示意物件，不画任何饰品或其他内容；把用于承载物件的中央区域留成完整的透明开口，不填内底。保留属于外壳的边缘、承托与装饰，外壳应形成与参考相同的完整结构；后续独立叠加内底和可替换的真实饰品图标。

只画一件外壳，正面平视、主体居中，四周保留适当透明安全边；主体外以及中央开口均为真正透明。保持参考的战斗 HUD 材质和形体层次，不画文字或数字。
```

### 中文负向

```text
灰色示意物、饰品物件、任何槽内内容、内底填充、中央实心、额外槽体、多个方案、额外或缺失的装饰、改变主体比例、变形、斜视、透视、主体裁切、投影、外发光、光晕、彩色背景、棋盘格、九宫格线、文字、数字、水印、模糊、噪点、塑料质感。
```

### English positive

```text
Use the accessory slot in image 1 as the sole direct design reference and redraw one isolated accessory-display slot shell. Match the main slot's front-facing silhouette, aspect ratio, layered rim, support structure, edge ornaments and their positions, material, and palette as closely as practical; do not substitute a different slot design.

Completely remove the grey placeholder object from the slot and do not draw any accessory or other content. Leave the central content area as a complete transparent opening, without an inner backing. Retain the edges, supports, and ornaments that belong to the shell, preserving the complete structure of the reference; a separate backing and replaceable real accessory icon will be overlaid later.

Draw exactly one shell, front view, centered, with a reasonable transparent safety margin. Both the region outside the shell and the central opening must be genuinely transparent. Preserve the reference's combat HUD material and structural layering. Do not draw text or numbers.
```

### English negative

```text
grey placeholder object, accessory object, any content inside the slot, inner backing fill, solid center, extra slot, multiple alternatives, added or missing ornaments, changed subject proportions, distortion, angled view, perspective, cropped subject, cast shadow, outer glow, halo, colored background, checkerboard, nine-slice guides, text, numbers, watermark, blur, noise, plastic material.
```

## 6. 第二阶段 A2｜技能槽内底（草案，待确认实际外壳后再报批）

### 中文正向

```text
图1是一枚已经确认造型的技能键透明外壳，只用来判断中央开口的位置、形状、尺寸和画布坐标。请单独制作一片放在该开口后面的技能槽内底，不要重画外壳。

内底是一块没有技能图形的完整底片，轮廓和开口吻合，按图1画布与开口的位置对齐；颜色使用暗红／砖红方向，保留与战斗 HUD 槽体协调的简洁材质。内底的边缘应能被外壳自然遮住，避免透出缝隙或溢到外框装饰上。它只是可替换技能图标下方的静态底面，不画图标或任何状态。

只输出这一片内底，画布其余地方完全透明；使用与图1相同的正面朝向和主体相对位置，不画外壳、文字或数字。
```

### 中文负向

```text
外壳、包边、外缘装饰、技能图标、动作图形、武器、斩击、人物、多个内底、错位、轮廓明显超出开口、文字、数字、背景色、棋盘格、投影、外发光、光晕、模糊、噪点、主体裁切。
```

### English positive

```text
Image 1 is an approved transparent skill-button shell. Use it only to determine the location, shape, size, and canvas coordinates of its central opening. Create only one separate skill-slot backing to sit behind that opening; do not redraw the shell.

The backing is a complete plate with no skill imagery, shaped to match the opening and aligned to the opening's position on image 1's canvas. Use a dark-red / brick-red palette and a restrained material that fits the combat HUD slot. Its edges should sit naturally behind the shell without visible gaps or spilling over the outer ornaments. It is a static base beneath a replaceable skill icon; do not draw the icon or any state.

Output only the backing on an otherwise fully transparent canvas. Keep the same front view and relative position on the canvas as image 1. Do not draw the shell, text, or numbers.
```

### English negative

```text
shell, rim, outer ornaments, skill icon, action figure, weapon, slash, character, multiple backing plates, misalignment, outline visibly spilling outside the opening, text, numbers, background color, checkerboard, cast shadow, outer glow, halo, blur, noise, cropped subject.
```

## 7. 第二阶段 B2｜饰品槽内底（草案，待确认实际外壳后再报批）

### 中文正向

```text
图1是一枚已经确认造型的饰品槽透明外壳，只用来判断中央开口的位置、形状、尺寸和画布坐标。请单独制作一片放在该开口后面的饰品槽内底，不要重画外壳。

内底是一块没有饰品或示意物的完整底片，轮廓和开口吻合，按图1画布与开口的位置对齐；颜色使用深褐／暗铁灰的中性色方向，保留与战斗 HUD 饰品槽协调的简洁材质。内底的边缘应能被外壳自然遮住，避免透出缝隙或溢到外框装饰上。它只是可替换饰品图标下方的静态底面，不画任何具体物件。

只输出这一片内底，画布其余地方完全透明；使用与图1相同的正面朝向和主体相对位置，不画外壳、文字或数字。
```

### 中文负向

```text
外壳、包边、外缘装饰、灰色示意物、饰品物件、武器、人物、多个内底、错位、轮廓明显超出开口、文字、数字、背景色、棋盘格、投影、外发光、光晕、模糊、噪点、主体裁切。
```

### English positive

```text
Image 1 is an approved transparent accessory-slot shell. Use it only to determine the location, shape, size, and canvas coordinates of its central opening. Create only one separate accessory-slot backing to sit behind that opening; do not redraw the shell.

The backing is a complete plate without any accessory or placeholder object, shaped to match the opening and aligned to the opening's position on image 1's canvas. Use a neutral dark-brown / dark-iron-grey palette and a restrained material that fits the combat HUD accessory slot. Its edges should sit naturally behind the shell without visible gaps or spilling over the outer ornaments. It is a static base beneath a replaceable accessory icon; do not draw any specific object.

Output only the backing on an otherwise fully transparent canvas. Keep the same front view and relative position on the canvas as image 1. Do not draw the shell, text, or numbers.
```

### English negative

```text
shell, rim, outer ornaments, grey placeholder object, accessory object, weapon, character, multiple backing plates, misalignment, outline visibly spilling outside the opening, text, numbers, background color, checkerboard, cast shadow, outer glow, halo, blur, noise, cropped subject.
```

## 8. 每件拟议请求参数与失败处理

| 参数 | 拟议值 |
|---|---|
| 模型／接口 | `gpt-image-2.6-sunburst`；`POST https://api.muskapis.com/v1/images/edits` |
| 参考图 | 每次一张 `image[]`；第一阶段分别为 §2.1／2.2，第二阶段为对应已确认外壳，路径和哈希另报批 |
| 尺寸／数量 | `size=1024x1024`，`n=1`；每件一次请求，不合并组图 |
| 质量／格式 | `quality=max`，`output_format=png` |
| 透明 | `background=transparent`；输出仍须检查真实 Alpha，不保证路由执行 |
| 输入保真 | 不发送 `input_fidelity`；项目历史在该路由与 max 同发有 502／503 记录；这不是所有路由的通用结论 |
| 调用控制 | 提交前重新核对输入 SHA-256、模型可用性及价格；建议零成本 `GET /v1/models`；不自动重试、不自动更换参数或换路线 |
| 本批实际请求数 | 第一阶段最多 2 次，逐件提交；某一件失败或异常立即停止并汇报，不继续下一件。第二阶段待单独确认后最多 2 次 |
| 费用 | 历史同模型 1024² 记录约 7024 image tokens／张，两个外壳约 14048 image tokens（不含输入／文本；只是历史参考，实际价格与 usage 以调用时为准） |
| 保存 | 原始图片先落盘，再保存脱敏响应和请求元数据；不覆盖参考图或已有产物，避免输出 base64 或把大图带入对话。 |

## 9. 验收与风险

1. **透明**：PNG 有真实 Alpha；画布外围透明，外壳中央开口也透明；浅底／深底检查边缘，无棋盘格或明显残底。模型可能忽略透明参数，RGB 或虚假透明不直接通过。
2. **内容移除**：技能外壳、内底均无原白色动作符号和任何其他技能图；饰品外壳、内底均无灰色示意物／具体饰品。内容图由运行时独立提供。
3. **造型与开口**：与各自裁片核对主要轮廓、朝向、比例、层次及装饰位置；不能承诺图生图像素级保形。外壳开口完整、没有断裂；若模型把外壳必要部分误删，应作为不合格候选上报。
4. **叠合**：每对按同一画布／锚点/相同坐标对齐；把内底放在外壳后检查全尺寸和缩小视图，既无透缝、外溢，也不遮挡正确的边缘。精确需要多少重叠按实际图边界量测，不预先以不明确的 1–2 px 规定。
5. **目标显示**：技能键按场景 121×121／130×130 Canvas 单位对应缩放检查，并标明非屏幕像素；饰品槽实际目标尺寸尚未确定，不把 1024×1024 误当实际显示大小。后续部署时需按屏幕分辨率与 CanvasScaler 验收。
6. **状态兼容**：技能图标、按钮面位移、就绪、冷却遮罩和数字为现有运行时职责；静态素材组合预览不等于交互已验证。饰品槽的实际位置／数量及数据接线另议。
7. **生成结果**：存每张原 PNG、实际参考、参数、哈希、状态及响应；最终由用户目视确认。检查指标服务于定位问题，不用单一分数替代对图形和风格的验收。

## 10. 待审批及本次边界

- 第一阶段拟对技能外壳采用右侧技能槽作为造型参考，但其完整槽框此前未被明确验收；请用户确认是否按此款生成。
- 确认第一阶段 A1、B1 的完整中英正负词、各自参考图与 §8 参数；任何实质改动须重新报批。审批生图不等于审批导入或工程改动。
- 第二阶段在实际外壳确认后，提供对应 PNG 路径、哈希，重新确认内底颜色、提示词、请求参数，以及采用生成还是本地派生。
- 本次不修改头像／大招充能、经验球、暗源、血条、技能数据或饰品物件图标，不修改场景和 Prefab。
