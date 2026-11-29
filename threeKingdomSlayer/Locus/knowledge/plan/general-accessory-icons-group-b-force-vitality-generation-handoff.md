---
id: kd_9cff0a5c-b3f1-4b28-806c-d0c2fa389211
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 泛用饰品图标｜组图 B「武力与体魄」生成记录与裁切部署交接

> **当前状态：组图 B 已生成并由用户验收；当前待办仅为裁切与 Unity 部署。** 三张饰品组图的唯一当前裁切／部署口径见 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`。本文保留组图 B 的器物身份、生成 prompt、参数和执行记录供追溯；**不要再据本文发起生成**，也不属于 BattleHUD 工作。
>
> **历史注记（生成前）**：早期“可供生成前审批／生成未获批准”状态已被后续请求和用户验收覆盖。

## 1. 目标与内容



> **历史器物与提示词基线（方案阶段）**：下方保留生成前的器物身份、构图、正负向词与参数；实际生成和验收记录见 §11。当前执行应采用 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`，本页不是当前重生任务。

| 格位 | 资产／显示名 | 效果语义 | 物件主体 |
|---|---|---|---|
| 左上 | `Accessory_LifeToAttackBracelet`／霸王手镯 | 当前生命上限按完整区间转为玩家武器攻击力 | 宽、厚、分节、有实体扣件的金属腕镯／护腕 |
| 右上 | `Accessory_AttackCharm`／攻击护符 | 无条件提高玩家武器攻击力，不是全局伤害加成 | 单枚短戟刃／矛锋形兵器挂件；静态展示，不是攻击动作 |
| 左下 | `Accessory_MaxHealthCharm`／力士护符 | 提高最大生命上限；增加上限时当前生命按差值补充 | 宽厚、独立的古代护心甲片／胸肩护片 |
| 右下 | `Accessory_BerserkCharm`／狂战士护符 | 缺失生命越多，武器攻击力和攻击速度越高 | 绷紧的古代皮革战腕，带清楚绑带与暗铁扣件 |

机制表述用于避免语义误画；任何具体数值、百分比、等级、生命条、攻击数值或伤害公式均不进入图像。攻击力只作用于玩家武器，不要画成所有伤害都提升。

## 2. 组图构图与关键区分

- **一张 2×2 组图**，不拆成四次单图请求；每格一件主体，各自居中、近似等视觉权重、格内留安全边距，不跨格、不重叠、不裁切。
- 不画可见格线、UI、槽体、底板、文字、数字、品质标记或背景场景；格间留透明空白以便后续独立切片。
- 霸王手镯是明显宽厚的分节腕镯，与组图 A 已通过的**细窄精密手镯**剪影相反；不出现圆珠、刀刃或生命球。
- 攻击护符是一枚独立的静态兵刃形挂件，只强调单一清楚的刃尖与柄根／挂点，不画完整长兵器、挥砍轨迹或技能特效。
- 力士护符与组图 A 的“多层、受损、带递进凿痕的嵌伤甲片”拉开区别：B 组表现**完整、近对称、宽阔、纵向展开的胸肩护心甲片**，表面完整、无凿痕、无破损，不沿用 A 组甲片的叠层受损轮廓。
- 狂战士护符是没有人体的独立皮革护腕，靠紧束斜向绑带、折痕和一个扣件表达张力；不画血液、伤口或手臂。

### 每件材质与主色方向

| 饰品 | 主材质与主色 | 辅助色 | 剪影/误读控制 |
|---|---|---|---|
| 霸王手镯 | 暗旧青铜、深色金属 | 深褐皮衬、少量暖金铆钉 | 宽厚闭合环体、清楚分节；不能像精密细环 |
| 攻击护符 | 冷钢蓝灰、深铁 | 刃缘银白、少量铜色挂点 | 单枚短刃形挂坠，不画挥舞动作 |
| 力士护符 | 深墨绿／黑漆护甲主体 | 克制的旧铜包边与铆钉、少量浅色受光 | 宽阔、近对称的胸肩护片；完整平面，不像 A 组受损叠甲 |
| 狂战士护符 | 深棕／暗赭皮革 | 暗铁扣、极少暗朱红磨痕 | 独立绑带护腕；不出现血色主体、人体或金属圆环 |

