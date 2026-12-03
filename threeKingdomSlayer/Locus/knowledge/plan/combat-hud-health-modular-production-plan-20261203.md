---
id: kd_5b9a3fea-dc1e-4ba0-8dc2-c0c9306fc557
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 生命信息模块化生产方案（2026-12-03）

> 状态：**方案稿，未调用任何生成接口、未改 Unity 资产**。造型依据为用户已认可的
> `_art_process/Authoring/combat_hud_p0/b07_b09_b10_elite_four_health_hud_v1/combat_hud_four_health_hud_v1.png`
> （1536×1024 RGB，SHA-256 `c4cb1eaf2785406bf6a0c3d27604883867c1a0af7bb60b3d17786ff8ddb6e3fa`）。
> 本文件不含执行授权：逐批提交前须展示该批完整中英正负提示词与参数并取得明确批准。

## 1. 交付目标

把已认可概念板里的四类生命信息，转成**能在当前工程里真正替换上去**的透明素材，而不是又一套不可切片的审阅板。

原则：

1. **动态层一律不进图**：血量填充、架势填充、状态进度、数字、文字、名字全部保持运行时控制。
2. **能派生的不生成**：底槽板、纯色填充片、遮罩由外壳开口本地派生，保证像素级对位。
3. **按模块批量出图，不逐件**：一批一次请求，一张图内可含同族的 1–2 个分离件。
4. **九宫格优先**：长条会被拉伸，外框必须能切片；端帽固定、中段平直。

## 2. 工程实测事实（可部署落点）

| 模块 | 现有对象 | 实测结构 | 现状问题 |
|---|---|---|---|
| 玩家生命 | `Battle.scene/…/HeroHUDRoot/HudCard/HealthBar` | 728×66（1080×1920 下），子层 `HealthTrough`（`hud_health_trough`）、`HealthFillLeft/Right`（`hud_health_fill`，Filled/Horizontal，各 361×60）、`HealthFrame`（`hud_health_frame`，Simple 全幅） | 旧框全幅实心拉伸；填充仍是**左右两半向中间收缩**，与已确认的「左→右」不同 |
| Boss 生命 | `Assets/Prefabs/UI/BossHealthBar.prefab` | `Image_Background_frame`/`Image_Background_fill`/`Image_HealthFill`/`Image_PoiseFill`/`DiseaseFill`/`BurnFill`/`BossNameText`；根 300×50，**子节点 localScale 为 2/3/3.5** | 子层缩放非 1，实际渲染尺寸必须先量；**`BossHealthUI` 没有头像字段** |
| 普通敌人 | `EnemyHealthBar`（运行时 `AddComponent`） | **纯程序化 Quad Mesh + `Unlit/Color`**，无任何 Sprite；`barWidth=1.0`、`barHeight=0.2` 世界单位；受击 2 秒显隐；疾病/灼烧/加攻标记为同级独立根 | 想贴美术图**必须动代码**（新增 SpriteRenderer 层或改绘制方式） |
| 精英 | 同上 + `eliteTagSprite`（当前全为空） | 头顶 TMP 文字「精英」+ 可选 SpriteRenderer 图标（留空则只有文字），根与血条平级、血条隐藏仍在 | 只有文字，没有底板与图形 |

补充：`Enemy_1011/1012` 为普通（`dropsEquipment=false`），`Enemy_2011/2013/2109` 为精英（`dropsEquipment=true`），`Enemy_104` 为 Boss。精英判定 = `dropsEquipment && !isBoss`，不另维护名单。

## 3. 件表（最小可部署集）

