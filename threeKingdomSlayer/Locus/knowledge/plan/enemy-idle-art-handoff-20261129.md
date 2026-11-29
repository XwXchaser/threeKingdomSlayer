---
id: kd_63f73cbc-ebb0-4c13-99fc-b1a958c8da2b
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 新敌人 idle 美术交接：藤甲兵 1015 / 自爆兵 1016

> **交付物与状态**：六人横向组图 v2 已生成。用户反馈「两者形象尚可」并确认 **1015 藤甲兵与 1016 自爆兵的形象已验收**：分别对应 v2 从左至右第 3 位、第 6 位；原图见 §9.2。此确认仅针对两者形象，不等于整张组图所有技术项、后续裁切/去背/落位、最终 Sprite 或 Unity 部署均已验收。
> **当前形象参考**：`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.png`（1536×1024 RGB，sha256 `55ed9728a1895b549110792083af185d4207f400ba4ce81f29afea7a6cd2e79b`）；该路径当前被 Git 忽略，后续会话/设备需核对源图实际存在。此前 v1 组图未通过，旧三张 1016 单角色候选不作为定稿。
> **本轮边界**：仅更新文档标记验收；用户会在别的对话处理后续裁切和部署，本轮不裁切、不去背、不生成、不导入 Unity、不改 Prefab。是否以及如何使用研究图进行后续制作，以该对话中的用户指示为准；不把既有研究图自动视为已完成技术验收的生产 Sprite。
> **生成参数历史记录**：v2 请求未发送 `input_fidelity`，并保留 `quality=max`；当时该路由 `quality=max` 与 `input_fidelity=high` 同发曾稳定出现 502/503，证据见 `memory/gpt-image-workflow-check-20261022.md`「2026-11-29 复检」。
> **工程现状**：藤甲兵已实装（`Enemy_1015`，机制完成）；自爆兵**尚未建 prefab**，编号 1016 为建议值，开工前先确认。

## 0. 先读这些（按顺序）

| 用途 | 文档 / 文件 |
|---|---|
| v2 形象验收原图 | `_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.png`（第 3 位 1015 / 第 6 位 1016；用户确认两者形象尚可、已验收；仅形象验收） |
| 组图成功基底（v2 生成时参考） | `Enemy1014ArtSource/03_Lineup/enemy_proportion_lineup_1014_v3.png`（1536×1024、六人同排、全正面、同脚线、平匀中性灰背景；作组图构图/画风/家族比例研究基底） |
| 新兵种身份辅助参考 | `Enemy1012ArtSource/02_IdentityImages/input_identity_v12_bandit_idle_v6_1024.png`（1012 民兵/持剑身份语言）；`Enemy1014ArtSource/02_IdentityImages/1014_v3_lineup_greenscreen_1024.png`（1014 民兵/手持小水壶身份语言） |
| 组图方法与红线 | `memory/enemy-proportion-lineup-reference.md`；`plan/session-handoff-20261114.md` §7.13 |
| 角色生产流程 | `memory/art-production-workflow-entry.md`（S0–S5 阶段表；idle → 关键动作 → 其余动作） |
| 当前画风权威 | `design/art-style-guide.md`；本轮组图的具体构图/笔法以已验收六人 v3 组图为首要参考 |
| 两个敌人的机制 | `design/enemy-variants.md` §1（藤甲兵）、§2（自爆兵） |
| 旧 101 系最终落位基准（组图通过后再用） | `Assets/Sprites/Enemy/Enemy1/Enemy1_idle1.png`、`Assets/Resources/EnemyPrefabs/Enemy_101.prefab`、`Assets/Resources/EnemyPrefabs/Enemy_1015.prefab` |
| 后续透明/身份图规范 | `skill/workflows/image-asset-generation.md`、`skill/gpt-image-generation.md` |

> 组图阶段**不从 `Assets/Sprites/Enemy/*` 已部署精灵找生成基底**。`Assets/Sprites/Enemy/Enemy1/Enemy1_idle1.png` 和 Prefab 只在组图验收通过后，用于最终 101 系 512×512 落位核对；它们不是本轮组图的 `image[]` 输入。
> 1011、1012、1014 等角色在组图中已有独立美术身份；本轮优先复用已验收的组图基底来锁定构图、朝向和家族关系，不把某一张已部署 Sprite 当成整张组图的替代品。

## 1. 机制摘要（决定形象要传达什么）

### 1.1 藤甲兵（1015，已实装）

- **全场霸体**：轻攻击打不断前摇；重攻击/削韧仍能拆，破势眩晕期间临时解除。
- **火易伤**：灼烧每跳 ×1.5（`burnDamageTakenMultiplier`）。
- **灼烧不退**：一旦被点燃，灼烧状态保持到死亡（`burnNeverExpires`）。
- **对策**：火系影之武装（火龙舌 / 烈焰喷射 / 炼狱导管）或重攻击削韧。

⇒ 形象要一眼读出「**甲很硬，但看起来就该被烧**」：藤编甲片 + 浸油深褐 + 被火熏过的痕迹；**不要**做成重装铁甲，也不要大面积琥珀/橙（霸体描边就是琥珀色 `RGBA(0.85,0.5,0.15,1)`，身体同色会糊）。

### 1.2 自爆兵（1016，待实装）

- 不能自己走，只靠「整排清空 → 补齐」被推到第 0 排；到前排开始**引信**。
- 引信期间靠**精灵闪红**表达（频率递增），**冻结暂停引信**。
- 到点自爆：对玩家不可防御高伤；同时伤敌（自身排 ±1、列 ±1）。
- 提前击杀：只伤敌；带火（灼烧状态）可提前引爆；会连锁。
- 免疫击飞；引信期间不霸体。

⇒ 形象要一眼读出「**身上绑着会炸的东西**」，且**不能与 1014 投壶兵混淆**：投壶兵是**手持陶壶投掷**，自爆兵是**背负火药罐/陶罐 + 引线用绳捆在身上**。

## 2. 组图与后续两张 idle 的规格

### 2.1 v2 历史组图阶段规格（用户对两名新兵形象已验收）

| 项 | 本轮六人组图 |
|---|---|
| 画布 | **1536×1024**，横向 3:2 |
| 人数与顺序 | **恰好六人**，从左到右：1011 / 1012 / 1015 / 1021 / 1014 / 1016 |
| 朝向 | **全部严格正面朝向观察者/玩家**；头、肩、躯干、双脚方向一致；不使用 3/4、侧面或背面 |
| 站位 | 横向同排，双脚在同一视觉基线；无透视远近，不靠前后站位制造大小差 |
| 背景 | 单一、平匀、中性灰背景；无场景、地面、地平线、暗角或人物光晕 |
| 画风 | 以 `Enemy1014ArtSource/03_Lineup/enemy_proportion_lineup_1014_v3.png` 的实际六人组图为构图与渲染基底；不转换成另一套部署 Sprite 画法 |
| 比例 | 以 v3 里 1011 家族的头身、肩位、躯干与腿部结构作参考；不指定机械身高比。比较前须人工确认每人的实际头顶（排除红缨/头饰）与可见脚底，结合目视和量测判断；不得靠整体放大掩盖结构差异 |
| 输出 | PNG，审阅组图不要求透明 Alpha；保留原始输出与请求/响应记录 |

