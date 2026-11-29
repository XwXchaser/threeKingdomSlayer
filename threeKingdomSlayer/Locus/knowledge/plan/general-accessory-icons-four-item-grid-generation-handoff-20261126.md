---
id: kd_a8afb80e-3785-43eb-bce1-c7e81df0e189
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 泛用饰品图标｜四件组图生成交接

**当前状态：四件组图已由用户验收；当前仅待裁切／部署**：原始组图和逐格裁切、Unity 引用交接见 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`。下方原有的生成前构想与提示词是历史方案及审计记录，不代表待生成工作。本文只涉及饰品内容图，和 BattleHUD 生成文件分离；本交接本身不授权实际裁切或 Unity 接线。

> **历史方案（截至生成前）**：当时该组尚未生成。该状态已被后续生成与用户验收覆盖，不要据此重发请求。

## 1. 本轮目标与边界

在一张透明画布里生成四件互相独立的饰品图标，构图为 2×2。四件都应有明确物件剪影和区别于其他件的材质色彩，不再套用第一批被否决图像所呈现的统一三色色卡。每格内主体居中、等视觉权重、不跨格、不裁切；不画可见分隔线、UI 槽框或背景板。

本轮交接内容包括：四件身份与机制语义、组图格位、完整中英文正负向提示词、参考图职责、建议模型与请求参数、验收和失败停机规则。

本轮不包括：真实 API 调用、生图授权、自动重试或替换模型、透明图后处理／抠图、裁切／切片、导入 Unity、修改任何 `AccessoryDefinition.icon`、资产接线或 BattleHUD 内容。

## 2. 资产身份与机制语义（用于防止画错）

| 格位 | 资产 | 效果语义 | 用户确认的器物身份 |
|---|---|---|---|
| 左上 | `Accessory_DotCharm` / 持续伤害护符 | 所有持续伤害提高，每跳结算；不局限于疾病或灼烧 | 古代青铜熏炉，少量持续细烟仅作持续作用提示 |
| 右上 | `Accessory_ReviveCharm` / 防身护符 | 饰品提供额外复活机会；用饰品次数优先，复活后按最大生命比例恢复；次数用尽后移除此饰品 | 完整的人形木制人偶，轻微修复裂纹提示替身复起 |
| 左下 | `Accessory_ExpCharm` / 升级护符 | 获得经验时额外增加经验 | 编联并稍微展开的记功木牍；只用抽象记功刻槽，不出现可读文字 |
| 右下 | `Accessory_FullHealthCharm` / 无伤护符 | 生命全满时提高玩家武器攻击力，受伤后条件失效 | 完整、平整、无破损的古代武将披风 |

效果数字、层级、复活次数、生命百分比、文字名称、经验条、等级和其他运行时信息都不烘焙进图标。防身护符的木人偶代表替身承受致命伤后仍可复起，不代表医疗或无限复活；披风代表完好状态，不应画成盾牌或护甲。

## 3. 组图格位与画布

- **版式**：单张横向 3:2 组图，2 列 × 2 行；不绘制分格线。
- **画布建议**：1536×1024 px；每格逻辑区域约 768×512 px。每件主体保持在本格内，四件视觉权重接近；每格预留内边距，主体约占格高 70%–78%。木牍和披风可充分利用横向空间，不强行压成圆形徽章。
- **格位次序**：左上熏炉；右上木人偶；左下记功木牍；右下披风。禁止互换、跨格、重叠或裁切。
- **共同画法**：协调当前 HUD 权威图的像素块面、阶梯轮廓、材质明暗和清楚的暗色轮廓；共同的是绘制语言，不是共同三色模板。
- **材质配色分化**：熏炉旧青铜／深棕／烟灰；木人偶旧木棕／深刻痕／少量暗金；木牍竹木棕／墨色刻槽／少量谷金；披风深朱红布面／暗色折面／克制铜金边。
- **背景**：请求原生透明 PNG；格外区域透明，不要底色、地面投影、氛围光、环境色或棋盘格。若路由不能真实返回 Alpha，停止并报告，不自行换成 RGB 审阅板、不抠图、不重试。

## 4. 参考图职责

唯一风格参考：

- `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`
- 1024×1536 RGB；SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`

