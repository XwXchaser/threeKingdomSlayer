---
id: kd_b3461b5d-4c3d-45b3-98da-d7491b1b32ed
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

> **当前状态更正｜三组共 12 件均已生成并由用户验收；裁切／Unity 部署待交接执行。** 前四件、组图 A、组图 B 用户均已确认通过。详见 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`。本方案早期“仅方案／尚未批准生图”等文字描述的是相应生成前时点，不再代表当前状态；其中 B 组现行对象与提示词稿另见 `plan/general-accessory-icons-group-b-force-vitality-generation-handoff.md`，只作为生成审计，不再作为重生任务。

# 泛用饰品图标｜剩余八件双组图生成计划

> **状态：组图 A 已由用户验收；组图 B 在此计划编写时尚未发送。** 该段落是 2026-11-29 计划阶段的历史状态，后来组图 B 也已生成并获用户验收；不要以此作为当前待办。完整 12 件当前状态与外派裁切／部署任务见 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`。
>
> 本文件原有后续八件分组与 prompt 为设计／生成阶段记录，不再授权重新生成；BattleHUD 工作不在本文件范围。

## 1. 目标、范围与共通边界

为下列八件饰品准备两张 2×2 透明组图，每张四件：

1. **器械与命中机制组**：冷却护符、嵌伤护符、炼狱导管、精密手镯。
2. **武力与体魄组**：霸王手镯、攻击护符、力士护符、狂战士护符。

共同视觉语言沿用项目当前 HUD 的像素块面、阶梯轮廓、材质体积与清楚对比；每种器物使用适合其材质的独立主色，不再给所有饰品套相同三色配方。单件必须以主体剪影优先，效果符号只能辅助，不要画成槽、卡片或战斗 HUD 元件。

### 边界

- 每张图是一张四格组图，不改成逐件单图；每格一件，不得跨格、重叠、合并或裁切。
- 不默认扩展到其余已处理的四件，也不混入主动武装图标、HUD 槽体、布局或界面元素。
- 不烘焙数值、百分比、名称、品质／等级、文字、计数或游戏 UI。
- 被否决的第一批饰品返图及其 prompt/request/衍生图不作风格、构图、器物或色彩参考；不得修改、裁切、抠图或作为输入图。
- 本文是计划，不授权 API 调用、重试、修图、抠图、切片、资产导入、Unity 引用修改或接线。

## 2. 饰品身份与机制约束

机制依据 `plan/general-accessory-mechanics-handoff-20261126.md` 与 `plan/general-accessory-damage-rules-20261126.md`，资产身份以当前 `Assets/ScriptableObjects/Equipment/Accessories/` 中的 `AccessoryDefinition` 为准。

| 组 | 格位 | 资产／显示名 | 当前机制 | 已同意的物件方向 |
|---|---|---|---|---|
| A | 左上 | `Accessory_CooldownCharm`／冷却护符 | 降低影之武装冷却；只作用于主动武装冷却 | 铜制滴漏／水钟，有上部蓄水、细窄流道和下部承水的清楚纵向轮廓 |
| A | 右上 | `Accessory_ShredCharm`／嵌伤护符 | 敌人每次受到伤害后减伤逐步下降，有单次幅度与削减上限 | 层叠冷铁甲片，呈现多次递进凿痕和局部楔口翘起 |
| A | 左下 | `Accessory_InfernalConduit`／炼狱导管 | 武器／主动技能命中附加灼烧并减少主动冷却；同一手势的减冷却最多触发一次；灼烧 DoT 不继续触发 | 中空青铜导管／短节流管，热流穿过管腔并少量逸出；器物是主体，不是武器机关 |
| A | 右下 | `Accessory_PrecisionBracelet`／精密手镯 | 按一次手势攻击实际造成伤害的不同敌人数调整收益；单目标最高 | 细窄、精巧的腕镯，中央单一小孔或瞄点 |
| B | 左上 | `Accessory_LifeToAttackBracelet`／霸王手镯 | 实时读取生命上限，按完整区间转为玩家主武器固定攻击力 | 厚重、宽身、分节式金属腕镯／护腕 |
| B | 右上 | `Accessory_AttackCharm`／攻击护符 | 无条件提高玩家武器攻击力；被动、道具和大招不吃该攻击力 | 一枚单独的短戟刃／矛锋形兵器挂件，刃体清楚、构图直接 |
| B | 左下 | `Accessory_MaxHealthCharm`／力士护符 | 提高最大生命；增加上限时当前生命按差值补充 | 宽厚护心甲片／胸肩护片，层叠承重结构清楚 |
| B | 右下 | `Accessory_BerserkCharm`／狂战士护符 | 生命缺失比例越高，攻击力与攻击速度越高；按缺失比例分档 | 绷紧的皮革战腕与金属扣，少量磨损，配短促斜向动势 |