> v3 旧量测 1014/1011 = 0.936 仅供历史参考。v3 标注图中 1011 顶部红缨高于头盔，提示自动“最高点/头顶”不能直接当人体锚点；任何新组图比例表都要人工复核头顶与脚底后再计算。

### 2.2 后续单人素材与精灵规格（历史参考，具体由后续对话决定）

| 项 | 后续 1015 / 1016 单人交付 |
|---|---|
| 身份图 | 1024×1024，单人全身，沿用组图确认的正面朝向、体型和身份设计；idle 姿态根据用户反馈单独修订与验收 |
| 最终精灵 | 512×512 RGBA，PPU 16，Center Pivot；人体约 280 px、脚底约 y=414 的 101 系替换落位目标 |
| 阶段状态 | v2 两名角色形象已获用户认可；单人裁切/去背、归一化、Sprite 与 Unity 部署尚未由本对话执行，后续由用户在别的对话处理 |

> **不要在组图阶段使用 512×512、280 px、脚底 y=414 等最终精灵参数约束生成画面**；这些参数只属于组图通过后的单人落位阶段。

### 2.3 组图阶段通用红线

- 六人均为单人全身、**严格正面**，双脚完整可见；不画 3/4、侧身、背身或回头。
- 六人同排、脚底同一视觉基线；不使用透视远近、前后站位或整体拉伸来掩饰比例。
- 不把剑、盾、陶壶、火药罐和引线计入人体本体高度；但它们必须完整入画且不压到邻人。
- 无地面、场景、地平线、战斗特效、文字、编号、UI、水印、棋盘格、暗角或人物周围光晕。
- 1015 的藤甲不能退化成铁板甲，**不能戴铁头盔；必须清楚握持出鞘剑**，不能只在腰上挂剑或剑鞘。
- 1016 采用用户已确认的**红眼、凶狠失控型**；不得沿用 1012/1014 的普通民兵面相和身份。背罐、绳捆、未点燃引线及空手都必须可读。
- **不要上传或引用 `Assets/Sprites/Enemy/*` 作为本轮组图基底**；已部署素材只在后续工程落位阶段使用。

## 3. 组图中两名新兵的身份 brief

### 3.1 藤甲兵（1015）

- **组图位置**：从左至右第三位，位于 1012 与 1021 之间；这是六人同排中的新身份设计，不是对现有 `Enemy_1015` Sprite 的直接重绘。
- **定位**：短壮、结实的成年曹军藤甲剑士，是普通持剑步兵的硬壳变体。
- **必须可读的身份元素**：层次分明的藤编甲片，能看出横向/斜向交错的编织纹理；浸油后的深褐主色；少量沿甲片边缘分布的火熏黑痕迹；一把短剑。
- **比例与头部锚点**：沿用 v3 的短壮家族结构，头肩有分量、躯干紧凑、腿短而结实。共同脚线必须一致；头顶由人工确认实际头发/头盔/头部防护最高点，排除红缨、头饰及其他道具。比例先目视比对头身、肩位、躯干、腿长、体宽，再记录数据；不得用一个未经复核的自动比值代替用户审图。
- **身份要求**：一只手必须明确握住出鞘剑，手指/剑柄/剑身关系清楚；不得只腰挂剑或只出现剑鞘。藤甲的具体层叠形式是游戏化设计提案，依第九十回文字可读为藤料、油浸防护甲；不声称考古复原。
- **藤甲头部**：v2 采用非金属编织头部防护、面部可见；该返图中 1015 的整体形象已获用户“尚可”验收。它是游戏化形象，不作历史定论。

### 3.2 自爆兵（1016）

- **组图位置**：从左至右第六位、最右侧；与 1014 相邻，必须在同一张图中完成“背负式自爆装备”与“手持投壶”的对照。
- **定位（用户已定）**：短壮、结实的成年自爆兵；面相和整体造型不能再读作普通民兵。用户确认采用 **B：红眼、凶狠失控型**。
- **面相方向与验收**：用户选定红眼、凶狠失控型，并对 v2 第 6 位 1016 的整体形象反馈“尚可”、确认验收；具体面相以 v2 返图为准，不把历史提示词里的逐字细节另行解释成独立验收项。
- **必须可读的身份元素**：上背背负一只火药陶罐，正面仍能清楚看到罐体；粗麻绳/绳带绕过肩胸并牢固捆扎；罐口伸出一段**未点燃且清晰可见的引线**。
- **姿态**：严格正面、双脚落在共同基线；双手完全空着，不持罐、不护罐、不投掷、不点火、不攻击。手势可以自然但不能让装备或姿态误读成普通投壶民兵。
- **形象区分**：脸、衣着与整体轮廓都必须区别于 1014，不能只是同一基层民兵换色或加背罐；仍须维持全组六人共同体型与画风。
- **与 1014 的硬区分**：1014 是露脸民兵手持一只小陶壶；1016 的罐子固定在身上、带绳捆和引线，双手不拿陶壶。不得把 1016 画成投壶兵、酒壶兵或手持炸弹兵。

## 4. 六人组图 v1 历史提示词与参数（已执行；不可直接用于下一轮）

> **v1 未通过用户审阅。** 本节保留为历史请求的审计依据，其中“1015 可戴铁盔”和“1016 普通轻装民兵”被用户否定。§5 是 v2 的历史生成方案，v2 实际产物与两名新兵的形象验收结果见 §9.2；不要复用 v1 脚本/提示词取代已验收形象。

### 4.1 参考图与请求参数

**图像输入顺序与职责**

1. `Enemy1014ArtSource/03_Lineup/enemy_proportion_lineup_1014_v3.png`（1536×1024）：唯一主基底，提供已验收的横向六人同排构图、严格正面朝向、短壮家族比例、共同脚线、间距、灰背景与整体渲染语言。它是视觉设计/比例研究图，不是 Sprite atlas，也不能直接裁切成生产 Sprite。按新名单重组人物，不保留旧的 1013 旗手、1051 弓手作为本轮角色。
2. `Enemy1012ArtSource/02_IdentityImages/input_identity_v12_bandit_idle_v6_1024.png`（1024×1024）：只提供 1012 山贼刀兵的脸、粗布/皮革、持剑基层民兵身份方向；不覆盖图1的家族体型、构图或整体画风。
3. `Enemy1014ArtSource/02_IdentityImages/1014_v3_lineup_greenscreen_1024.png`（1024×1024）：只提供 1014 露脸民兵与手持小陶壶的身份方向，以及与 1016 背负火药罐的区别；它不是部署中的像素 Sprite，也不作为整体画风基底。