上述是每件分色方向，不是精确色值；全组共享像素绘制和光影语言，不共享统一三色色卡。

## 3. 参考图与职责

本次拟用两张参考图，顺序与职责如下。两张都**只校准风格，不提供组图 B 的器物身份、构图或配色模板**。

1. **当前 HUD 权威参考**：`_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536 RGB，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。只参考总体 HUD 像素块面、对比、材质明暗、暖冷组织和完成度。不得复制 HUD 槽、人物、战场或图中饰品造型。
2. **已验收组图 A 的原始候选**：`_art_process/Authoring/accessory_icons_group_a/accessory_icons_group_a_v1.raw.png`，1536×1024 RGBA，SHA-256 `d32f2c3eaa02887fc31dd335d1ae59c6096b8529370be5619bcc174a3810a255`。只参考实际可读尺度、像素边缘、材质光影、描边厚度与饰品图标的成品完成度。明确不复制其中的滴漏、水钟、受损叠甲、青铜导管、细手镯的任何对象形状、格位、轮廓或颜色配方；不得将 A 组中的任一器物变体塞入 B 组。

不使用被否决的第一批饰品返图／其 prompt、request 或衍生物；不使用 B05 槽体图。A 组原图仅因用户刚确认其验收结果，才列作风格一致性参考；不能作为 A 组器物的变体生成输入或复制母版。若参考文件跨机器缺失或 SHA 不符，先停下请用户确认，不换用其他图。

## 4. 中文正向提示词（校对稿）

```text
生成一张三国题材像素风游戏被动饰品图标组图，横向 3:2 画布，2×2 布局。四格互相独立，每格正好一件饰品器物；各主体居中、视觉权重接近，格内留充足安全边距，不跨格、不重叠、不裁切。每格外部为空透明区域，不绘制格线、框、底板或 UI。
左上格：一只宽厚、沉实的古代金属腕镯／护腕，呈明确闭合环形，环身由数段厚实金属节片拼接，带坚固扣件和少量铆钉；轮廓显著宽于普通细手镯，表达雄厚的生命底子转化为武器力量。材质为暗旧青铜与深铁色，内侧可见深褐皮衬，局部有克制暖金铆钉。主体必须是一件厚重大腕镯，不加宝珠、刀刃或生命符号。
右上格：一枚单独的短戟刃／矛锋形金属挂件，静态展示，只有一个清楚锐利的刃尖、短柄根／套口和一个小型挂点；斜向上摆放，表现直接武器攻击强化。使用冷钢蓝灰、深铁色和干净银白刃缘，造型是一件可佩戴的小型兵刃饰物，不是完整长枪或战斗动作。
左下格：一片完整、宽阔、近对称的古代护心甲片／胸肩护片，单独展示，外轮廓明确呈胸甲与左右肩翼向外展开的形态；具有较大的连续护心主体、宽肩翼和少量固定铆钉，边缘可见厚度，表面完整无损。使用深墨绿黑漆甲面、克制的旧铜边条与铆钉，突出体魄与生命容量。它是可穿戴护甲的独立器物，不是盾牌；不要画成多片横向层叠或受损凿裂甲片。
右下格：一只独立的古代皮革战腕／绑带护腕，由数道紧束的深棕皮带斜向缠绕，结构清楚，配一个暗铁扣件和少量真实使用折痕；用紧绷的绑带方向、两三道贴近主体的短促斜向动势刻线暗示低血时力量与速度爆发。使用深棕、暗赭皮革和暗铁，只允许极少暗朱红作为磨痕，不出现血液或人体。
四件分别以青铜、冷钢、墨绿漆甲、深棕皮革建立不同主色，绝不把全组套成同一组三色模板。共同使用用户已验收的饰品图标像素边缘、结构化色簇、清楚材质体积和厚实深色轮廓。参考图只负责画法与完成度；不得照搬参考图中任何器物。主体在小尺寸下必须先能读出真实器物身份。透明背景，不要场景、投影、环境色、柔光或外发光。
```

## 5. English positive prompt（拟提交文本）

```text
Create one landscape 3:2 sprite-sheet image for a Three Kingdoms-inspired pixel-art game, with four distinct passive accessory icons in a 2-by-2 layout. Each quadrant contains exactly one independent accessory object. Center the objects with similar visual weight and generous safe padding; do not let them overlap, cross cell boundaries, or get cropped. The area outside each object is genuinely transparent. Do not draw cell lines, frames, base plates, or UI.
Top-left: one broad, heavy ancient metal bracelet / wrist guard with an unmistakable closed ring silhouette. Build the band from several thick segmented metal sections with sturdy fasteners and a few rivets. Its silhouette must be substantially wider and heavier than a fine bracelet, suggesting a strong vitality reserve converted into weapon power. Use dark aged bronze and deep iron, with a dark-brown leather lining inside and restrained warm-gold rivets. The main object is a weighty broad bracelet; no orb, blade, or life symbol.
Top-right: one isolated short halberd-blade / spearhead-shaped metal pendant, shown as a static object. Give it one clearly readable sharp tip, a short socket or base, and a small attachment loop. Angle it slightly upward to suggest direct weapon attack power. Use cool steel blue-gray, dark iron, and a clean silver-white blade edge. It is a small wearable weapon-shaped charm, not a full-length spear and not an attack action.
Bottom-left: one complete, broad, nearly symmetrical ancient heart-armor / chest-and-shoulder plate, shown by itself. Give it a clearly wearable chest-and-shoulder armor silhouette with broad bilateral shoulder flanges, one large continuous central breastplate, a few restrained fastening rivets, and visible solid thickness at its edges. The surface is intact and undamaged. Use deep ink-green black lacquer with restrained aged-bronze edging and rivets to suggest bodily resilience and vitality capacity. It is a standalone piece of wearable armor, not a shield; do not make it a row of overlapping horizontal plates or a gouged, damaged armor stack.
Bottom-right: one standalone ancient leather battle bracer made from several tightly bound dark-brown leather straps wrapped diagonally, with a clearly readable structure, one dark-iron clasp, and a few restrained wear creases. Use the taut strap direction and two or three short diagonal motion notches close to the object to suggest strength and speed rising at low health. Use deep brown, dark ochre leather, and dark iron; allow only a trace of muted dark-vermilion abrasion. No blood and no body part.
Give the four objects distinct material-based main colors: aged bronze, cool steel, ink-green lacquered armor, and dark-brown leather. Do not impose one shared three-color palette. Share only the user-approved accessory-icon rendering language: crisp pixel edges, structured color clusters, clear material volume, and a substantial dark outline. References are for rendering style and finish only; do not copy any object from them. Each object must read as its real physical identity at small icon size before any effect cue. Transparent background, with no scenery, cast shadow, environmental color, soft glow, or outer aura.
```

## 6. 中文负向提示词（校对稿）

```text
不要文字、汉字、字母、数字、百分比、生命条、攻击数值、经验条、等级／品质角标、水印；不要 HUD、槽体、UI、框、底板、背景场景、格线或分隔线。不要统一三色色卡，不要把四件画成同款圆环、宝石、徽章或泛用金属挂件；不要跨格、重叠、合并或裁切主体。
霸王手镯格不要细窄腕环、单点准星、生命球、刀刃、手臂或皮肤；攻击挂件格不要多把武器、完整长枪、完整战斧、挥砍、刀光、轨迹、爆炸、火焰或主动技能效果；力士护甲格不要敌人、人体躯干、盾牌、圆镜、披风、手腕护具、受损凿痕、横向叠片或与组图 A 嵌伤甲片相同的轮廓；狂战护腕格不要手臂、拳头、血液、血滴、伤口、骷髅、红色宝石、火焰或金属圆环。
不要复制任一参考图的具体物件、剪影、格位或构图；特别不要复制 HUD 概念图中的任何饰品或槽体，也不要复制 A 组的滴漏、叠甲、导管和细手镯。不要柔焦、平滑渐变、厚涂、照片写实、随机噪点、彩色光晕或遮挡主体的特效。
```

## 7. English negative prompt（拟提交文本）

```text
No text, Chinese characters, letters, numbers, percentages, health bars, attack values, experience bars, level or rarity badges, or watermark. No HUD, slots, UI, frames, base plates, scenery, grid lines, or separators. No shared three-color palette, matching rings, gems, badges, or generic metal charms. Do not cross cells, overlap, merge, or crop objects.
In the life-to-attack bracelet cell: no slender bracelet, single-point crosshair, life orb, blade, arm, or skin. In the attack-pendant cell: no multiple weapons, full-length spear, full battle axe, swinging action, slash trail, projectile trail, explosion, flames, or active-skill effect. In the max-health armor cell: no enemy, human torso, shield, round mirror, cloak, wrist guard, damaged gouges, horizontal plate stack, or the same silhouette as the shredded armor plate in Group A. In the berserker-bracer cell: no arm, fist, blood, blood droplets, wound, skull, red gemstone, flames, or metal ring.
Do not copy any specific object, silhouette, cell placement, or composition from either reference. In particular, do not copy any accessory or slot from the HUD concept, and do not reproduce Group A's water clock, layered armor plate, conduit, or thin bracelet. No soft focus, smooth gradients, painterly rendering, photorealism, random noise, colored halo, or effects obscuring the objects.
```

## 8. 拟请求参数与通道

以组图 A 实际成功调用为技术基线，本组如获批准，建议沿用**带参考图的编辑接口**：

| 项目 | 拟议值 |
|---|---|
| Endpoint | `POST https://api.muskapis.com/v1/images/edits`，multipart/form-data |
| `image[]` | 按 §3 顺序传 2 张参考图：HUD 权威概念图、A 组已验收原始 RGBA 组图 |
| Model | `gpt-image-2.6-sunburst` |
| Size | `1536x1024` |
| Quality | `max` |
| Output format | `png` |
| Background | `transparent` |
| `n` | `1`，只发一张组图 |
| `input_fidelity` | 沿用组图 A 实际请求，省略；quality=max 独立保持 |
| 请求数 | 一次；失败／超时不自动重发，不自动换路由、参数或模型 |
| 正负向词 | §5 English positive + 空行 + §7 English negative；中文稿用于语义校对 |