| # | 件 | 目标显示 | 出图尺寸 | 路线 | 落点 |
|---|---|---|---|---|---|
| A | 玩家生命·外框（含端帽） | 728×66，边宽约 12–15 px | 1536×1024 内 1440×132 | 生成（透明） | `HealthFrame`，改 Sliced |
| B | 玩家生命·内底槽 | 内开口 | 由 A 开口派生 | 派生 | `HealthTrough`，Simple + 遮罩 |
| C | 玩家生命·填充 | 同 B | 由 B 派生的纯色片 | 派生 | `HealthFillLeft/Right` → 合并为单层左→右 |
| D | Boss 生命·主外框（含端帽、名字带底） | 693×约 66（部署前实测） | 1536×1024 内 1400×200 | 生成（透明） | `Image_Background_frame`，Sliced |
| E | Boss·辅轨外框（架势/疾病/灼烧共用） | 高约 18–24 | 同图内 1400×70，与 D 分离 | 生成（同一张） | `Image_PoiseFill` 底框；疾病/灼烧复用同框换色 |
| F | Boss·内底槽与填充 | 同 D/E 开口 | 派生 | 派生 | `Image_Background_fill`、`Image_HealthFill`、`DiseaseFill`、`BurnFill` |
| G | 普通敌人·短血槽外框 | 世界宽 1.0 单位 | 1536×1024 内 900×160 | 生成（透明） | 新增 SpriteRenderer 层（需改动 `EnemyHealthBar`） |
| H | 精英·标识底板（空板，不含字） | 约 0.34×barWidth | 同图内 240×240，与 G 分离 | 生成（同一张） | `eliteTagSprite`（底板；文字仍由 TMP 写） |
| I | 普通敌人·状态条底（可选） | 高约 0.11 单位 | 由 G 开口派生 | 派生 | `DiseaseBar`/`BurnBar` 底 |
| J | Boss 头像外框（可选，阻塞） | 未定 | 1024×1024 | 生成 | 需先给 `BossHealthUI` 增加头像字段 |

不做的：血量/架势/状态的填充图、数字、名字、技能图标、饰品图标、伤害跳字。

## 4. 批次

| 批次 | 内容 | 请求数 | 说明 |
|---|---|---|---|
| 1 | A（玩家外框） | 1 | 先验证九宫格拉伸与端帽保形；B/C 本地派生 |
| 2 | D + E（Boss 主框 + 辅轨，同图两件分离） | 1 | F 本地派生 |
| 3 | G + H（敌人短槽 + 精英底板，同图两件分离） | 1 | I 本地派生；需代码改动才能落地 |
| 4（可选） | J（Boss 头像框） | 1 | 仅在用户确认增加头像字段后 |

预估成本：每张 1536×1024 约 **5488 image tokens** 输出 + 约 **1536** 图像输入；三批合计约 2.1–2.4 万 tokens 量级（以实际 usage 为准，非承诺）。

## 5. 通用技术规则

1. **透明判定**：`color_type=6`、四角 8×8 全 0、主体外 2 px 环 Alpha ≤ 8；出现 `color_type=2` 立即判该次失败，不改词重发。
2. **九宫格**：外框上下边宽必须恒等、中段平直；导入后按实测边宽写 `TextureImporter.spriteBorder`，`Image.type=Sliced`；端帽区域不得有起伏装饰。
3. **派生件对位**：从外框最大封闭透明开口取掩码，内缩 2 px 生成底槽/填充，边缘羽化 ≤1 px；填充为**纯色**，颜色取自认可板的红/金色中位值，不做渐变。
4. **命名与目录**：`Assets/Sprites/UI/Combat/hud_<family>_<piece>_v1.png`；生成原图与审计记录放 `_art_process/Authoring/combat_hud_p0/<batch>/` 与 `C:/Users/Administrator/Pictures/gptGen/combat_hud_<batch>/`，**已存在即拒绝覆盖**。
5. **导入设置**（本批统一）：Sprite / Single / PPU 100（世界空间件按 `barWidth` 反算）/ Point / Uncompressed / AlphaIsTransparency / Max 2048 / 无 Mipmap。
6. **验收**：目标尺寸 1:1 目视（端帽不变形、边宽一致、无脏边）+ 拉伸到 1.5× 宽再目视 + 与认可板对应行并排。

## 6. 逐批提示词

### 6.1 批次 1｜玩家生命外框（A）

参考图：`combat_hud_four_health_hud_v1.png`（唯一）。