> 1015 与 1016 没有已选定的单人身份图：两者由本节文字 brief 在组图中首次建立。1011 与 1021 的现有组图身份线索来自图1。不要加入 `Assets/Sprites/Enemy/*` 部署帧、旧 1016 单人候选或其他未列出的身份输入。

**请求配置（以实际提交时的模型/路由回执为准）**

| 字段 | 当前准备值 |
|---|---|
| 模型 / 接口 | `gpt-image-2.6-sunburst` / `/v1/images/edits` |
| 参考图 | 上述三张，按 1→3 顺序放入 `image[]` |
| 画布 / 输出 | `1536x1024`、PNG、`n=1` |
| 质量 | `quality=max` |
| `input_fidelity` | **不发送**。当前同路由实测 `quality=max` + `input_fidelity=high` 稳定返回 502/503；证据见 `memory/gpt-image-workflow-check-20261022.md`「2026-11-29 复检」。|
| 背景 | 不发送 `background` 字段；提示词要求平匀中性灰，实际输出以成图为准 |
| 自动重试 | 0；失败先保留请求/响应与错误信息并汇报，不自动重发或改参数 |

> 上述是 **v1 的历史请求配置**，实际请求与结果见 §9.2。v1 提示词保留原样用于追溯；v2 实际产物及用户对两名新兵的形象验收见 §9.2。

### 4.2 v1 组图提示词（中文，历史记录）

```text
以图1中已验收的六人角色比例研究组图为首要视觉基底，重新制作一张横向三国战争题材动作游戏的六人角色比例/身份研究图。恰好出现六名曹军敌兵，从左到右严格为：1011重甲刀兵、1012山贼刀兵、1015藤甲剑士、1021轻装楯兵、1014投壶兵、1016自爆兵。必须按这六个身份和顺序重新组织画面；不要保留或加入图1旧名单中的1013旗手、1051弓手。

图1决定全图的构图、正面视角、同排站位、共同脚线、人物间距、短壮家族比例和渲染语言。六人均为完整全身、严格正面朝向观察者，脸与胸腹正对画面，双脚方向一致并站在同一条视觉基线上。不要使用3/4、侧面、背面、转身、前后站位或透视远近。六人属于同一个成年短壮、厚重、严肃的战斗身体家族：头有分量、肩宽且位置偏高、躯干紧凑、腿短而结实、手脚厚实；人物本体高度大体相当。1015和1016的人物本体高度约为1011的0.94–0.99倍。测量人体时不计入旗帜/武器/盾/陶壶/背罐/引线等装备。不要把六人画成同一张脸、同一套装备的复制品。

第一位1011是全组体量基准，保持图1中重甲刀兵的身份、板甲、头盔、红色布饰和直剑方向；不要重设计成将领。
第二位1012是山贼刀兵。图2只提供他的脸、汉末粗布/皮革、有限护具、绑腿与持剑民兵身份；体型、正面站姿和渲染仍严格跟图1。
第三位1015是曹军藤甲剑士，成年短壮体型，严格正面站立。用深褐、近黑、暗橄榄色的分层藤编甲片；清楚表现横向/斜向交错的藤条编织纹理、浸油后克制的硬边反光，以及少量沿边缘分布的火熏黑痕。穿轻型铁盔或皮盔，脸可见，手持一把短剑自然垂在身侧。不能变成整块皮甲或重装铁板甲；不要大面积琥珀、橙、亮金或发光火焰。
第四位1021是图1中的轻装楯兵身份。保留深色铁包边铆钉木盾、深色布帽、灰米交领袍、少量深色甲片、皮带、绑腿和战靴；盾保持在画面左侧、竖持于身前，人物右臂在盾后、左臂垂在身侧。不要镜像或交换持盾手。
第五位1014是基层投壶民兵。图3只提供露脸、粗布衣、民兵身份和手持小陶壶的设计方向；体型和整体画风仍跟图1。保留一只普通小型粗陶水壶由一只手自然握持，不做投掷动作；不要给他背负火药罐或引线。
第六位1016是自爆兵，最右侧。画成短壮结实的成年轻装步卒，穿破旧短打、布巾或轻盔、麻绳束腰、绑腿和布鞋。背上牢固捆着一只火药陶罐，罐体从严格正面仍清楚可见，粗麻绳/绳带绕过肩胸固定，罐口伸出一段清楚可见但未点燃的引线。双手完全空着，自然下垂或放在身体两侧；不要手持、托抱、护住、投掷陶罐，不做点火或攻击动作。服装用土黄、暗红、麻布灰，陶罐用暖褐粗陶。必须与相邻的1014一眼区分：1014手持小水壶；1016背负有绳捆和引线的火药罐。

全组严格沿用图1实际呈现的共同渲染语言：同样的成簇明暗色块、清晰硬边、阶梯状轮廓、描边重量、光照方向、材质层次和细节密度；看起来属于同一款游戏。图2只提供1012身份，图3只提供1014身份，不要让它们改写全组画风。六人之间留出明确空隙，头、身体、双手、双脚和各自装备都能独立辨认；武器、盾、陶壶、背罐和引线不能遮挡邻人。

横向1536×1024构图，恰好六人。背景为单一平匀的中性灰色，与图1一致；画面只有角色，无场景、地面、地平线、透视地面、暗角、人物周围光晕、战斗特效、文字、编号、标签、UI、水印、边框或棋盘格。这是一张供审阅的身份与比例研究图，不是生产精灵图集；不要分格，不要排成卡片。
```

### 4.3 v1 group prompt (English, historical)

