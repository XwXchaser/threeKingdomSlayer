---
id: kd_123610d4-4a48-4d37-947d-3c94d0f2f00f
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 轻装饰生命条｜完整模块生成审阅稿

> **范围纠正｜2026-12-02**：用户明确要求概念图同时包含**玩家生命 HUD、普通敌人生命 HUD、Boss 生命 HUD、精英敌人 HUD**。本文件上一轮只请求玩家／Boss 两项，是范围遗漏；该双条板不能代表四类概念图完成，也不能自动视为用户验收。保留其原图和记录供追溯，不再按本文件两条范围继续生成。新版四类同板方案见 `plan/combat-hud-four-health-hud-board-review-20261202.md`，须单独审批。

> **执行结果｜2026-12-02**：用户批准将玩家和 Boss 生命槽放在一张审阅板中后，按 §2–§6 提交单次图生图请求；HTTP 200，用时 75.12 秒，1536×1024 RGB PNG，SHA-256 `9b63c283de9081b259810d63fec6884f3a48fbce9c302524bc2b4277edae550a`。唯一参考图与本文哈希一致；未发送 `input_fidelity`、`background`，响应回显 `opaque`。usage 输入 2313（图像 1536 / 文本 777）、输出 5488、合计 7801 tokens；实际费用以服务商为准。**产物是用户待目视验收的审阅板，不是透明分层成品。** 未拆图、未部署、未修改 Unity。
>
> 成图：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_p0\b07_b09_health_bars_review_v1\combat_hud_health_bars_review_v1.png`；请求/响应审计：`C:\Users\Administrator\Pictures\gptGen\combat_hud_health_bars_review_v1\`。请求 ID `20261202144110494351459KdM6lvwq`。下文保留生成前审批记录。

> 状态：**提示词及参数提案，尚未获本批生图明确批准。** 本批建议按最初六框图中的两个生命条职责，重新设计玩家生命条和 Boss 生命条的完整功能外观；不同于原图仅有空框，本次在审阅图上同时展示外壳、底槽和部分填充示意。本稿不授权自动调用、重试、裁切／抠图或 Unity 工程修改。

## 1. 范围与已知约束

- 玩家生命条与 Boss 生命条各展示一款完整模块，属于同一套 HUD 视觉家族；用户可在审图时分别评价。第一张仅展示这两个长条，不画头像、技能、经验球、暂停／防御、暗源标识或其他 HUD。
- 原始六框体的两个横条分别是玩家生命外框与 Boss 生命外框；旧六框图只作历史审计，不作为本次图像参考或复制目标。
- 设计方向为用户选择的**轻装饰条**：清楚的像素阶梯、受控深色承托和少量暖金属边缘，装饰主要在端帽或拐角，避免细密高光、写实金属、花纹堆积。不是只把高精度图片缩小或模糊。
- 参考图中的数字、形状和具体 Boss 身份不能自动定稿。审阅示意可有一段红色填充和一段暗底，但不出现具体数值、文字或百分比；示意不代表实际血量。
- 静态审阅图里外框、底槽和填充共同组成完整模块；但未来运行时的底槽、血量填充、文字、Boss 架势／状态、护盾仍须按职责独立处理。候选板本身不能保证可拆层、九宫格或无损拉伸。
- 用户先前确认的玩家目标为**左到右填充、受伤时右端向左缩**；当前 `Assets/Scripts/UI/HeroHUD.cs` 与场景 HUD 仍为双半条向中心收缩。此批仅设计目标外观、不修改行为；用户指定的 `最大/当前` 数字格式也不画进审阅图，后续数据与行为对齐另行处理。Boss 血量与架势现有分层不得因此合并或取消。
- Boss 架势、普通敌人血条、疾病／灼烧状态条及暗源条属于相关后续范围；最初六框图里并未单独生成它们。本次不悄悄加到首张图上。经验球液体效果仍暂缓。

## 2. 输入与参数提案

| 项目 | 拟议值 |
|---|---|
| 唯一图像参考 | `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0` |
| 参考职责 | 提供 HUD 整体像素化绘制语言、墨色与金属质感、玩家／Boss 生命条的相对功能层级；不照搬确切框体、人物、数值、画面和装饰。 |
| 版式提案 | 一张横向 `1536×1024` 不透明审阅板，上方一条玩家生命模块，下方一条 Boss 生命模块；每条均完整、正视、左右端未裁切、互不接触。不是两组每组两个候选。 |
| 模型及接口提案 | `gpt-image-2.6-sunburst`，`POST /v1/images/edits`，单张 `image[]`；发送前复核模型、当前路由和价格。 |
| 输出参数提案 | `quality=max`，`size=1536x1024`，`n=1`，`output_format=png`；不发送 `input_fidelity` 或 `background=transparent`。审阅板背景为不透明中性暗色，非生产素材。 |
| 技术提醒 | `quality=max` 是请求档位；像素质感与画面细节密度由美术要求约束，不是让模型降质量档。最终层切分、Alpha、尺寸与滤波需在后续生产阶段另行决定。 |

## 3. 中文正向提示词

```text
请使用唯一附带的战斗 HUD 概念图，制作一张横向的生命条外观审阅板。这是一张用于比较同一套界面中玩家生命条与 Boss 生命条的设计稿，不是可直接使用的生产 Sprite 图集。