**仅允许职责**：参考当前战斗 HUD 的像素块面、外轮廓对比、金属／布料／木材的体积光影、暖冷关系与整体完成度。此图不是饰品构图模板，不决定器物身份或统一配色。图中出现的饰品小图只属于 HUD 概念示意，禁止照搬其中的玉饰、木牌、金色兽形等具体轮廓、内容和构图。

**禁止作为参考**：已被否决的 `_art_process/Authoring/accessory_icons_b1/accessory_icons_b1_v1.raw.png` 及其提示词、请求记录、任何裁切或衍生版本；不得用于造型、风格或配色参考。B05 左侧槽体图不是饰品图标，不输入为器物参考。不得因参考图缺失或哈希不符而擅自换用被否决图；跨机器生成前须由用户提供或确认权威图可用，并重新核对上述哈希。

## 5. 拟提交的正向提示词

### 中文校对稿

```text
生成一张三国题材像素风游戏被动饰品图标组图，横向 3:2 画布，2×2 均分布局，四格均为透明背景，各格之间不画线、不画边框、不画底板。每格放置一件彼此独立的真实器物，居中、等视觉权重、留出充足内边距，四件不得组合成同一件道具，不得跨格，不得被裁切。
左上格：一只可辨认的古代青铜熏炉，短厚炉身、镂孔炉盖、短足，几缕细而连续的浅灰烟从盖孔升起；以旧青铜、深棕和烟灰色表达器物与持续烟气。
右上格：一只完整的人形木制护身人偶，头、躯干、双臂、双腿清楚可读，采用古代雕刻木偶的简单榫接结构；一处细小裂纹由克制的暗金光缝合，表达替身承受致命伤后复起；以旧木棕、深色刻痕和少量暗金为主。
左下格：一片编联并稍微展开的古代记功木牍，由数枚狭长木简组成，轮廓与木片分层清楚，表面只有抽象刻槽和记功凹痕，不出现文字；以竹木棕、深墨色刻痕和少量谷金色点缀表达经验积累。
右下格：一件完整的古代武将披风，单独展示并稍微展开，肩颈扣结与垂落布幅轮廓明确；布面平整、没有破损；以深朱红布料、暗色折面和克制的窄铜金边表现完整无伤。
四件使用统一的硬边像素块面、清晰阶梯轮廓、结构化阴影和深色干净外轮廓，协调于参考图的 HUD 像素材质语言；各自依真实材质使用不同主色，不使用统一三色色卡。所有器物在缩小后仍能辨认。格外区域为真实透明，无柔光、投影或环境底色。
```

### English prompt（拟提交文本）

```text
Create one landscape 3:2 sprite-sheet image containing four distinct Three Kingdoms-inspired pixel-art passive accessory icons in an evenly spaced 2-by-2 layout. Each quadrant has a genuinely transparent background. Do not draw separators, grid lines, borders, frames, panels, or base plates. Place exactly one independent object in each quadrant, centered with equal visual weight and generous inset padding. Keep all four objects fully inside their own quadrants: no overlap, no crossing between cells, and no cropping.
Top-left: a clearly recognizable compact ancient Chinese bronze incense burner with a sturdy vessel body, pierced fitted lid, and short feet. A few thin continuous pale-gray smoke wisps rise from the lid holes. Use aged bronze, dark brown, and ash-gray smoke.
Top-right: a complete human-shaped carved wooden protective effigy with clearly readable head, torso, arms, and legs, built from simple ancient wooden joints. One small crack is subtly joined by a restrained dark-gold seam, suggesting a stand-in that can rise again after taking a fatal blow. Use aged wood browns, dark carved grooves, and a tiny muted-gold accent.
Bottom-left: an ancient Chinese merit-recording wooden tally, made from several narrow wooden slips bound together and slightly opened. Keep the slip construction and layered silhouette clear. Show only abstract tally notches and shallow score grooves; no writing. Use bamboo and aged wood browns, dark ink-like grooves, and a restrained grain-gold accent.
Bottom-right: a complete ancient Chinese warrior’s cloak shown by itself and slightly opened, with a clear shoulder fastening and full draping cloth silhouette. The fabric is pristine, smooth, and undamaged. Use deep vermilion cloth, dark folded planes, and restrained narrow bronze-gold trim.
Render all four with crisp stepped pixel edges, structured pixel clusters, clear material shading, and a clean dark outline, coordinated with the reference HUD’s pixel-material language. Give each object a distinct material-based color identity; do not impose one shared three-color palette. Each object must remain recognizable at small icon size. The space outside the objects is truly transparent, with no glow, cast shadow, or environmental color.
```