```text
Using image 1, the approved six-character proportion study, as the primary visual base, create a new horizontal character identity and proportion study for a Three Kingdoms action game. Show exactly six Cao Wei enemy soldiers, in this exact left-to-right order: 1011 heavy armored swordsman, 1012 bandit swordsman, 1015 rattan-armored swordsman, 1021 light shield bearer, 1014 pottery thrower, and 1016 self-destruct soldier. Reorganize the lineup for these six identities. Do not retain or add the old 1013 standard bearer or 1051 archer from image 1.

Image 1 controls the composition, directly front-facing view, single-row placement, shared foot baseline, spacing, compact sturdy family proportions, and rendering language. All six are full-body and directly face the viewer, with faces and torsos forward and feet oriented consistently on one shared visual baseline. Do not use three-quarter, side, rear, turned, staggered-depth, or perspective views. They belong to one adult, compact, sturdy, serious combat-body family: substantial heads, broad shoulders set high, compact torsos, short strong legs, and solid hands and feet. Their body heights are broadly comparable. The body height of 1015 and 1016 should be about 0.94–0.99 of 1011. Do not count flags, weapons, shields, pottery, the back-mounted jar, or fuse as body height. Do not make the six soldiers identical clones with the same face and equipment.

First, 1011 is the group's size baseline. Retain the heavy swordsman's identity from image 1: established plate armor, helmet, red cloth and straight sword. Do not redesign him as a general.
Second, 1012 is the bandit swordsman. Image 2 provides only his face, Han-era coarse cloth and leather, limited armor, leg wraps, and militia swordsman identity. His body proportions, front-facing stance, and rendering still follow image 1.
Third, 1015 is a Cao Wei rattan-armored swordsman with a compact sturdy adult build, standing directly front-facing. Use layered rattan plates in deep brown, near-black and muted olive. Clearly show horizontal and diagonal woven strips, restrained hard-edged highlights from oiled rattan, and a small amount of fire soot darkening along some edges. Give him a light iron or leather helmet with his face visible and one short sword hanging naturally at his side. Do not turn the armor into one piece of leather or heavy iron plate. Avoid large amber, orange, or bright-gold areas and any glowing flames.
Fourth, 1021 is the light shield bearer from image 1. Preserve his dark iron-banded and studded wooden shield, dark cloth cap, grey-beige cross-collar tunic, a few small dark armor plates, leather belt, leg wraps and boots. Keep the shield upright on the LEFT side of the picture, in front of his body, with his right arm behind it and left arm hanging at his side. Do not mirror him or swap the shield hand.
Fifth, 1014 is a low-ranking pottery-throwing militiaman. Image 3 provides only his exposed face, coarse clothing, militia identity and hand-held small pottery canteen design. His body and overall rendering still follow image 1. Keep one ordinary small coarse-clay water canteen naturally held in one hand; do not show a throwing action. Do not give him a back-mounted gunpowder jar or fuse.
Sixth, 1016 is the self-destruct soldier at the far right. Show a compact, sturdy adult light infantryman wearing worn short clothes, a cloth headwrap or light helmet, rope belt, leg wraps and cloth shoes. Secure one gunpowder clay jar to his back with coarse hemp rope or straps crossing his shoulders and chest. The jar must remain clearly visible from the strict front view. A clearly visible but unlit fuse emerges from its mouth. Both hands are completely empty and hang naturally or rest at his sides. He must not hold, cradle, protect, throw, or light the jar and must not attack. Use earth yellow, dark red, linen grey and warm-brown coarse clay. Make the distinction from adjacent 1014 unmistakable: 1014 holds a small canteen; 1016 carries a strapped-on gunpowder jar with a fuse.

Match the actual shared rendering in image 1: the same clustered value shapes, crisp hard edges, stepped silhouettes, outline weight, lighting direction, material layers and level of detail. All six must look like they belong to the same game. Image 2 provides only 1012's identity, and image 3 provides only 1014's identity; neither may override the rendering style of image 1. Leave clear gaps between all six figures so each head, body, hands, feet and equipment can be judged separately. Weapons, shield, canteen, jar and fuse must not cover neighboring characters.

Landscape 1536x1024 composition, exactly six characters. Use one flat, uniform neutral-grey background matching image 1. Show only the characters: no environment, ground, horizon, perspective floor, vignette, glow around figures, battle effects, text, numbers, labels, UI, watermark, border or checkerboard. This is an identity and proportion study for review, not a production sprite atlas. Do not create panels or cards.
```

### 4.4 v1 负面约束（历史记录）

**中文**

```text
少于六人、多于六人、重复角色、身份顺序错误、保留1013旗手、保留1051弓手、单人图、分格、多面板、3/4视角、侧面、背面、身体转向、目光偏离、透视远近、前后错位、脚底不齐、头脚裁切、额外肢体、角色互相重叠、装备遮住邻人、同脸复制、体型瘦长、窄肩、长腿、童子军、软萌玩具、过度Q版、巨型Boss、1015穿重装铁板甲、1015戴全罩面甲、1015大面积橙色或琥珀色藤甲、1015藤甲纹理不可读、1015没有短剑、1015拿长柄武器、1016手持陶壶、1016双手抱罐、1016护罐、1016投掷、1016点火、1016没有背罐、1016没有绳捆、1016没有引线、1016引线燃烧、1016背负多个罐子、1014背罐、1014带引线、过大酒坛、现代手榴弹、火焰、火星、爆炸、烟雾、毒气、旗帜、弓箭、现代军服、西方奇幻骑士、照片写实、3D塑料、平滑厚涂、喷绘渐变、模糊边缘、随机噪点、灰白光晕、地面阴影、背景场景、地平线、文字、编号、Logo、水印、UI、边框、棋盘格。
```

**English**

```text
fewer than six characters, more than six characters, duplicated character, wrong identity order, retaining the 1013 standard bearer, retaining the 1051 archer, single-character image, panels, cards, three-quarter view, side view, rear view, turned body, looking away, perspective depth, staggered positions, inconsistent foot baseline, cropped head or feet, extra limbs, overlapping characters, equipment covering a neighbor, cloned faces, lanky body, narrow shoulders, long legs, child soldier, cute toy, extreme chibi, giant boss, 1015 wearing heavy iron plate armor, 1015 wearing a full face mask, large orange or amber rattan armor on 1015, unreadable rattan weave on 1015, no short sword on 1015, long weapon on 1015, 1016 holding a pottery canteen, 1016 cradling the jar, 1016 protecting the jar, 1016 throwing, 1016 lighting the fuse, 1016 missing a back-mounted jar, 1016 missing rope bindings, 1016 missing a fuse, 1016 with a lit fuse, 1016 carrying multiple jars, 1014 carrying a back-mounted jar, 1014 with a fuse, oversized wine jar, modern grenade, flame, sparks, explosion, smoke, poison gas, flag, bow and arrows, modern military uniform, western fantasy knight, photorealism, glossy 3D plastic, smooth painterly rendering, airbrushed gradients, blurred edges, random noise, grey or white halo, ground shadow, scenery, horizon, text, numbers, logo, watermark, UI, border, checkerboard
```

## 5. 六人组图 v2 生成方案（历史请求及提示词）

> **验收状态**：v2 已生成；用户对第 3 位 1015 与第 6 位 1016 的形象反馈“尚可”，确认两者形象已验收。实际产物与记录见 §9.2；下面的请求参数与提示词保留作追溯，不代表所有组图技术检查或部署已验收，也不构成继续生成的授权。

### 5.1 参考图与职责