组图 A 原请求是单参考图，所以本组加入第二参考图属于**新的参考图组合**，仍须在生成对话逐项确认并获得明确批准。`input_fidelity` 省略是拟议值，不代表锁定轮廓；严格的反复制约束仍需视觉检查。

## 9. 生成时点验收清单（历史记录）

> 组图 B 当前已由用户验收。本节留作生成记录中的视觉与文件检查清单，不表示本组仍待用户审图，也不改变当前裁切／部署交接的权限边界。

- [ ] 一张画布中正好四件，2×2 顺序为霸王手镯／攻击刃挂件／力士胸甲／狂战皮革护腕；无第五件、无重复、无跨格或裁切。
- [ ] 小尺寸可直接区分宽厚腕镯、单刃挂件、完整宽阔胸肩甲片和绑带皮革护腕。
- [ ] 霸王手镯明显宽厚，不像组图 A 的精密细手镯；攻击挂件是静止单件，不像主动攻击技能；力士胸甲完整无损，不像 A 组受损叠甲；狂战护腕无人体、血液或伤口。
- [ ] 材质与主色各异，未回到统一三色色卡；主体轮廓先于装饰可读。
- [ ] 没有复制参考图的物件身份和构图；无文字、数值、UI、格线、底板、背景或外发光。