## 6. 拟提交的负向提示词

### 中文校对稿

```text
不要文字、汉字、字母、数字、百分比、经验条、等级标记、水印；不要 UI、槽体、边框、底板、背景场景、分隔线或四格拼版线。不要统一三色色卡，不要把四件做成同款圆环、宝石、徽章或金属挂件。不要将四件组合成一件、互相重叠、跨格或裁切。
熏炉格不要药壶、药囊、疾病符号、骷髅、病菌、祭坛、蜡烛、浓烟或火焰机关；木人偶格不要活人、武将头像、士兵、十字架、医疗符号、墓碑、棺材、血迹或多个生命球；木牍格不要现代书本、长纸卷、金币、算盘主体、可读文字或经验条；披风格不要人物、盾牌、圆镜、肩甲、破布、孔洞、血迹或发光护盾。不要柔焦、平滑渐变、厚涂质感、随机噪声和遮挡主体的特效。
```

### English negative prompt（拟提交文本）

```text
No text, Chinese characters, letters, numbers, percentages, experience bars, level badges, watermarks, UI, slots, frames, panels, backgrounds, scenery, separators, or grid lines. No shared three-color swatch applied to all four objects. Do not turn all objects into matching rings, gems, badges, or generic metal charms. Do not combine the four objects into one item, overlap them, move them across cell boundaries, or crop them.
In the burner cell: no medicine pot, pouch, disease symbol, skull, germ, altar, candle, dense smoke, or flamethrower. In the effigy cell: no living person, warrior portrait, soldier, cross, medical symbol, gravestone, coffin, blood, or multiple life orbs. In the tally cell: no modern book, long paper scroll, coins, abacus as the main object, legible writing, or experience bar. In the cloak cell: no person, shield, round mirror, shoulder armor, torn cloth, holes, blood, or glowing force field. No soft focus, smooth gradients, painterly rendering, random noise, or effects that obscure the objects.
```

## 7. 请求参数草案与执行限制

| 项目 | 拟议值 |
|---|---|
| 任务 | 一次文生图，单张四件组图 |
| Endpoint | `POST https://api.muskapis.com/v1/images/generations` |
| Model | `gpt-image-2.6-sunburst` |
| Size | `1536x1024` |
| Quality | `max` |
| Output | `png` |
| Background | `transparent` |
| Count | `n=1` |
| `input_fidelity` | 不适用；本稿是文生图 |
| Prompt | 上述英文正向词 + 英文负向词；中文版本用于语义审阅，除非用户另行要求，不重复拼入请求 |

调用前在发起生成的对话确认用户批准的是同一套内容、参考、提示词和参数。修改器物身份、格位、提示词主构图、参考图、画布、模型、数量、质量或背景都视为方案变化，应先展示修改并重新取得批准。不要自动重试、扩展候选、改做四张单图或改成不透明组图。API 超时也不自动重发；先核实请求状态并报告。

## 8. 用户验收记录（当前已通过）