“层叠甲片”是描述嵌伤图标的独立小器物，不意味着游戏存在对应通用防御模型；图标只表达反复受击逐步削弱防护的主题，不暗示公式、时间或所有 DoT 规则。攻击力提升只指武器攻击，不应在图形中暗示全局所有伤害提高。

## 3. 组图 A｜器械与命中机制

### 3.1 格位、轮廓和色彩

| 格位 | 主体 | 第一识别点 | 专属材质／色彩方向 | 避免的误读 |
|---|---|---|---|---|
| 左上 | 古代铜制滴漏／水钟 | 纵向蓄水器与细窄流道 | 暗青铜、旧铜绿极少、冷水蓝白小高光 | 不像手镯；不出现刻度数字或现代钟表盘 |
| 右上 | 冷铁层叠甲片 | 多道递进凿痕与一处轻微翘起的楔口 | 蓝灰冷铁、深色板缝、凿痕冷白高光 | 不画成一刀劈碎；不画敌人、刀或随机龟裂 |
| 左下 | 中空青铜导管 | 短管腔与可辨认的进／出口，少量热流穿行 | 深铜、炭褐、极少橙金热光 | 不像炮管、喷火装置或主动武器；火焰不能遮住管体 |
| 右下 | 精细窄腕镯 | 细环结构与中央单一小孔／瞄点 | 冷银、深刻槽、少量暖金针点 | 不像枪械准星、瞄准镜或霸王宽护腕 |

### 3.2 中文正向提示词

```text
生成一张三国题材像素风游戏被动饰品图标组图，横向 3:2 画布，2×2 均分布局。四格互相独立，每格正好一件真实器物；主体居中、视觉权重接近、保留充足格内边距，不跨格、不重叠、不裁切。四格均为真实透明背景，不画可见分隔线、边框、底板或 UI。
左上格：一件可辨认的古代铜制滴漏／水钟，纵向器形，上部小型蓄水腔、清楚的细窄流道和下部承水结构；用暗青铜、旧铜褐色和少量冷水蓝白高光表现时间流动。器形优先，不画钟面或数字。
右上格：一片厚实的层叠冷铁甲片，三层左右的甲片边缘清楚，表面有几道方向一致、由浅到深的递进凿痕，一处楔口轻微翘起，表达反复受击后防护逐步被削弱；用蓝灰冷铁、深色板缝和克制的冷白凿痕高光。
左下格：一段短而厚壁的中空青铜导管／节流管，清楚看见管腔、入口和出口；一股细小的橙金热流沿管腔穿过并从出口少量逸出，导管本身仍是主体；用深铜、炭褐和少量橙金强调温热。
右下格：一只细窄、精工制作的古代金属腕镯，轮廓纤细但结实，中央仅有一个明确的小孔或单点准心刻记，表达集中命中；用冷银、深刻槽和单一微小暖金瞄点。
整体采用清晰阶梯状像素边缘、结构化色簇、硬边材质明暗和干净深色轮廓，保持三国像素游戏的厚实完成度；四件主色依据铜器、冷铁、热流和精细金属分别选择，绝不套统一三色色卡。每件缩小后仍先读出器物身份。格外区域真实透明，无背景、地面影、柔光或环境色。
```

### 3.3 English positive prompt