**中文正向**
```text
以图1最上方那一条玩家生命条为唯一造型依据，只重绘它的外壳与端帽，输出一张透明素材，用于游戏内可变宽度的生命槽外框。

保持参考中的整体厚度、端帽轮廓、包边层数、暖金属高光位置与深铁暗面的明暗节奏。外框是横向长条：上下两条主边必须平直、边宽在整个中段保持一致，左右端帽左右对称、结构完整，以便之后按九宫格横向拉伸而不变形。

中央的血量区域以及外框以外都必须是真正的透明，不画底槽、不画红色血量、不画刻度、文字、数字或图标；也不要在中间预留任何内衬或装饰条。左右端帽内部允许保留原有的装饰细节，但不得越过中段的平直边界。

只画这一件外框，正面平视、水平居中，四周留出均匀的透明安全边。保持干净硬边与有限色阶，不要写实金属反光、连续渐变或发光。
```

**English positive**
```text
Use the topmost player health bar in image 1 as the sole design reference and redraw only its casing and end caps as one transparent asset, intended as the frame of a runtime-resizable health bar.

Keep the overall thickness, end-cap silhouette, rim layering, placement of warm metal highlights and the light/dark rhythm of the dark iron surfaces. The frame is a horizontal bar: both long edges must be straight and keep a constant border width through the whole middle section, and the left and right end caps must be mirror-symmetric and structurally complete, so the piece can later be nine-slice stretched horizontally without distortion.

The central health area and everything outside the frame must be genuinely transparent: no trough, no red fill, no ticks, text, numbers or icons, and no inner backing strip in the middle. Decorative detail is allowed inside the two end caps, but it must not cross the straight boundary of the middle section.

Draw exactly one frame, front view, horizontally centered, with a uniform transparent safety margin. Keep clean hard edges and a limited number of value steps; no photoreal metal reflections, continuous gradients or glow.
```

**负向（中）**：底槽、暗色内衬、红色填充、液体、数字、文字、百分比、图标、徽章、刻度、锯齿边、边宽忽粗忽细、端帽不对称、端帽被裁切、中段鼓包、透视、倾斜、三视角、外发光、光晕、投影、背景色、棋盘格、九宫格参考线、模糊、噪点、多件拼版

**Negative (EN)**: trough, dark inner backing, red fill, liquid, numbers, text, percentage, icons, emblems, ticks, jagged edges, inconsistent border width, asymmetric end caps, cropped end caps, bulging middle section, perspective, tilt, three-quarter view, outer glow, halo, cast shadow, background color, checkerboard, nine-slice guides, blur, noise, multiple pieces

### 6.2 批次 2｜Boss 主框 + 辅轨（D + E）

参考图同批次 1。一张图内**两件分离**：上方主血槽外框（更高、层级更重）、下方一条更细的辅轨外框（用于架势/状态行）。两件之间必须有明显透明间隔，不得相接。

**中文正向**
```text
以图1中第三条 Boss 信息组为唯一造型依据，输出一张透明素材，其中包含两件彼此分离的外框：上方是 Boss 主生命槽外框，下方是一条更细的辅助轨外框。

主生命槽外框：保持参考中的端帽造型、包边层数、暖金属高光与深铁暗面关系；中间留出可容纳名字的横向空间，但不要画出名字、文字或底纹；上下主边平直、边宽恒定，左右端帽对称，便于九宫格横向拉伸。中央血量区域完全透明，不画底槽与红色血量。

辅助轨外框：与主框同一材质家族，但明显更细、更简洁，用于一行细进度；同样上下边平直、端帽小巧对称、中央完全透明。

两件之间留出足够透明间隔，不能相连、重叠或共用边。整套外框之外保持真实透明；不画头像、人物、数字、状态图标或任何文字。

只画这两件外框，正面平视，各自完整居中，整体构图上下分布。
```

