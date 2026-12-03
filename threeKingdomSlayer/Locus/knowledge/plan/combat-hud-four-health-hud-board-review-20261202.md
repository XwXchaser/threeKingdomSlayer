---
id: kd_a7e30d06-127b-46dc-912f-359037625a9b
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD｜四类生命信息同板概念图（待审批）

> **生成结果｜2026-12-02**：用户明确“发起生产”后，按本文件四类与原参数提交一次图生图请求；HTTP 200，57.26 秒，输出 1536×1024 RGB PNG，SHA-256 `c4cb1eaf2785406bf6a0c3d27604883867c1a0af7bb60b3d17786ff8ddb6e3fa`。只上传一张权威 HUD 参考图，未自动重试。图片已落盘并校验可读；四类职责、造型、文字与独立关系均待用户目视验收，不凭红色像素统计宣称通过。**这是不透明概念审阅板，不是透明分层成品；未拆图、未导入或修改 Unity。**
>
> **候选图**：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_p0\b07_b09_b10_elite_four_health_hud_v1\combat_hud_four_health_hud_v1.png`。**审计目录**：`C:\Users\Administrator\Pictures\gptGen\combat_hud_four_health_hud_v1\`。请求 ID `20261202151255399021975eYmSGXyf`，usage 输入 2576（图像 1536、文本 1040）、输出 5488，合计 8064 tokens；费用以服务商账单为准。下文为生成前审批记录。

> 用户纠正上一批范围：概念图必须同时包含 **玩家生命 HUD、普通敌人生命 HUD、Boss 生命 HUD、精英敌人 HUD**。上一批只生成玩家／Boss 两条的图不能代表四类任务完成；旧产物与记录保留追溯，不作为本次输入。本文件是新版一次生成的审阅提案，**未调用生成接口、未拆图或部署 Unity**。

## 1. 四类内容与用途

1. **玩家生命 HUD**：玩家使用的完整生命槽模块，展示外壳、暗底与红色部分血量；示意血量从左到右填充。保留清楚的数值区域，不画实际数字或文字；最终由运行时显示。
2. **普通敌人生命 HUD**：敌人头顶短血槽的完整信息组；普通敌人与 Boss/玩家长条有自然尺寸层级差异，小尺寸仍可读。普通敌人的血条按现有目标在受击时短暂出现，Buff 信息有则可独立常显；一张静图只展示其组合关系，不决定运行时显隐。
3. **Boss 生命 HUD**：屏幕顶部 Boss 信息组，含主生命槽、右侧可替换头像区域、名字区域、架势和状态区域。用视觉示意表达信息层级，**不把具体 Boss 名称、人像或状态身份定为正式内容**；血量、架势、状态、头像及文字未来由运行时独立控制。
4. **精英敌人 HUD**：敌人头顶的信息组，含生命槽及能识别精英的独立标记／标签位置。现有逻辑是标记与血条平级、血条隐藏时仍能存在；**本图展示布局与视觉关系，不要求生成特定新机制或将“掉宝箱”规则写进图片**。精英与普通敌人属于同一敌人信息家族，须清楚区分但避免夸张到 Boss 水平。

普通敌人 / 精英血槽是世界空间小 HUD；玩家 / Boss 是屏幕 HUD。四组以自然比例及各自显示语境审阅，不能只画四条无差异长条。禁止为排版把小血槽强行拉到和 Boss 一样宽；本板尺寸不等于工程 Sprite 尺寸或已定最终样式。图片是概念图，**不是生产切片、运行时布局实现或玩法修改授权**。

## 2. 参考图、构图与参数

| 项 | 方案 |
|---|---|
| 唯一参考图 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_concept_v1\combat_hud_concept_v1.png`；1024×1536 RGB；3,333,141 bytes；SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0` |
| 参考职责 | 当前 HUD 画风、材质、玩家／Boss／敌人信息的视觉层级；不复制示例人物、敌人、名字、数字、具体状态或整屏画面。只上传这 1 张，不上传上次错误双条板。 |
| 画布 | 一张 `1536×1024` 横向设计审阅板；四组分别占据四行，上到下依次玩家、普通敌人、Boss、精英，各一套。普通／精英组按世界空间小 HUD 的视觉语境表达，不强制每组同样宽。四组彼此留出清楚的空隙，不能接触、遮挡或裁边。该行序只是评审版式，不是游戏实际位置。 |
| 模型／接口 | `gpt-image-2.6-sunburst`；`POST /v1/images/edits`；单张 `image[]` |
| 参数 | `size=1536x1024`；`quality=max`；`output_format=png`；`n=1`；不发送 `input_fidelity`、不发送 `background=transparent`。普通不透明审阅背景，不是透明图集。 |
| 次数／失败 | 一次生成请求、无自动重试；失败或结果异常先保存记录并向用户汇报。实际费用按服务商计价与 response usage；输入／输出 token 都可能计费。 |
| 工作流 | `skill/workflows/image-asset-generation.md`、`skill/gpt-image-generation.md`、`skill/session-image-payload-discipline.md`。原图与预览只落盘、提供绝对路径；不把图像/base64重复上传到会话。 |

## 3. 中文正向提示词（待批准）

```text
请使用唯一附带的战斗 HUD 概念图，为竖屏三国战场动作游戏制作一张横向 UI 视觉审阅板。该板要在同一张图中完整展示四类不同职责的生命信息 HUD，不是完整游戏画面，也不是已经分层、可直接部署的生产素材。