```text
Create one landscape 3:2 sprite-sheet image containing four distinct Three Kingdoms-inspired pixel-art passive accessory icons in an evenly spaced 2-by-2 layout. Each quadrant contains exactly one independent physical object, centered with similar visual weight and generous inset padding. Keep every object inside its own cell: no crossing, overlap, or cropping. The background in every cell must be genuinely transparent. Do not draw visible separators, borders, panels, base plates, or UI.
Top-left: a recognizable ancient Chinese bronze water clock / clepsydra with a vertical silhouette, a small upper reservoir, a clearly visible narrow channel, and a lower receiving vessel. Use dark aged bronze and muted copper-brown with only a small cool blue-white water highlight to suggest time flowing. The physical vessel is primary; no clock face or numbers.
Top-right: a substantial layered cold-iron armor plate, with about three clearly separated overlapping plates. Add several aligned impact gouges that progress from shallow to deeper, plus one slightly lifted wedge at a seam, suggesting protection being gradually weakened through repeated hits. Use blue-gray iron, deep plate seams, and restrained cool-white highlights on the gouges.
Bottom-left: a short, thick-walled hollow bronze conduit / flow tube with a clearly visible bore, inlet, and outlet. A small orange-gold heated stream travels through the channel and escapes only slightly at the outlet; the conduit itself remains the main object. Use dark bronze, charcoal-brown, and a restrained orange-gold heat accent.
Bottom-right: a slender, finely made ancient metal bracelet, narrow but sturdy, with exactly one small aperture or single-point aiming mark at its center to suggest concentrated hits. Use cool silver, dark engraved grooves, and one tiny warm-gold point.
Render all four with crisp stepped pixel edges, structured pixel clusters, hard-edged material shading, and a clean dark outline, with the substantial finish of a Three Kingdoms pixel game. Give each object its own material-based colors—bronze vessel, cold iron, heated conduit, and fine metal—and do not impose one shared three-color palette. Each icon must remain recognizable at small size, with the object identity read before any effect cue. The space outside all objects is genuinely transparent, with no scenery, ground shadow, soft glow, or environmental color.
```

### 3.4 中文负向提示词

```text
不要文字、数字、字母、刻度数字、百分比、等级／品质标记、水印；不要 UI、槽体、边框、底板、背景场景、地面、分隔线或拼版线；不要统一三色色卡，不要把四件做成同款圆环、宝石、徽章或挂坠；不要合并、重叠、跨格或裁切主体。
滴漏格不要腕镯、现代钟表、表盘、沙漏数字、玻璃实验器皿；嵌伤格不要敌人、武器、单次爆裂、完全碎裂甲片或随机裂纹；导管格不要炮管、枪械、炮口、兽首喷火机关、火焰喷射器或大团火焰；精密手镯格不要枪械零件、现代瞄准镜、十字准星 UI、宽厚手铠或第二个圆环。不要柔焦、平滑渐变、厚涂、照片写实、随机噪点、辉光外溢或遮挡主体的特效。
```

### 3.5 English negative prompt

```text
No text, numbers, letters, numbered graduations, percentages, level or rarity badges, or watermark. No UI, slots, frames, base plates, scenery, ground, separators, or layout lines. No shared three-color swatch, matching rings, gems, badges, or generic pendants. Do not merge, overlap, move objects across cells, or crop them.
In the water-clock cell: no bracelet, modern clock, watch face, numbered dial, or glass laboratory vessel. In the armor cell: no enemy, weapon, single explosive break, completely shattered plate, or random cracks. In the conduit cell: no cannon barrel, firearm, muzzle, beast-head flamethrower, flame thrower, or large fireball. In the precision-bracelet cell: no firearm part, modern scope, crosshair UI, heavy gauntlet, or second ring. No soft focus, smooth gradients, painterly rendering, photorealism, random noise, spreading glow, or effects obscuring the objects.
```

## 4. 组图 B｜武力与体魄

### 4.1 格位、轮廓和色彩

| 格位 | 主体 | 第一识别点 | 专属材质／色彩方向 | 避免的误读 |
|---|---|---|---|---|
| 左上 | 霸王宽腕镯 | 宽、厚、分节、实体扣件 | 暗旧青铜、深褐皮衬、少量暖金铆钉 | 不像精密细环；不放生命球、武器或数值符号 |
| 右上 | 单枚短戟刃／矛锋挂件 | 单刃尖锋和柄根连接 | 冷钢蓝灰、深铁、刃缘银白 | 不画成挥砍动作或主动技能图标；仅一件挂坠 |
| 左下 | 护心甲片 | 横向厚重的胸肩护片和层叠结构 | 蓝灰铁、深缝、冷白边缘高光 | 不像无伤披风、圆盾或腕镯 |
| 右下 | 皮革战腕 | 紧束绑带、扣件和短促斜向张力 | 深皮革棕、暗铁、极少暗朱红磨痕 | 不用血迹、血滴、红色宝石；不表现裸露人体 |

### 4.2 中文正向提示词