用户已确认本组熏炉／木人偶／记功木牍／披风通过审图。下列条件是生成前设定的验收依据，当前不再是待勾选事项；裁切和 Unity 部署请以 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md` 为准。

### 语义和版式

- [ ] 一张图内恰好四格，四件器物按左上熏炉、右上木人偶、左下木牍、右下披风排列。
- [ ] 每格恰好一件主体，尺度与视觉重量大致一致；不重叠、不跨格、不触边或裁切。
- [ ] 熏炉轮廓可读，细烟轻微且不把效果误导为疾病专属；无火焰机关。
- [ ] 木人偶有明确的人形头、躯干、四肢，裂纹修复只是轻提示；不误读成角色、医疗或无限复活。
- [ ] 记功木牍有清楚的编联木简结构和抽象刻槽，不含可读文字、数字或经验条。
- [ ] 披风是独立可辨的完整布料轮廓，不像盾牌、圆镜、肩甲或破布。
- [ ] 四件颜色随材料区分，不出现全套复用的同款三色色卡；像素轮廓、明暗和细节在小尺寸下仍清楚。
- [ ] 无槽框、UI、文字、等级／品质标记、底板、场景、分格线、错误符号、随机噪声或压过主体的特效。

### 文件和透明度

- [ ] 输出可读 PNG，尺寸符合批准的 `1536×1024`。
- [ ] 检查 PNG 实际颜色类型；RGBA/Color Type 6 才说明包含 Alpha，RGB/Color Type 2 不能称为透明成品。
- [ ] 检查四角、格外区域、透明／半透明像素和主体边缘；查看器的棋盘预览不能代替 Alpha 检查。
- [ ] 没有绘入棋盘格、灰/白底、地面影、外部光晕或色溢；若透明或构图不合格，只记录并报告，不自动抠图、修图、切片或重试。

候选组图通过这里只表示“生成结果可供用户审图”，不等于用户已验收，更不等于四张已切片、作为透明 Sprite 入库或 Unity 引用已接线。

## 9. 范围与执行状态（历史生成交接）

- 本批四件已生成并由用户验收；生成前“用户在另一对话发起／当前未授权”的文字为历史状态。
- 本页不包含本轮实际裁切、导入或接线授权；唯一当前裁切／部署方案为 `plan/general-accessory-icons-crop-and-unity-deployment-handoff-20261129.md`。
- 原始组图、请求记录与透明检查结果继续保留审计；不得使用被否决 B1 饰品返图作参考或部署。



## 10. 执行记录（2026-11-28：已生成 v1，真透明）

> 用户指示“根据文档内容发起生成”。本文件 §7 写的是纯文生图（`/v1/images/generations`，无参考图），而 §4 又把概念图定为“唯一风格参考”且无法传给该通道；二者冲突。用户选择：**带概念图走 edits**。其余参数全部按 §7。

| 项目 | 实际值 |
|---|---|
| 通道 | `POST /v1/images/edits`（不是 §7 的 generations；用户选定） |
| 模型 / 尺寸 / 质量 | `gpt-image-2.6-sunburst`、`1536x1024`、`quality=max`、`output_format=png`、`background=transparent`、`n=1`；未发 `input_fidelity` |
| 参考 | 仅概念图 3,333,141 B / SHA `d0cf1c85…78eb0`，`image[]` 1 张；multipart 3,337,348 B |
| Prompt | 从本文 §5 English positive + 空行 + §6 English negative 程序化抽取：2,250 + 1,032 = 3,285 字符；存 `.prompt.en.txt` |
| request id | `20261128142148648873043KxfzWvu7` |
| 响应 | HTTP 200，79.8 s，无重试 |
| 图片 | `accessory_icons_four_grid_v1.raw.png`，1,832,166 B，SHA-256 `08aab1335168d1d93e73cb8840ff27eb19ad9455ac16cbfb4cb7ca15dabe2a7f` |

### 10.1 透明度与版面机械校验（已实测，非目视）

| 检查 | 实测 |
|---|---|
| IHDR | 1536×1024，bit depth 8，**color_type 6 = RGBA** |
| Alpha | min 0 / max 254（无 255，与项目历史一致，不判失败）；全透明像素占 67.44% |
| 四角 Alpha | 0 / 0 / 0 / 1 |
| 格外背景 | 顶部 24 行带 alpha 均值 0，未绘入底色或棋盘格 |
| 四象限内容 | 网格 768×512 内 ink_ratio：左上 0.2149、右上 0.1784、左下 0.3598、右下 0.4211（四格均有主体；下排偏重，仅记录不作结论） |

### 10.2 历史边界与当前状态

> 本次只记录生成成功和机械校验；当时尚待用户目视检查。用户后来已确认这四件全部验收通过。当前还未在本交接任务中裁切／切片／导入 Unity／修改 `AccessoryDefinition.icon`；后续部署按本文顶部链接的唯一当前交接办理。
- 预览（仅供快速查看，不是资产）：`…v1.preview_dark.png`、`…v1.preview_light.png`（均 768×512 合成图）。
- 留档：`_art_process/Authoring/accessory_icons_four_grid/`；脚本 `Library/Locus/tmp/hud_atlas_gen/gen_accessory_icons_four_grid_v1.py`。
- 若需下一版：请指出是格位／器物身份／材质配色／画布参数哪一项不过，不要自动重发。