**English positive**
```text
Use the third Boss information group in image 1 as the sole design reference and produce one transparent asset containing two clearly separated frames: a Boss main health-bar frame above, and one thinner auxiliary track frame below.

Main health-bar frame: keep the reference's end-cap shape, rim layering, warm metal highlights and dark iron value relationship; leave a horizontal span that can host a name, but draw no name, text or backing pattern; both long edges straight with constant border width, end caps mirror-symmetric, suitable for horizontal nine-slice stretching. The central health area is fully transparent with no trough and no red fill.

Auxiliary track frame: same material family but clearly thinner and simpler, for a single thin progress row; likewise straight long edges, small symmetric end caps, transparent center.

Leave a generous transparent gap between the two frames; they must not touch, overlap or share an edge. Everything outside both frames stays genuinely transparent; draw no portrait, character, numbers, status icons or text.

Draw exactly these two frames, front view, each complete and centered, arranged one above the other.
```

**负向（中）**：两件相接或融合、第三件、头像是、人物、名字、文字、数字、血量填充、底槽、状态图标、进度条填充、渐变、外发光、投影、透视、倾斜、端帽不对称、边宽不一、裁切、棋盘格、九宫格线、模糊、噪点

**Negative (EN)**: touching or fused frames, a third piece, portrait, character, name, text, numbers, health fill, trough, status icons, progress fill, gradients, outer glow, cast shadow, perspective, tilt, asymmetric end caps, inconsistent border width, cropping, checkerboard, nine-slice guides, blur, noise

### 6.3 批次 3｜敌人短槽 + 精英底板（G + H）

**中文正向**
```text
以图1中第二条普通敌人生命条与第四条精英信息为造型依据，输出一张透明素材，包含两件彼此分离的部件：一件适合显示在敌人头顶的小型短血槽外框，一件独立的精英标识底板。

短血槽外框：沿用同一套材质与配色，但形体比玩家条更小更简洁；上下边平直、边宽恒定，左右端帽短小对称，中央完全透明，不画底槽与填充。它会被缩到很小的尺寸显示，因此装饰必须少、轮廓必须一眼可读。

精英标识底板：一块小巧的近方形底板，边缘有与血槽同族的包边与少量暖金高光，中央平整、可放入文字，但不要画任何文字、符号、数字或图标。底板与血槽不共用轮廓、不包含血条造型，也不要有任何与血量相关的刻度。

两件之间留出足够透明间隔，不能相接。整套之外保持真实透明；不画敌人角色、武器、名字或数字。
```

**English positive**
```text
Use the second (normal enemy) and fourth (elite) groups in image 1 as design references and produce one transparent asset containing two clearly separated parts: a small overhead health-bar frame for enemies, and an independent elite badge plate.

Overhead frame: same material family and palette but smaller and simpler than the player bar; straight long edges with constant border width, short symmetric end caps, fully transparent center with no trough and no fill. It will be shown at a very small size, so ornament must be minimal and the silhouette must read instantly.

Elite badge plate: a small near-square plate with the same family's edging and a little warm gold highlight, flat in the middle so text can be placed on it, but with no text, symbol, number or icon drawn. The plate must not share the bar silhouette, must not contain a health-bar shape, and must carry no health-related ticks.

Leave a generous transparent gap between the two parts; they must not touch. Everything outside stays genuinely transparent; draw no enemy character, weapons, names or numbers.
```

**负向（中）**：两件相接、血条与底板融合、第三件、敌人角色、武器、文字、数字、图标、血量填充、底槽、刻度、牌坊或旗帜造型、渐变、外发光、投影、透视、倾斜、裁切、棋盘格、九宫格线、模糊、噪点

**Negative (EN)**: touching parts, merged bar and plate, a third piece, enemy character, weapons, text, numbers, icons, health fill, trough, ticks, archway or banner shapes, gradients, outer glow, cast shadow, perspective, tilt, cropping, checkerboard, nine-slice guides, blur, noise

### 6.4 批次 4（可选）｜Boss 头像外框（J）

仅在用户决定给 `BossHealthUI` 增加头像字段后执行；提示词需按当时的头像承托关系另写，不在本方案预授权。

## 7. 参数（各批一致，随提示词一并报批）