```text
生成一张三国题材像素风游戏被动饰品图标组图，横向 3:2 画布，2×2 均分布局。四格互相独立，每格正好一件真实器物；主体居中、视觉权重接近、保留充足格内边距，不跨格、不重叠、不裁切。四格均为真实透明背景，不画可见分隔线、边框、底板或 UI。
左上格：一只宽大厚实的古代金属腕镯／护腕，分节叠片和坚固扣件清楚可辨，内部可有深棕皮衬；轮廓明显宽厚、沉稳、有重量；以暗旧青铜、深褐皮革和少量暖金铆钉表现生命积累转化为力量的厚重感，不画宝珠、刀刃或数值。
右上格：一枚独立的短戟刃或矛锋形金属挂件，只有一件，刃尖和柄根结构清楚，方向斜向上但保持静态展示；用冷钢蓝灰、深铁色和清晰银白刃缘表现直接武器攻击强化，不画挥砍动作或攻击特效。
左下格：一片宽厚的古代护心甲片／胸肩护片，横向展开，至少两层坚实甲片和明显护心结构，边缘有厚度；用蓝灰铁、深色接缝和冷白边缘高光表达生命容量与承载力。它是单片小型护甲器物，不附着在人身上。
右下格：一只绷紧的古代皮革战腕护具，几圈明确的皮带缠束、一个小型暗铁扣件和少量磨损折痕，构图略带短促斜向张力，暗示缺血时爆发力量与速度；用深皮革棕、暗铁和极少暗朱红擦痕，不出现血液。
整体采用清晰阶梯状像素边缘、结构化色簇、硬边材质明暗和干净深色轮廓，保持三国像素游戏的厚实完成度；宽青铜腕镯、冷钢单刃、蓝灰护甲、深棕皮革分别使用独立主色，绝不套统一三色色卡。四件缩小后仍能读出不同器物剪影。格外区域真实透明，无背景、地面影、柔光或环境色。
```

### 4.3 English positive prompt

```text
Create one landscape 3:2 sprite-sheet image containing four distinct Three Kingdoms-inspired pixel-art passive accessory icons in an evenly spaced 2-by-2 layout. Each quadrant contains exactly one independent physical object, centered with similar visual weight and generous inset padding. Keep every object inside its own cell: no crossing, overlap, or cropping. The background in every cell must be genuinely transparent. Do not draw visible separators, borders, panels, base plates, or UI.
Top-left: a broad, thick ancient metal bracelet / wrist guard with clearly readable segmented overlapping plates and sturdy fasteners; a dark-brown leather lining may show inside. Its silhouette must feel wide, weighty, and substantial. Use dark aged bronze, deep leather brown, and a few restrained warm-gold rivets to suggest accumulated vitality converted into strength. No orb, blade, or numeric symbol.
Top-right: one isolated short halberd blade or spearhead-shaped metal pendant. Show a single clear pointed blade and its short socket / base, angled slightly upward but displayed as a static object. Use cool steel blue-gray, dark iron, and a crisp silver-white edge to represent direct weapon attack power. No swinging action or attack effect.
Bottom-left: one broad ancient heart-armor plate / chest-and-shoulder guard, horizontally spread, with at least two solid layered plates and a clearly defined central protective section. Show its thickness at the edges. Use blue-gray iron, deep seams, and cool-white edge highlights to suggest bodily capacity and resilience. It is a standalone small armor object, not worn by a person.
Bottom-right: a tightly bound ancient leather battle bracer with several clearly visible leather wraps, one small dark-iron clasp, and restrained wear creases. Give it a slight short diagonal tension to suggest strength and speed rising under low health. Use deep leather brown, dark iron, and only a trace of muted dark-vermilion abrasion; no blood.
Render all four with crisp stepped pixel edges, structured pixel clusters, hard-edged material shading, and a clean dark outline, with the substantial finish of a Three Kingdoms pixel game. Give the broad bronze wrist guard, cool-steel blade, blue-gray armor, and dark leather bracer distinctly different material-based main colors; do not impose one shared three-color palette. All four silhouettes must remain distinct and recognizable at small icon size. The space outside all objects is genuinely transparent, with no scenery, ground shadow, soft glow, or environmental color.
```

### 4.4 中文负向提示词