参考图只用于理解本项目的战斗 HUD 画风、墨色与深铁承托、克制的暖金属边缘、像素化形体，以及玩家、Boss 和敌人头顶信息的视觉层级。不要复制参考图中的人物、敌人、具体头像、名字、数值、技能或战场；也不要把参考图当成需要重画的整屏。

整张 1536×1024 横向画布只展示四组各一套完整 HUD，自上而下四行，按以下顺序排列，组与组之间留出清楚的间距。每组正面朝向观察者、完整显示，不相接、不重叠、不裁边。四行是审阅板排版，不是游戏屏幕的实际摆位。

第一行，玩家生命 HUD：为玩家日常战斗设计一条清楚、克制的完整生命槽，包含外壳和端帽、深色底槽和红色血量。以红色从左向右延伸、右侧留出深色空槽的部分血量作示意。生命数值应有独立的可读空间，但不要写实际数字或文字。

第二行，普通敌人生命 HUD：设计一组适合显示在普通敌人头顶的紧凑生命槽，外壳、深色底槽和部分血量共同形成完整功能组。它比玩家和 Boss 的屏幕长条轻巧、简洁，在小尺寸下仍能看清。状态／Buff 信息应能与血条独立出现；用简洁的中性位置示意其关系，不要把特定状态、层数或机制烘成固定内容。不要绘制敌人角色本身。

第三行，Boss 生命 HUD：设计一组顶部 Boss 信息，具有清楚的主生命槽与暗色空槽、可容纳名字的区域、位于血槽右侧的可替换头像区域、以及与主血量分开辨识的架势／状态信息区域。头像区不画具体人物，名字与状态内容不写具体文字数字；它们都是未来可独立替换或控制的信息，不要画成一张不可分离的固定角色插画。Boss 组比玩家和普通敌人的信息层级醒目，但保持轻装饰而不是巨大面板。

第四行，精英敌人 HUD：设计一组适合显示在精英敌人头顶的信息，包含完整的生命槽及能识别精英的独立标签／标记区域。精英标记应在视觉上可与血条分离、单独存在；不要把标记画成永久烘在血量填充里的细节。精英与普通敌人属于同族的紧凑敌人 HUD，可通过边缘层次和独立标记区分，但不要夸张得像 Boss 主界面。不要绘制精英敌人角色本身，不指定具体精英身份。

四组属于同一套轻装饰的三国战斗 HUD：形体清楚，深色底槽、受控暖金／铜色边缘和适量像素阶梯，高光与细节应服务血量和信息可读性。玩家、普通敌人、Boss、精英分别具有符合职责的尺度与层级；小敌人头顶组件不要被拉伸成与屏幕级 Boss 长条一样宽。数字、名字、具体头像、状态内容和进度值只应作为后续可变数据的位置，不要在图中写具体文字或数字。

使用干净均匀的中性深色审阅背景，背景不属于任何 HUD 组件。不要绘制人物、战场、手机模型、完整游戏界面、其他按钮、标题、编号、格线或水印。只输出一张包含上述四组的横向概念审阅板。
```

## 4. 中文负面提示词（待批准）

```text
不要遗漏玩家、普通敌人、Boss 或精英任一组；不要只画玩家和 Boss 两条；不要把精英与普通敌人合成一组；不要额外添加第五组、重复方案或将四组画成四条完全相同的横条。

不要绘制人物、敌人立绘、具体玩家或 Boss 头像、敌人名字、生命数字、百分比、具体状态图标或层数、武装技能、饰品物件、暂停／防御按钮、经验球、完整战场、手机模型、标题、标签文字、编号、格线或水印。不要把精英标记烘入动态血量；不要删除 Boss 架势或右侧头像区域，也不要把普通敌人血条与状态做成必须同时显隐的一体图。

不要笨重面板、密集微雕、龙首兽首、强烈外发光、过曝镜面、连续写实渐变、科幻霓虹、仙侠、塑料质感、过密噪点、倾斜透视、组间粘连、画面裁切或让小敌人头顶条与 Boss 条等大。审阅背景不是组件，不要假透明棋盘格。
```

## 5. English positive prompt (pending approval)

```text
Use the single supplied combat HUD concept image to create one horizontal UI design-review board for a portrait Three Kingdoms battlefield action game. The same image must clearly show four distinct complete health-information HUD groups. This is not a complete game screen and not a layered or deployment-ready production sprite atlas.