画面中恰好有两条完整的横向生命条：上方是玩家生命条，下方是 Boss 生命条。每条都是正面、水平、完整显示的独立功能模块，左右两端均留在画布内。两条上下分开，留足间距与边距，不相接、不重叠、不裁切。各展示一种造型，而不是每种功能展示两个候选。

参考图只提供整体战斗 HUD 的像素化三国战场 UI 画风、墨色／深铁承托、克制的暖金属边缘，以及玩家生命条和 Boss 信息的相对视觉层级。重新设计这两条生命条，不照搬参考图的具体端饰、人物、名字、数值、战场或其他 HUD 部件。

每条生命条都必须是完整的功能模块，而不是只画一个空心外框：外壳和端帽、深色底槽、可读的红色生命填充一起组成一个协调的整体。显示一个不标数值的部分填充示意，红色从左侧连续延伸到中间位置，右侧露出未填充的深色底槽；这仅用于观察外观，不代表实际血量。保持填充与底槽边界清楚，未来可由运行时单独控制变化。

采用轻装饰条：横向主体较细、稳定，主要边缘平直，两端有克制的小切角或收口；以少量清晰的像素阶梯、深铁暗面和暖铜／暖金高光表示实体边缘。装饰集中在端部与少数拐角，中段保持干净。像素质感来自清楚的边缘和有限明暗色块，而不是平滑写实渐变、细碎金属反光、密集刻纹或降低输出质量。

上方玩家生命条用于玩家日常战斗信息，应清楚、克制，不用巨大端饰。下方 Boss 生命条与玩家条同族，但视觉分量略更醒目；区别体现在整体端部轮廓或边缘层次，而不是堆积复杂装饰。两条的底槽和红色填充始终是视觉重点，缩小到手机 HUD 时仍能看清比例。

不要显示玩家或 Boss 头像、角色、Boss 名称、具体数字、百分比、文字、状态图标、架势条、护盾或任何其他 UI；它们不是本张图的生成目标。把两条完整模块放在干净、均匀的中性暗色审阅背景上，背景不属于组件。画布为 1536×1024，横向构图，无标题、标签、编号、格线、水印或说明文字。
```

## 4. 中文负面约束

```text
不要只画空心外框或缺少底槽／填充的空框；每条都必须是由外壳、暗色底槽与红色部分填充组成的完整生命条模块。不要拆件图、分层示意、额外条形候选或第三个 UI。

不要高精度写实金属、连续平滑渐变、过曝镜面、细密雕刻、龙首兽首、复杂纹章、长条中央大图案、粒子、火焰、光晕、噪点或缩小后糊成一片的细节。不要把两条画成完全无差别的重复件，也不要为了区分把 Boss 条画成厚重面板。