| 字段 | 值 |
|---|---|
| 接口 / 模型 | `POST https://api.muskapis.com/v1/images/edits`，`gpt-image-2.6-sunburst` |
| 参考图 | 仅 `combat_hud_four_health_hud_v1.png` 一张；提交前核对 SHA-256 |
| 尺寸 | `1536x1024`，`n=1` |
| 质量 / 格式 | `quality=max`，`output_format=png` |
| 透明 | `background=transparent`；结果必须实测 Alpha |
| `input_fidelity` | 不发送 |
| 重试 | 0；503/504 记录 request id 后停止，等 ≥10 分钟由用户决定 |
| 落盘 | 原图先写盘，再存脱敏响应；不覆盖已有目录 |

## 8. 部署步骤（获批并出图后）

1. 导入 Sprite（§5.5），对 A/D/E/G/H 分别写入九宫格 border（按实测边宽）。
2. 本地派生 B/C/F/I：以对应外框开口为掩码，生成底槽与纯色填充片，内缩 2 px。
3. 玩家：`HealthFrame` 换 A 并改 Sliced；`HealthTrough` 换 B；填充改为单层左→右（**行为改动，需单独确认**）。
4. Boss：`Image_Background_frame` 换 D、`Image_Background_fill` 换 F 底槽、`Image_HealthFill` 换 F 填充、`Image_PoiseFill`/`DiseaseFill`/`BurnFill` 底框换 E（换色复用）；先量清子层缩放再定最终尺寸。
5. 敌人/精英：需在 `EnemyHealthBar` 增补 SpriteRenderer 外框层（保留现有 Quad 填充与显隐逻辑），**属代码改动**；`eliteTagSprite` 接 H，文字仍由 TMP。
6. 全程保留旧素材，不删除，可回滚；改动前确认 Edit Mode 与 scene dirty 状态。

## 9. 待用户决定

1. 玩家填充从「左右向中间收缩」改为「左→右」是否本次一起做（涉及 `HeroHUD.SetHealth`）。
2. 普通敌人血槽是否允许改 `EnemyHealthBar` 的绘制方式（否则只能不加美术）。
3. Boss 是否要加头像字段（决定批次 4 是否存在）。
4. 外框边宽按 12–15 px 显示是否接受（当前旧框约 3 px，加宽会压缩内开口高度）。

## 10. 生成与派生记录（2026-12-03）

三批各提交 1 次，全部 HTTP 200，**没有重试**，返回均为 `colorType 6`（RGBA 原生透明），四角 Alpha 0。

| 批次 | 用时 | 输出 | 字节 | sha256（前 12） | usage 输入/输出/合计 |
|---|---|---|---|---|---|
| 1 玩家外框 | 67.95 s | 1536×1024 | 797,300 | `db7855c79e57` | 1964 / 5488 / 7452 |
| 2 Boss 主框+辅轨 | 74.65 s | 1536×1024 | 1,061,940 | `f57046afe7db` | 2001 / 5488 / 7489 |
| 3 敌人短槽+精英底板 | 186.13 s | 1536×1024 | 946,423 | `dfbe7f6af57a` | 2006 / 5488 / 7494 |

- 原图交付：`_art_process/Authoring/combat_hud_p0/health_modular_v1/<player_frame|boss_frames|enemy_frames>/`
- 审计（prompt / negative / request / response / status 全套）：`C:/Users/Administrator/Pictures/gptGen/combat_hud_health_modular_v1/`
- 提交脚本：`Tools/visual_brief/submit_combat_hud_health_modular.py`；派生脚本：`Tools/visual_brief/derive_health_hud_layers.py`

### 10.1 实测几何（派生 manifest 为真源）

| 件 | 内容框 | 上/下边宽 | 左右端帽 | 开口高 |
|---|---|---|---|---|
| 玩家外框 | 1498×153 | 27 / 29 | 89 / 89 | 73 |
| Boss 主框 | 1502×166 | 23 / 24 | 101 / 102 | 约 115 |
| Boss 辅轨 | 1352×104 | 20 / 20 | 71 / 70 | 约 45 |
| 敌人短槽 | 1103×130 | 29 / 30 | 54 / 54 | 约 58 |
| 精英底板 | 285×275 | 32 / 34 | 37 / 37 | — |