### 文件与透明度

- [ ] PNG 可读取，尺寸 `1536×1024`。
- [ ] 读取 PNG Color Type／Alpha 实证；Color Type 6 才是 RGBA。查看器棋盘预览不作 Alpha 证据。
- [ ] 四角和格外空白有实际透明度；无绘入棋盘格、白底／灰底、地影、环境色或明显光晕。
- [ ] 视觉／机械任一项失败时，只保存并报告候选和证据；不自动抠图、修图、切片、重试、改 Prompt 或导入 Unity。

生成成功只表示提供候选供用户审图；不等于美术验收、单件切片完成、资源导入或 `AccessoryDefinition.icon` 接线完成。

## 10. 历史审批与范围边界

本节记录的是当时生成前的审批要求；组图 B 已经生成并由用户验收，禁止据此再发生成请求。当前待办仅见首段与饰品裁切／部署交接。图像裁切、切片、Unity 导入与 Icon 接线按当前外部 AI 交接处理，不代表本对话已经执行。

## 11. 执行记录（2026-11-29：已生成 v1，真透明）

> 用户指示“根据新的文档内容发起生成”。按 §8 提案执行：edits + 两张参考图，参数与 §5 `quality=max` 同；未发 `input_fidelity`。

| 项目 | 实际值 |
|---|---|
| 通道 / 模型 | `POST /v1/images/edits`、`gpt-image-2.6-sunburst` |
| `image[]` 顺序 | ① 概念图 3,333,141 B / `d0cf1c85…78eb0`　② A 组原图 1,839,360 B / `d32f2c3e…0a255`（两张哈希均已预先核对一致）；multipart 5,178,135 B，`image_parts=2` |
| 参数 | `size=1536x1024`、`quality=max`、`output_format=png`、`background=transparent`、`n=1`；未发 `input_fidelity` |
| Prompt | §5 English positive + 空行 + §7 English negative，程序化抽取：3,213 + 1,354 = 4,570 字符 |
| request id | `20261128154543471877718WNMeHrkO` |
| 响应 | HTTP 200，82.3 s，无重试 |
| 图片 | `accessory_icons_group_b_v1.raw.png`，2,040,349 B，SHA-256 `92ed606b1d11f3be8b623c1988e1410be7b615845a7c5a1d5221b3b841fa4e57` |

### 11.1 机械校验（实测）

| 检查 | 实测 |
|---|---|
| IHDR | 1536×1024，8 bit，**color_type 6 = RGBA** |
| Alpha | min 0 / max 254（无 255）；全透明 62.34% |
| 四角 Alpha | 0 / 0 / 1 / 0 |
| 行分隔 | 完全空行带 `y=492–525`（34 行，比 A 组的 96 行窄）；上边距 55 行、下边距 34 行 |
| 四象限 ink_ratio | 左上 0.4139、右上 0.1783、左下 0.5079、右下 0.2990 |

### 11.2 用户验收与部署边界

- 组图 B 已生成，且用户已确认验收；§9 的清单是生成时的检查表，不再表示待审。
- 生成记录时点尚未做抠图、切片、赋值 `AccessoryDefinition.icon`、导入 Unity、改池或运行游戏；当前 12 枚的裁切与 Unity 部署由外部 AI 按 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md` 执行。
- 预览：`…group_b_v1.preview_dark.png` / `…preview_light.png`（768×512 合成）。
- 留档：`_art_process/Authoring/accessory_icons_group_b/`；生成脚本路径仅作历史记录。