不要人物、头像、名字、生命数值、百分比、字母、文字、Boss 架势或状态条、护盾、技能槽、经验球、暗源图标、战场背景、手机模型、倾斜透视、棋盘格、标题、标注、格线或水印。不要复制参考图的精确外框和装饰。
```

## 5. Full English positive prompt

```text
Using the single attached combat HUD concept image, create a horizontal design-review board for health-bar modules. This board compares the player and Boss health-bar appearances within one HUD family; it is not a production sprite atlas.

Show exactly two complete horizontal health-bar modules: one player health bar above, and one Boss health bar below. Each module faces the viewer straight on, is horizontal, fully visible, and has both end caps inside the canvas. Separate them vertically with generous space and margins; no touching, overlap, or cropping. Show one design for each function, not two alternatives per function.

Use the reference only for the overall pixel-art Three Kingdoms battlefield HUD language, dark ink/iron backing, restrained warm-metal edging, and the relative hierarchy of player health and Boss information. Redesign both bars rather than tracing exact end ornaments, characters, names, numbers, battlefield, or other HUD elements from the reference.

Each health bar must read as a complete functional module, not an empty hollow frame: design the outer casing and end caps, dark empty trough, and readable red health fill together. Show an unlabeled partial-fill example on each: red extends continuously from the left to somewhere in the middle, while the remaining right section exposes the dark trough. This is only a visual example, not a declared health value. Keep the boundary between fill and empty trough clear, so the fill can later be controlled as an independent runtime layer.

Use a lightly decorated bar style. Keep the horizontal body relatively slender and stable, with mostly straight central edges and restrained small chamfered end caps. Express physical edges through a few clear pixel-step shapes, dark iron surfaces, and controlled warm bronze/gold highlights. Concentrate ornament at the ends or a few corners; keep the middle clean. Pixel character comes from readable stepped edges and a limited number of value clusters, not smooth photoreal gradients, tiny metal reflections, dense engraving, or a lower output-quality setting.

The upper player health bar is a clear, restrained everyday combat indicator, without oversized end ornaments. The lower Boss health bar belongs to the same family but carries slightly stronger visual weight; distinguish it through the overall end-cap silhouette or edge layering, not through elaborate decoration. On both, the trough and red fill remain the visual focus and the proportion should stay readable at mobile HUD size.

Do not display a player or Boss portrait, person, Boss name, specific numbers, percentage, text, status icons, poise bar, shield, or any other UI; those are not targets for this board. Place the two complete modules on a clean, uniform neutral-dark review background that is not part of the assets. Use a horizontal 1536x1024 canvas with no titles, labels, numbering, grid lines, watermark, or annotations.
```

## 6. Full English negative constraints

```text
Do not produce only hollow outer frames, or omit the trough or fill; each design must be a complete health-bar module with casing, dark trough, and red partial fill. No exploded view, layer diagram, extra bar alternatives, or third UI element.

No photoreal high-detail metal, continuous smooth gradients, blown-out mirror highlights, micro-engraving, dragon/animal-head ornaments, complex crests, large central motifs, particles, flames, glow, noise, or tiny detail that becomes clutter when reduced. Do not make the two bars indistinguishable duplicates, and do not turn the Boss bar into a heavy panel just to differentiate it.

No people, portraits, names, health values, percentages, letters, text, Boss poise or status bars, shields, skill slots, experience orb, Shadow Source icon, battlefield background, phone mockup, tilted perspective, checkerboard, title, annotations, grid, or watermark. Do not trace the exact reference-frame geometry or ornaments.
```

## 7. 验收与停止条件

1. 恰好两条完整横条：上玩家、下 Boss；每条都能同时读出外壳、暗槽和红色部分填充，不是只有空框。
2. 两条同族但 Boss 有适度层级差异；轻装饰、像素阶梯清楚，不再出现过于写实精细的金属细节。
3. 红色填充与暗色空槽边界清楚；不带数字、文字、头像、架势／状态图标或其他模块。
4. 各条完整、不接触、不裁切；生成板用于选方向，不宣称可直接切图、可拉伸或已完成生产 Sprite。
5. 未获明确批准不调用图像接口；若用户批准且生成结果不符，停止报告，不自动重试或改参。