玩家图开口内部 Alpha ≤1、外框外扩区全透明；仅检出 2 个 1 px、Alpha 10 的杂点（缩放到游戏尺寸后不可见，未修图）。

### 10.2 派生件（同一内容框、逐层共享画布）

`derived/` 共 13 个 PNG + `pieces.manifest.json` + `preview/health_modular_preview_v1.png`：
玩家 / Boss 主 / Boss 辅 / 敌人短槽 各有 `_frame` `_trough` `_fill` 三件；精英为 `combat_hud_elite_badge_plate_v1.png` 单件。
底槽色取自外框暗部中位值（玩家 `#1A1310`、Boss `#24170E`、辅轨 `#170E07`、敌人 `#291C16`），填充为纯白供运行时染色。

### 10.3 九宫格与缩放换算（部署用）

| 件 | sprite border L/R/T/B | 按宽适配后的显示尺寸 | `pixelsPerUnitMultiplier` |
|---|---|---|---|
| 玩家外框 | 95 / 95 / 29 / 31 | 728 × 74.4 | 0.486 |
| Boss 主框 | 108 / 108 / 25 / 26 | 693 × 76.6 | 0.461 |
| Boss 辅轨 | 77 / 77 / 22 / 22 | 随行高定 | 按行高反算 |
| 敌人短槽 | 60 / 60 / 31 / 32 | 世界宽 1.0 → 高 0.118 | PPU 1103（Sprite 直接用世界尺寸） |
| 精英底板 | 43 / 43 / 36 / 34 | 约 0.26 世界单位 | 按目标边长反算 |

注意：玩家条的显示高度由 66.38 变为 **74.4**（内容框比例 9.79:1 决定），部署时要么接受高 8 px，要么把宽度降到 646 保持 66 高。

## 11. 部署记录（2026-12-03）

已按本方案落地到工程（2026-12-03），全部为本地可回滚改动。

### 11.1 素材导入

`Assets/Sprites/UI/Combat/HealthHud/` 共 13 张（Sprite / Single / PPU 100 / FullRect / Bilinear / Uncompressed / 2048 / 无 Mipmap / AlphaIsTransparency）。
九宫格 border（L,B,R,T）已写入 importer：玩家外框 `95,31,95,29`、Boss 主框 `108,26,108,25`、Boss 辅轨 `77,22,77,22`、敌人短槽 `60,32,60,31`、精英底板 `43,34,43,36`。

实测（`Image` 网格顶点 probe）：`border 显示尺寸 = 像素 / pixelsPerUnitMultiplier`（canvas 参考 PPU 100、scaleFactor 1），所以：

| 件 | 显示尺寸 | 实际边宽 / 端帽 | pixelsPerUnitMultiplier |
|---|---|---|---|
| 玩家外框 | 727.88 × 66.38 | 14.1 / 15.1；端帽 46.2 | 2.058 |
| Boss 主框 | 693 × 76.59 | 11.5 / 12.0；端帽 49.8 | 2.167 |
| Boss 辅轨 | 693 × 36 | 7.6 / 7.6；端帽 26.6 | 2.889 |

### 11.2 玩家生命

- `Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab`：`HealthFrame` → 新外框（Sliced, pxmul 2.058）；`HealthTrough` → 新底槽；`HealthFillLeft` → 新填充（Filled/Horizontal/Left，铺满整条）；`HealthFillRight` 关闭。
- `Battle.scene` 的 `HeroHUDRoot` 实例同步覆盖以上字段（该实例原本在上述属性上有 override，需逐项写入）。
- `Assets/ScriptableObjects/Warrior/HeroHUDSkin_Zhangfei.asset`：`healthFrameSprite` / `healthFillSprite` / `healthBottomSprite` 换成新素材——**否则运行时 `ApplySkin` 会把旧图刷回去**。
- `HeroHUD` 新增 `useSingleHealthFill`（已置 true）：填充改为左→右单条；不勾时仍为左右向中间收缩。
- 尺寸未变（仍 727.88×66.38），外框靠九宫格压缩到该高度，内开口高 37.2 px。