```text
不要文字、数字、字母、百分比、等级／品质标记、水印；不要 UI、槽体、边框、底板、背景场景、地面、分隔线或拼版线；不要统一三色色卡，不要把四件做成同款圆环、宝石、徽章或挂坠；不要合并、重叠、跨格或裁切主体。
霸王手镯格不要细窄腕环、精密准点、生命球、刀刃或手臂人物；攻击挂件格不要多把武器、完整长枪、刀光、砍击轨迹或主动技能特效；力士甲片格不要人物、穿着甲胄的躯干、盾牌、圆镜、披风或腕甲；狂战战腕格不要手臂、拳头、血液、血滴、伤口、骷髅、红色宝石、火焰或金属圆环。不要柔焦、平滑渐变、厚涂、照片写实、随机噪点、辉光外溢或遮挡主体的特效。
```

### 4.5 English negative prompt

```text
No text, numbers, letters, percentages, level or rarity badges, or watermark. No UI, slots, frames, base plates, scenery, ground, separators, or layout lines. No shared three-color swatch, matching rings, gems, badges, or generic pendants. Do not merge, overlap, move objects across cells, or crop them.
In the life-to-attack bracelet cell: no slender bracelet, precision aiming point, life orb, blade, or human arm. In the attack-pendant cell: no multiple weapons, full-length spear, slash trail, swing arc, or active-skill effect. In the max-health armor cell: no person, armored torso, shield, round mirror, cloak, or wrist guard. In the berserker-bracer cell: no arm, fist, blood, droplets of blood, wound, skull, red gemstone, flames, or metal ring. No soft focus, smooth gradients, painterly rendering, photorealism, random noise, spreading glow, or effects obscuring the objects.
```

## 5. 两张组图共用的参考图职责与参数

### 参考图

唯一建议风格参考仍为 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。

只参考其像素块面、轮廓对比、金属／木材／布料的体积光影、暖冷关系和 HUD 整体完成度；不复制该图 HUD 槽体、场景、徽章或小饰品样例的形状、构图和配色。不要输入 B05 饰品槽作为饰品主体参考。绝不输入被否决的首批饰品图、其裁片或衍生版本。若跨机器缺失权威参考图，应由用户提供或确认正确文件并核对 SHA，不擅自改用其他参考。

### 参数草案（每组各一次请求）

| 项目 | 每张组图拟议值 |
|---|---|
| 任务 | 一次文生图，四件饰品组成单张 2×2 组图 |
| Endpoint | `POST https://api.muskapis.com/v1/images/generations` |
| Model | `gpt-image-2.6-sunburst` |
| Size | `1536x1024` |
| Quality | `max` |
| Output | `png` |
| Background | `transparent` |
| Count | `n=1` |
| `input_fidelity` | 不适用，拟采用文生图 |
| Prompt | 对应组的英文正向词 + 英文负向词；中文稿用于语义审阅，除非获批者明确要求，不重复拼入请求 |

这些是待生成对话确认的参数建议，不是已执行请求。任何实际参数、参考图、提示词、格位或数量变化，须在生成前重新展示并取得批准。不得自动重试、追加候选、改变模型／画布／质量／背景或改为四次单图。遇超时先确认真实请求结果，不能盲目重发。

## 6. 验收标准（每张组图独立检查）

### 语义、剪影与构图

- [ ] 一张图中恰好四件，格位与本计划相符；一格一件、等权重、边距充足、不跨格、不重叠、不裁切。
- [ ] 组图 A 四件小尺寸仍分别读作滴漏、水钟冷却器；递进凿伤的层叠甲片；中空导管；细窄精准腕镯。
- [ ] 组图 B 四件小尺寸仍分别读作厚宽分节腕镯；单一短戟刃／矛锋挂件；宽厚护心甲片；皮革战腕。
- [ ] 每件遵守对应效果语义，器物身份是主体，辅助符号不误导为真实机制以外的疾病、全局伤害、特定武器、医疗、元素或主动技能。
- [ ] 材质主色彼此区别，不统一套三色；像素边缘、明暗结构和细节在小尺寸下可辨。
- [ ] 无文字、数字、UI、槽框、底板、场景、格线、品质标记和可读公式。

### 文件与透明度

- [ ] PNG 可读取且尺寸为批准值 `1536×1024`。
- [ ] 检查 PNG Color Type／实际 Alpha：RGBA／Color Type 6 才表示图像有 Alpha；RGB／Color Type 2 不可称为透明图。
- [ ] 检查四角与所有格间空白确实透明；查看器棋盘预览不是 Alpha 证据。
- [ ] 检查透明边缘，无画入棋盘格、背景底色、地影、光晕或色溢。
- [ ] 若格位、语义、透明或边缘不合格，保存证据并停止报告；不自动修图、抠图、切片、重试或替换版本。