1. `Enemy1014ArtSource/03_Lineup/enemy_proportion_lineup_1014_v3.png`：唯一主要图像基底，负责正面构图、六人同排、间距、共同脚线、短壮家族体型及项目画风；按 v2 名单重排，不保留旧 1013/1051。
2. `Enemy1012ArtSource/02_IdentityImages/input_identity_v12_bandit_idle_v6_1024.png`：只负责 1012 的山贼脸、粗布皮革与持剑民兵身份；不得改变全组比例/画风。
3. `Enemy1014ArtSource/02_IdentityImages/1014_v3_lineup_greenscreen_1024.png`：只负责 1014 的投壶民兵身份和手持小陶壶；**不能给 1016 继承它的脸、服装或普通民兵剪影**。
4. **藤甲文字依据**：明代小说《三国演义》第九十回描述乌戈国藤甲以藤料浸油、反复晾晒制成。来源：`https://zh.wikisource.org/wiki/三國演義/第090回`。这只是小说设定，不是三国时期实物或考古证据；项目没有找到可确认描绘藤甲军形制的原刻插图/本地 1015 专用图。因此提示词把藤甲作为小说启发的游戏化交错藤编防护结构，不宣称历史复原；头部采用的非金属布质或藤编防护只是待审美术提案。

> v1 返图、v1 的六人同尺度裁切、三张旧 1016 普通民兵候选均不加入 `image[]`。已部署 `Assets/Sprites/Enemy/*` 帧不作本轮生图输入。不得把红眼候选理解为全身红光或魔法效果。

### 5.2 v2 请求参数（历史记录）

| 字段 | 建议值 |
|---|---|
| 模型 / 接口 | `gpt-image-2.6-sunburst` / `/v1/images/edits` |
| `image[]` | §5.1 的三张图，顺序 1→3 |
| 画布 / 输出 / 数量 | `1536x1024` / `png` / `n=1` |
| 质量 | `quality=max` |
| `input_fidelity` | 不发送；`quality=max` 与 `input_fidelity=high` 同发在该路由有稳定 502/503 记录，见 `memory/gpt-image-workflow-check-20261022.md`「2026-11-29 复检」 |
| `background` | 不发送；正文要求平匀中性灰，实际结果需验图 |
| 自动重试 | 0；失败保留响应与状态并报告，不自动重发或暗改参数 |

> v2 已按上述方案生成，实际请求/结果见 §9.2。这里的参数保留作追溯；若未来另行生成，须按当时用户授权确认提示词、参考图与参数。

### 5.3 v2 中文正向提示词

```text
以图1中已验收的六人角色比例研究组图为唯一主要视觉基底，制作一张横向三国题材动作游戏的六人角色设计与家族比例研究图。画面恰好六人，从左至右严格为：1011重甲剑士、1012山贼刀兵、1015藤甲剑士、1021轻装楯兵、1014投壶民兵、1016自爆兵。重排为这六个角色，不保留或加入旧图中的1013旗手和1051弓手。

图1决定共同正面视角、横向单排、人物间距、脚底基线、家族体型和项目角色的渲染语言。六人都是全身、正面朝向观察者；脸、胸腹、双脚朝向一致，站在同一视觉基线上。不要3/4、侧面、背面、透视远近或前后站位。六人属于同一短壮、厚重、严肃的成年战士家族，头部、肩膀、紧凑躯干、腿和手脚的视觉分量协调。头部比例、肩位、躯干、腿长和体宽属于同一体型家族，但不要强迫所有人完全等高。特别比较1016与相邻1014的身体结构：1016不能看起来像缩小的1014。判断人体比例时排除红缨、头饰、武器、盾和背负装备；不靠透视制造大小差，也不靠简单整体放大掩盖身体结构不协调。

第一位1011保留图1中已验收的重甲、头盔、红布饰与直剑身份，不改成将领。头顶应按实际头盔最高点判断，不把红缨顶端算作头顶。
第二位1012以图2为脸、粗布皮革、有限护具、绑腿和山贼刀兵身份参考；其家族比例、正面姿态和整体画风仍由图1控制。
第三位1015是101剑士变体，是成年短壮、正面站立的藤甲剑士。一只手必须明确握住一把出鞘的剑：手指抓住剑柄，剑柄与可见剑身连续相接；不能空手，不能只在腰上挂剑鞘，也不能只把剑当装饰。另一只手自然放松，不做攻击挥剑动作。藤甲是由藤条交错编结、互相连结成片的防护结构；清楚表现藤条横纵编织、交叠层次与固定关系，让它读作植物纤维编甲，而不是铁板甲、链甲或仅在皮甲上缠几道绳。用深褐、近黑、暗橄榄作主色，保持克制的油浸质感和少量边缘熏暗；不要大面积橙色、琥珀色、亮金或发光火焰。不得戴铁头盔或全罩铁面甲。头部暂按非金属布质或藤编头部防护/头巾式处理，面部可读；这是小说设定启发的游戏化造型，不声称考古复原，不增加夸张现代头饰。
第四位1021保留图1的轻装楯兵身份：深色铁包边、铆钉木盾竖持于身前画面左侧，人物右臂在盾后、左臂垂在侧面；保留布帽、灰米交领袍、少量甲片和绑腿，不镜像、不交换持盾手。
第五位1014是图3的投壶民兵身份：露脸、粗布衣，一只手拿一只小型普通粗陶壶；不要给他背负火药罐或引线。
第六位1016是紧邻1014的自爆兵，成年短壮、身体属于同一战士家族，但身份和气质明确不是普通民兵。使用用户已确认的“红眼、凶狠失控型”：眼睛/眼缝有清楚但克制的红色视觉焦点，眉眼压迫、凶狠直视、面部肌肉紧绷，传达危险且失控的敌兵感；不要笑脸或温和表情，不要卡通小丑或搞笑疯子。红色只在眼部，不是漂浮眼球，不延伸成全身红光、火焰、魔法光晕或战斗特效。1016的脸、衣着和整体轮廓必须与1014明显不同，不能只是同一民兵换色或加背罐。背上牢固背负一只火药陶罐，罐体从正面清楚可见，绳带绕过肩胸固定，罐口伸出一段清楚但未点燃的引线。双手完全空着，不拿、不托、不护罐，不投掷、不点火、不攻击。

全组严格沿用图1的项目渲染语言：清晰大体块、成簇明暗色块、硬朗边缘、阶梯状轮廓、统一的描边重量、光照方向与细节密度。图2只提供1012身份，图3只提供1014身份，不能覆盖全组画风；特别不能把图3中的民兵脸复制给1016。六人之间留出清晰间距，人物和装备不互相遮挡。

横向1536×1024，恰好六人。背景为平匀中性灰，无暗角或人物周围光晕。画面只有角色，不要场景、地面、地平线、战斗特效、文字、编号、标签、水印、边框或棋盘格。这是供审阅的角色身份与比例研究图，不是精灵图集；不做格子、卡片或可直接裁切入游戏的生产素材。
```

### 5.4 v2 English positive prompt