### 11.3 Boss 生命

`Assets/Prefabs/UI/BossHealthBar.prefab` 重建为单倍缩放布局（旧子层 localScale 3/2/3.5 → 1），根 693×58.5 对齐 `BattleHUD(Canvas)/Combat/Enemy/Boss/BossBars`：

| 层 | rect | 位置（顶中） |
|---|---|---|
| 主底槽 / 主填充 / 主外框 | 693 × 76.59 | y = -38.3 |
| 名字（叠在条上，26pt + 深色描边） | 573 × 36 | y = -38.3 |
| 状态行底槽 / 填充 / 外框（新增前两者） | 693 × 36 | y = -100.6 |
| 疾病 / 灼烧填充 | 693 × 36 | y = -140.6（运行时由代码再排） |

- `BossHealthUI.LayoutDotBars/LayoutDotBar` 重写：不再写死 `sizeDelta (292,-22)` 的拉伸锚点，改为顶中锚点 + 直接取 poise 行的实际尺寸。
- 未知项：疾病 / 灼烧行当前只有填充、没有外框（件 I 未生成），显示时是裸色条。

### 11.4 普通敌人 / 精英

`EnemyHealthBar` 新增可选美术路径（全部留空时行为与以前完全一致）：

- `frameSprite` / `troughSprite` / `frameSortingOrder`（默认 206）。
- `SetupArtArea()`：用 `frameSprite.border` 推出开口，得到填充区（左边 / 宽 / 中心 Y / 高）与 `_visualHeight`；无美术时仍为 `barWidth × barHeight`。
- `CreateFrameRenderers()`：建 `Trough`(order 200) / `Frame`(order 206) 两个 SpriteRenderer，按 `barWidth` 缩放；有外框时关掉旧的程序化暗底。
- `Show()` 与状态条布局改用新几何；主条实际尺寸 1.0 × **0.118**（原 1.0 × 0.2），内开口 0.891 × 0.061。
- 精英：新增 `eliteTagPlateSprite` / `eliteTagPlatePadding`；底板按 `TMP.GetPreferredValues` 自适应包住文字，排序 +4（文字 +5），有底板时不再用旧小图标。
- 已接到全部 18 个非 Boss 敌人 prefab；`Enemy_2011/2013/2109` 额外接底板。

### 11.5 验证

| 项 | 方法 | 结果 |
|---|---|---|
| 九宫格边宽 | Image 网格顶点 probe（三件） | 与设计值一致（见 §11.1） |
| 玩家条实机 | Play Mode 移到屏幕中心截图 + 像素分类 | 上/下边框、左右端帽、左→右填充 62%、右侧暗底均正确 |
| Boss 条排版 | Play Mode 实例化后取子层矩形 | 主条 y -18.1..58.5、辅轨 -60.1..-24.1、状态行 -100.1..-64.1 |
| 敌人条 | Play Mode 实例检查 | Frame/Trough 1.0×0.118、Fill 0.579×0.061、BG 关闭、精英底板 0.20 缩放已启用 |
| 无美术回退 | 代码路径保留 | 未接美术的组件仍走 Quad 旧外观 |

证据图：`_art_process/Authoring/combat_hud_p0/health_modular_v1/verify/`（probe_sheet.png / runtime_player_bar_moved.png / runtime_hud_check_01.png）。

### 11.6 未做 / 可调

1. Boss 头像框（件 J）未做：`BossHealthUI` 仍无头像字段。
2. 姓名叠在主条上（因为生成的主框没有独立名字带）；如需分开，改 `BossNameText` 的 y。
3. 疾病 / 灼烧行无外框；需要时补件 I。
4. 精英底板高度跟随宽度（近方形），觉得大就调 `eliteTagPlatePadding` 或改按高度缩放。
5. 敌人主条从 0.2 变 0.118 高；若实机觉得细，加大 `barWidth`（如 1.3）而不是改 `barHeight`。

## 12. 本文件边界

本文件记录方案、生成与部署。素材与代码改动已落盘（见 §11）；如需回退，按 §11 逐项反向操作（旧素材未删除）。