生成成功只表示有候选供用户审阅，不等于用户美术验收；该验收也不等于图标已切片、已入库或已接入 Unity。

## 7. 给后续生成对话的执行入口

1. 先读 `memory/task-start-workflow-entry.md`、`memory/user-preference.md`、`skill/workflows/image-asset-generation.md` 和 `skill/gpt-image-generation.md`。
2. 核实 HUD 权威参考图路径和 SHA；确认被否决的首批饰品返图不在输入参考中。
3. 每次只生成用户指定的一张组图；用户要做组图，不得擅自改成单件图或两组一并生成。
4. 发送 API 前展示该组完整中英文正负向提示词、实际 reference 职责、model、size、quality、background、output format 和 `n`，等待明确批准。本文的“同意”只确认器物方向和分组计划，不代表实际 prompt 与请求参数已审批。
5. 只做获批范围内的生成与机器／视觉检查；不自动开展抠图、裁切／切片、Unity 导入或 Icon 接线。

## 8. 状态记录

- **当前生成状态**：三组（首批四件、组图 A、组图 B）合计 12 件已生成并由用户验收；当前没有尚未生成的饰品图标。裁切与 Unity 部署由外部 AI 按 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md` 处理。

## 9. 历史执行记录（2026-11-29 当时：组图 A 已生成 v1，组图 B 尚未发）

> **时间边界**：本节记录当时只生成 A 组且 B 组尚未发送请求的事实。之后组图 B 已生成并由用户验收；所有组图均已验收。此历史状态不代表当前待办。保留下面的请求、参数与机械验证数据供审计。



> 用户指示“根据新的生成方案发起生成”。按 §7 “每次只生成用户指定的一张组图”，本次只发**组图 A**（按计划先后）；B 组未动。通道与 §5 的“文生图”不同：沿用上一批用户的决定，**带概念图走 `/v1/images/edits`**（generations 通道无法接受 §5 的“唯一风格参考”）；其余参数全部按 §5。

| 项目 | 实际值 |
|---|---|
| 通道 / 模型 | `POST /v1/images/edits`、`gpt-image-2.6-sunburst` |
| 参数 | `size=1536x1024`、`quality=max`、`output_format=png`、`background=transparent`、`n=1`；未发 `input_fidelity` |
| 参考 | 仅概念图 3,333,141 B / SHA `d0cf1c85…78eb0`，`image[]` 1 张；multipart 3,337,367 B |
| Prompt | 本文 §3.3 English positive + 空行 + §3.5 English negative，程序化抽取：2,406 + 895 = 3,304 字符 |
| request id | `20261128152847471522784Gl3dMfnA` |
| 响应 | HTTP 200，89.8 s，无重试 |
| 图片 | `accessory_icons_group_a_v1.raw.png`，1,839,360 B，SHA-256 `d32f2c3eaa02887fc31dd335d1ae59c6096b8529370be5619bcc174a3810a255` |

### 9.1 机械校验（实测）

| 检查 | 实测 |
|---|---|
| IHDR | 1536×1024，8 bit，**color_type 6 = RGBA** |
| Alpha | min 0 / max 254（无 255，与项目历史一致）；全透明 64.63% |
| 四角 Alpha | 0 / 0 / 1 / 0 |
| 行分隔 | 完全空行带 `y=542–637`（96 行）；上边距 25 行，下边距 80 行 |
| 列分隔 | 中部 `x≈700–840` 空列（列中心 x=720/736/752/768/784/800 均为 0） |
| 四象限 ink_ratio | 左上 0.2999、右上 0.4126、左下 0.3576、右下 0.2368 |

### 9.2 边界与待办

- 该时点只完成 A 组生成与机械校验；之后用户已确认 A、B 两组以及首批四件均通过审图。
- 当时未做抠图、切片、赋值 `AccessoryDefinition.icon`、导入 Unity、改池或运行游戏；当前 12 枚裁切与部署仍待外部 AI 按 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md` 执行。
- 预览（仅供查看，不是资产）：`…group_a_v1.preview_dark.png`、`…preview_light.png`（均 768×512 合成）。
- 留档：`_art_process/Authoring/accessory_icons_group_a/`；脚本 `Library/Locus/tmp/hud_atlas_gen/gen_accessory_icons_group_a_v1.py`。