```text
Using image 1, the approved six-character proportion study, as the sole primary visual base, create a horizontal character-design and family-proportion study for a Three Kingdoms action game. Show exactly six characters in this exact left-to-right order: 1011 heavy armored swordsman, 1012 bandit swordsman, 1015 rattan-armored swordsman, 1021 light shield bearer, 1014 pottery thrower, and 1016 self-destruct soldier. Recompose the lineup for these six identities. Do not retain or add the old 1013 standard-bearer or 1051 archer.

Image 1 controls the shared front-facing view, horizontal single row, spacing, foot baseline, family build, and the project’s character-rendering language. All six characters are full-body and directly face the viewer; their faces, torsos, and feet point consistently forward and their feet stand on one shared visual baseline. No three-quarter, side, rear, perspective-depth, or staggered positions. They belong to one compact, sturdy, weighty, serious adult-warrior family, with coherent visual mass in the head, shoulders, compact torso, legs, hands, and feet. Their head proportions, shoulder placement, torsos, leg length, and body width should belong to the same family, but do not force all six to exactly the same height. Pay particular attention to 1016 beside 1014: 1016 must not look like a scaled-down 1014. Exclude plumes, head ornaments, weapons, shields, and carried equipment when judging body proportions. Do not create size differences with perspective or hide structural proportion problems by simply scaling a whole body larger.

First, 1011 retains the approved heavy armor, helmet, red cloth and straight-sword identity from image 1. Do not redesign him as a general. Treat the actual highest point of his helmet as the head top; do not count the plume tip.
Second, image 2 provides only 1012’s face, coarse cloth and leather, limited armor, leg wraps, and bandit-swordsman identity. His family proportions, front-facing stance, and rendering still follow image 1.
Third, 1015 is a swordsman variant of enemy 101: an adult, compact, sturdy rattan-armored swordsman standing directly front-facing. One hand must clearly grip a drawn sword: the fingers visibly grasp the hilt and the hilt connects continuously to the visible blade. Do not leave him empty-handed, show only a sheathed sword at his waist, or treat the sword as decoration. His other hand rests naturally; this is not an attack or sword-swing pose. His armor is a protective structure made from rattan strips woven across, interlaced, and connected into layers. Clearly show the crossing weave, overlapping layers, and bindings, so it reads as plant-fiber armor rather than iron plates, chain mail, or leather with a few cords wrapped around it. Use deep brown, near-black, and muted olive, with restrained oil-treated material cues and slight soot-darkened edges. Avoid large orange, amber, or bright-gold areas and glowing flames. Do not give him an iron helmet or a full iron face mask. For this proposal, use non-metal cloth or woven-rattan head protection/head wrapping with the face visible. This is a game-art interpretation inspired by the account in chapter 90 of Romance of the Three Kingdoms; it is not an archaeological reconstruction and must not add exaggerated modern headgear.
Fourth, 1021 retains the light shield-bearer identity from image 1: a dark iron-banded, studded wooden shield held upright in front of him on the LEFT side of the picture, with his right arm behind the shield and left arm hanging at his side. Keep his cloth cap, grey-beige cross-collar tunic, limited small armor plates, and leg wraps. Do not mirror him or swap the shield hand.
Fifth, 1014 is the pottery-throwing militiaman from image 3: exposed face, coarse clothing, and one small ordinary coarse-clay canteen held in one hand. Do not give him a back-mounted explosive jar or fuse.
Sixth, 1016 is the self-destruct soldier next to 1014. He is an adult with a compact sturdy family build, but his identity and mood must clearly differ from an ordinary militiaman. Use the user-approved “red-eyed, ferocious, out-of-control” direction: a clear but restrained red focal color in the eyes or eye slits, oppressive violent brows, a fierce direct gaze, and a visibly tense face that conveys a dangerous soldier close to self-destruction. No smile or gentle expression, no cartoon clown or comic madman. Red is confined to the eyes; no detached floating eyeballs, full-body red glow, flames, magical halo, or battle effects. 1016’s face, clothes, and overall silhouette must be clearly different from 1014; he must not be merely the same militiaman recolored with a jar added. Secure one gunpowder clay jar on his back; keep it clearly visible from the front, fastened with straps crossing the shoulders and chest, with a clear but unlit fuse emerging from the jar mouth. Both hands are completely empty: he does not hold, cradle, or protect the jar, throw it, light it, or attack.

Match the actual rendering in image 1 across the full group: clear large forms, clustered value shapes, crisp hard edges, stepped silhouettes, consistent outline weight, lighting direction, and detail density. Images 2 and 3 provide only their respective character identities and must not override image 1’s overall style. Do not copy image 3’s militiaman face onto 1016. Leave clear spacing so characters and their equipment do not overlap.

Landscape 1536x1024, exactly six characters. Use a flat, uniform neutral-grey background with no vignette or glow around figures. Show only the characters: no scenery, ground, horizon, battle effects, text, numbers, labels, watermark, border, or checkerboard. This is a review study of character identity and proportion, not a sprite atlas. Do not create panels or cards, and do not make production-ready sprites intended for direct cropping.
```

### 5.5 v2 负面约束

以下负面约束按角色限定，避免全局禁词误伤 1011 头盔、1011/1012/1015 的剑或 1014 的陶壶。

**中文**

```text
少于或多于六人，角色重复，身份顺序错误，保留1013旗手，保留1051弓手，单人图，多格图，卡片布局，3/4视角，侧面，背面，转身，透视远近，前后错位，脚底不齐，裁切头脚，角色互相重叠，装备遮挡邻人，复制脸，瘦长体型，长腿窄肩，幼态，软萌玩具，Q版，1015空手，1015剑只挂在腰上，只有剑鞘，剑柄与手脱离，剑身缺失，1015铁头盔，1015铁面甲，1015铁板甲，1015链甲，皮甲上缠少量绳子冒充藤甲，藤条没有交错编织，藤甲结构不可辨，1015现代头盔，1015大面积橙色琥珀色亮金，1016普通民兵脸，1016复制1014的脸，1016只是换色的1014，1016微笑或温和表情，1016疲倦眼神，红色溢出眼部，漂浮眼球，卡通小丑，搞笑疯子，全身红光，魔法光晕，1016手持陶壶，1016手抱背罐，1016双手护罐，1016投掷罐子，1016点火，1016无背罐，1016无绳捆，1016无引线，点燃引线，1016多个罐子，1014背负火药罐，1014带引线，现代手榴弹，现代军服，西方奇幻骑士，照片写实，3D塑料，平滑厚涂，喷绘渐变，模糊边缘，随机噪点，灰白光晕，地面阴影，环境场景，文字，编号，Logo，水印，UI，边框，棋盘格。
```

**English**