Use the reference only for this project's combat HUD visual language, dark ink and iron support surfaces, restrained warm-metal edges, pixel-art form language, and the visual hierarchy of player, Boss, and enemy-overhead information. Do not copy the reference's people, enemies, specific portraits, names, values, skills, battlefield, or complete screen layout.

Use one horizontal 1536x1024 canvas. Show exactly four separate HUD groups, one complete design per group, in four vertically spaced rows from top to bottom in the order below. Each group is front-facing and fully visible, with clear space around it; no touching, overlap, or cropping. These rows are a review-board arrangement, not the final positions on the game screen.

First row, PLAYER HEALTH HUD: design a clear and restrained complete health module for the player, including casing and end caps, a dark trough, and red health fill. Show an unlabeled partial-health example with red extending from left to right and the remaining right side dark. Leave a readable place for a separately controlled health value, but draw no actual numbers or text.

Second row, NORMAL ENEMY HEALTH HUD: design a compact complete overhead enemy-health group with casing, dark trough, and partial health fill. It is visually lighter and smaller than the screen-level player and Boss bars and remains readable at a small scale. State/Buff information can appear independently of the health bar; show its relationship with a simple neutral placeholder area, without baking in a specific status identity, stack count, or mechanic. Do not depict the enemy character.

Third row, BOSS HEALTH HUD: design a screen-top Boss information group with a clearly readable main health bar and dark empty portion, a name area, a replaceable portrait area on the right of the health bar, and separate, distinguishable poise and status information areas. Do not depict a specific person in the portrait area or write specific names or numeric values. Portrait, name, health, poise, and statuses are independent future data, not one fixed character illustration. The Boss group has a stronger hierarchy than the player and normal-enemy groups, while remaining lightly decorated rather than a huge panel.

Fourth row, ELITE ENEMY HUD: design a compact overhead elite-enemy information group with a complete health bar and a distinct independent elite marker or tag area. The elite marker must read as separable and able to exist without the health bar; do not bake it into the changing health fill. It belongs to the same compact enemy HUD family as the normal-enemy group, distinguishable through edging and an independent marker area, without becoming as dominant as the screen-level Boss group. Do not depict an elite character or assign a specific enemy identity.

All four groups belong to one lightly decorated Three Kingdoms combat HUD family: readable large shapes, dark troughs, controlled warm bronze/gold edges, and a restrained number of pixel-step accents. Detail and highlights must support health and information readability. Give player, normal enemy, Boss, and elite distinct appropriate functional scales; do not stretch the small overhead enemy groups to the same width as the screen-level Boss bar. Numbers, names, specific portraits, status identities, and progress values are future variable data positions, not actual text or numeric content to draw.

Use a clean, uniform neutral dark review-board background that is not part of any HUD group. Do not draw people, battlefield, phone mockup, a full game interface, other buttons, titles, numbering, grid lines, or watermark. Output exactly one horizontal concept review board containing the four groups described above.
```

## 6. English negative prompt (pending approval)

```text
Do not omit the player, normal enemy, Boss, or elite group. Do not produce only player and Boss bars. Do not combine normal and elite enemies into one group, add a fifth group, repeat alternatives, or render all four as identical horizontal bars.

No people, enemy character illustrations, specific player or Boss portraits, enemy names, health numbers, percentages, specific status icons or stack counts, armament skills, accessory objects, pause or defense buttons, experience orb, complete battlefield, phone mockup, titles, label text, numbering, grid lines, or watermark. Do not bake the elite marker into changing health fill. Do not omit the Boss poise or right-side portrait area, and do not turn normal-enemy health and status into one graphic that must show and hide together.

No bulky panels, dense micro-engraving, dragon or animal-head ornaments, strong outer glow, blown-out mirror highlights, smooth photoreal gradients, sci-fi neon, xianxia motifs, plastic material, excessive noise, tilted perspective, touching groups, cropped subjects, or overhead enemy bars as large as the screen-level Boss bar. The review background is not part of the HUD; no fake transparency checkerboard.
```

## 7. 验收重点与边界

- 同一张图中**恰好四组**，可清楚辨认玩家、普通敌人、Boss、精英的不同职责；彼此独立，不误把世界空间小条变成 Boss 长条。
- Boss 组能看出生命、右侧头像承托、名字及独立架势／状态区域；普通敌人状态位置与血条不能被表述为必然同显；精英独立标记能看出可与血条分离。这些是静态示意，不代表实际动态已验证。
- 保持当前 HUD 画风和轻装饰；不生成角色肖像、具体状态或具体数字；图片可能错误绘制文字／漏件，须用户逐项目视审核。
- 概念图不是透明图或分层 Sprite，不能因组图通过就直接切片部署；后续透明拆分、填充／遮罩、角色与状态的真实接口、不同分辨率和工程接线均需单独处理和授权。
- 提交前完整中英正负词、单张参考职责与 §2 参数须获得用户明确批准。失败不自动重试、不追加其他候选、不修改代码／场景。