```text
fewer or more than six characters, duplicated characters, wrong identity order, retaining the 1013 standard-bearer, retaining the 1051 archer, single-character image, grid panels, card layout, three-quarter view, side view, rear view, turned body, perspective depth, staggered positions, inconsistent foot baseline, cropped head or feet, overlapping characters, equipment covering a neighbor, cloned faces, lanky body, long legs, narrow shoulders, childlike body, cute toy, chibi, 1015 empty-handed, 1015 sword only hanging at the waist, sheathed sword only, hilt detached from hand, missing blade, 1015 iron helmet, 1015 iron face mask, 1015 iron plate armor, 1015 chain mail, leather with a few cords pretending to be rattan armor, no visible crossing weave, unreadable rattan structure, modern helmet on 1015, large orange amber or bright-gold areas on 1015, ordinary militia face on 1016, 1016 copying 1014’s face, 1016 as merely recolored 1014, smile or gentle expression on 1016, tired eyes on 1016, red glow spilling beyond the eyes, floating eyeballs, cartoon clown, comic madman, full-body red glow, magical halo, 1016 holding a pottery canteen, 1016 cradling the back-mounted jar, 1016 protecting the jar with both hands, throwing the jar, lighting the fuse, 1016 missing a back-mounted jar, missing rope bindings, missing fuse, lit fuse, multiple jars on 1016, 1014 carrying a back-mounted explosive jar, 1014 with a fuse, modern grenade, modern military uniform, western fantasy knight, photorealism, glossy 3D plastic, smooth painterly rendering, airbrushed gradients, blurred edges, random noise, grey or white halo, ground shadow, scenery, text, numbers, logo, watermark, UI, border, checkerboard
```

### 5.6 v2 验收范围与历史检查项

> **用户验收**：第 3 位 1015 与第 6 位 1016 的形象“尚可”，两者形象已验收。以下保留生成前拟定的技术检查项作历史清单；未逐项确认的内容不以用户的形象验收自动勾选。

- [ ] 六人顺序正确，正面同排、共同脚线、间距完整；整体构图和画风与 v3 参照一致。
- [ ] **比例先目视、后量测**：逐人人工确认实际头顶/盔顶与可见脚底，排除红缨、头饰、剑、盾和背罐；再比较头身、肩位、躯干、腿长与体宽。自动算法只作辅助，不使用未人工复核的比值作硬门槛。
- [ ] 原始检查项：1015 一只手明确握住出鞘剑，手/剑柄/剑身连续可见；无铁头盔；藤编交错结构和层次缩小后仍可读（形象整体已获用户认可；缩小等技术检查未在本对话逐项执行）。
- [ ] 原始检查项：1016 红眼、凶狠失控方向明确且非卡通小丑；身份脸与 1014 清楚不同；背罐、绳捆、未点燃引线和空手均成立（形象整体已获用户认可；逐项技术核验未在本对话执行）。
- [ ] 1021 盾仍在画面左侧且未镜像；1014 仍手持小陶壶，不与 1016 混淆。
- [x] 用户确认 v2 组图中 1015 与 1016 的形象尚可，**仅两者形象已验收**。后续裁切和部署由用户在别的对话处理，本轮未执行。

## 6. 后续裁切及部署交接边界

用户表示会在**别的对话**处理裁切与部署。本对话只记录 v2 两名角色形象已验收，不安排或执行后续制作。

- 后续对话可从 §9.2 的 v2 原图识别第 3 位 1015 与第 6 位 1016，并依据用户当时的具体要求确定裁切、去背、尺寸、落位和部署做法；不要将旧 v1 候选误作已验收身份。
- 旧文档中的 512×512、人体高约 280px 与脚底约 y=414 是旧 101 系的历史目标，最终以该对话核对结果和用户要求为准。
- v2 为不透明 RGB 研究图，用户本次确认的是两者形象；裁切/Alpha/尺寸/导入设置/Prefab 接线及实机效果均未在本对话中验收。

## 7. 原组图技术检查清单（未随形象验收自动通过）

- [ ] 恰好六人，左至右严格为 **1011 / 1012 / 1015 / 1021 / 1014 / 1016**；没有1013、1051或多余角色。
- [ ] 六人都是完整全身、严格正面；双脚同一视觉基线，无透视远近、前后站位、裁切或互相遮挡。
- [ ] 共享v3的短壮成年战士结构和已验收渲染语言；比例先对照头身、肩位、躯干、腿长和体宽，比较时人工确认头顶/脚底，排除红缨、头饰与装备。自动测量只辅助，不采用未经复核的固定比值。
- [ ] 1011重甲刀兵与1021楯兵维持图1可辨认的身份；1021盾在画面左且持盾侧没有镜像错误。
- [ ] 1012具有山贼刀兵/基层民兵身份方向，参考图2没有把组图画风或家族比例带偏。
- [ ] 原始检查项：1015 可读出交错连结的藤编防护结构、握剑且不戴铁头盔（用户已认可形象整体；技术适配未在本对话逐项核验）。
- [ ] 原始检查项：1014 保持手持小陶壶；1016 符合红眼、凶狠失控方向并具有背罐等识别元素（用户已认可 1016 形象整体；逐项技术核验未在本对话执行）。
- [ ] 背景为平匀中性灰；无光晕、暗角、场景、地面、文字、标签、水印或UI。
- [ ] 组图原始背景、比例、人物装备与后续用途的技术适配按后续对话需要逐项核验；用户本轮仅确认两名新兵形象。

> 上述是**组图验收**，不等于最终单人身份图、Alpha、512×512落位或Unity验收。后续各阶段使用各自的验收清单。

## 8. 本轮明确不做（仅文档验收记录）

- 不在本轮组图中制作单人身份候选、walk / attack / hit / dead 或爆炸特效。
- 不把六人组图直接裁切为生产Sprite，不做去背、512×512归一化或批量处理。
- 不新建或修改 Prefab；截至本次检查，`Assets/Resources/EnemyPrefabs/Enemy_1016.prefab` 不存在。
- 不导入Unity、不改现有游戏资源、不运行游戏验收。
- 不把历史1016单人候选作为当前组图输入或默认身份定稿。

## 9. 历史产物与本轮状态

### 9.1 1016单角色候选历史记录（保留审计，不属于当前组图批次）

2026-11-29曾按旧单角色路线生成1016候选。该路线现在被“先六人组图、验收后再做单人身份图”的获批主线取代；候选文件保留，不删除、不覆盖，**不作为当前组图默认输入，也未被选定为正式身份图**。

| 候选 | 文件 | 已记录属性 | HTTP / 耗时 | sha256前12 |
|---|---|---|---|---|
| c1B | `Enemy1016ArtSource/02_IdentityImages/1016_identity_v1_c1B_raw.png` | 1024×1024 ct=6 RGBA | 200 / 48.0s | `5ebf4d8b716b` |
| c2 | `Enemy1016ArtSource/02_IdentityImages/1016_identity_v1_c2_raw.png` | 1024×1024 ct=6 RGBA | 200 / 48.1s | `69f637474b27` |
| c3 | `Enemy1016ArtSource/02_IdentityImages/1016_identity_v1_c3_raw.png` | 1024×1024 ct=6 RGBA | 200 / 43.7s | `85bc620acd96` |

- 历史量测记录称三张均为原生透明；人体占画布约65–72%、底留白9.8–14.2%，未达到当时单人落位目标。这些数值属于旧候选，不代表本轮组图结果。
- 历史审阅板：`Enemy1016ArtSource/02_IdentityImages/1016_identity_v1_candidates.png`；量测：`Enemy1016ArtSource/02_IdentityImages/1016_identity_v1_candidates.measure.json`。
- 历史请求留档：`C:/Users/steam/Pictures/gptGen/enemy1016_identity_v1/`。原参数和提示词仅作历史记录，不复用其单人流程作为当前组图提交方案。

### 9.2 当前组图状态

- 本文保留 v1、v2 历史提示词、生成记录与原技术检查项。v1 组图未通过；v2 中 1015/1016 两者形象经用户反馈“尚可”，已验收。
- **本次仅改文档标记**：用户将在别的对话进行后续裁切和部署；本会话未做裁切、去背、归一化、Unity 导入或 Prefab 改动。

#### 组图 v1 生成记录

| 项 | 结果 |
|---|---|
| 产物 | `_art_process/Authoring/enemy_proportion_lineup_1015_1016_v1/enemy_proportion_lineup_1015_1016_v1.png`（1536×1024 PNG ct=2 RGB，2,039,580 bytes，sha256 `7d1191bdd3b3c988…`） |
| 归档 | `C:/Users/steam/Pictures/gptGen/enemy_proportion_lineup_1015_1016_v1/`（prompt / prompt_cn / negative / request / response / status） |
| 请求 | `gpt-image-2.6-sunburst` / `/v1/images/edits` / 三张 `image[]`（v3 组图 + 1012 身份 + 1014 身份）/ `size=1536x1024` / `quality=max` / 不发 `input_fidelity` / 不发 `background` / `n=1` |
| 结果 | HTTP 200，94.63s；usage in 5083（图 3584）/ out 5488 |
| 脚本 | `Tools/visual_brief/submit_enemy_lineup_1015_1016.py`（提示词真源 `Tools/visual_brief/prompts/enemy_proportion_lineup_1015_1016_v1.*`） |

量测（`enemy_proportion_lineup_1015_1016_v1.measure.json`，分割色 color(116,115,117)）：

| # | bbox | 本体高 | vs 1011 | 脚底 y |
|---|---|---|---|---|
| 1 | 26,328–290,721 | 388 | 1.000 | 721 |
| 2 | 285,352–526,721 | 367 | 0.946 | 721 |
| 3 | 559,353–761,721 | 358 | 0.923 | 721 |
| 4 | 787,352–1013,721 | 356 | 0.918 | 721 |
| 5 | 1043,352–1246,721 | 367 | 0.946 | 721 |
| 6 | 1288,352–1499,721 | 341 | 0.879 | 721 |

- 本地量测观察：恰好 6 个连通域、同脚线 y=721；这只说明基本排布，**不代表比例、身份或画风已经验收通过**。
- **用户反馈（v1 未通过）**：①比例似乎不对；②1015 作为 101 的变体应当手持剑，但返图没有明确握持，藤甲兵造型不符预期且戴铁头盔；③1016 面相需重设计，整体不够疯癫、仍延续民兵形象。
- **比例证据与限制**：按现有脚本自动标点，第 3 位（1015）358 px、0.923×1011，第 6 位（1016）341 px、0.879×1011，而 1011 为 388 px、1012/1014 各 367 px（0.946×）。这些数字不是精确人体测绘：自动头顶识别可能受发型、头盔和道具干扰，v3 标注图里 1011 红缨明显高于头盔，旧工具/标注未证明其线就是有效头顶。下一版逐人先人工确认头部最高点与可见脚底锚点，再对照头身、肩位、躯干、腿长和体宽；不要把旧 `0.94–0.99` 参考带当硬阈值，也不要只靠整体缩放解决结构问题。
- **历史标注注意**：测量 JSON/标注图仍沿用旧六人组图的角色名（从第 3 位开始错位），本图身份应按位置读取：1011 / 1012 / 1015 / 1021 / 1014 / 1016；不能照用 JSON 中旧 `label` 字段判断身份。
- 审阅件：`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v1/enemy_proportion_lineup_1015_1016_v1.annotated.png`（bbox 标注）、`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v1/enemy_proportion_lineup_1015_1016_v1.six_crops.png`（六人同尺度裁切对照）。

#### 组图 v2 生成与用户形象验收记录

**v2 已按本文件 §5 方案提交并生成；用户确认两名角色形象“尚可”，已验收。**

| 项 | 结果 |
|---|---|
| 产物 | `_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.png`（1536×1024 PNG ct=2 RGB，1,903,451 bytes，sha256 `55ed9728a1895b54…`） |
| 归档 | `C:/Users/steam/Pictures/gptGen/enemy_proportion_lineup_1015_1016_v2/` |
| 请求 | `gpt-image-2.6-sunburst` / `/v1/images/edits` / §5.1 三张 `image[]` / `size=1536x1024` / `quality=max` / 不发 `input_fidelity` / 不发 `background` / `n=1` |
| 提示词 | §5.3 中文 / §5.4 English 逐字落地为 `Tools/visual_brief/prompts/enemy_proportion_lineup_1015_1016_v2.{txt,cn.txt,negative.txt}`；参考图清单 `refs_enemy_proportion_lineup_1015_1016_v2.json` |
| 结果 | HTTP 200，157.74s；usage in 5331（图 3584）/ out 5488 |
| 脚本 | `Tools/visual_brief/submit_enemy_lineup_1015_1016.py --version v2`（v1 记录同一脚本 `--version v1`） |

v2 量测（分割色 color(117,115,118)）：

| # | bbox | 本体高 | vs 1011 | 脚底 y |
|---|---|---|---|---|
| 1 | 32,319–304,735 | 413 | 1.000 | 735 |
| 2 | 291,337–532,734 | 395 | 0.956 | 734 |
| 3（1015） | 522,339–767,735 | 392 | 0.949 | 735 |
| 4（1021） | 782,337–1026,735 | 396 | 0.959 | 735 |
| 5（1014） | 1033,340–1251,734 | 393 | 0.952 | 734 |
| 6（1016） | 1262,335–1495,735 | 398 | 0.964 | 735 |

- 自动量测与 v1 对比：1015 从 0.923 → 0.949、1016 从 0.879 → 0.964；脚底基线 734/735（1 px 差）。这些是原自动量测结果，头顶锚点/道具可能带来偏差，不以数字代替用户的形象判断或后续落位核对。
- **用户反馈**：“验收，两者形象尚可，仅更新相关文档标记为已验收即可，我会在别的对话切好部署。”据此仅标记 **v2 中的 1015 与 1016 形象已验收**，不额外宣称整张组图各项指标、Sprite 技术处理或 Unity 接线已验收。
- 审阅件：`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.annotated.png`、`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.six_crops.png`、`_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.measure.json`。
- v2 当时仅提交 1 次，未重试、未改参数；本次只更新文档，未裁切、未改 Unity。后续裁切与部署由用户在别的对话处理；v1 保留作失败审计。
