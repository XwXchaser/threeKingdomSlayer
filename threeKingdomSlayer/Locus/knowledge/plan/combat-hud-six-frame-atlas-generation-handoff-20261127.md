---
id: kd_694f9b2f-cb58-40db-a373-a6d36a7af7fb
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 六件静态框体合并组图：生成交接

> **当前状态｜2026-11-28 用户最新决定**：旧六框体组图虽曾收到“通过”反馈，但现在用户决定 V1 边框及此前独立 HUD 产出全部不采纳；六框体和 G1 圆环**不再用作生产素材或新图风格／造型参考**。仅保留文件及本历史请求记录供审计，不删除、不覆盖。当前战斗 HUD 权威布局与 UI 画风为 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`；后续按功能模块组图重做，具体范围及审批见 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md`。

## 1. 目标、边界与前提

### 1.1 一次生成一张，包含六件

从同一战斗 HUD 视觉家族中生成六个彼此独立的**空心静态外框**：

| 编号 | 部件 | 职责与分层 |
|---|---|---|
| A | 玩家头像／大招外框 | 仅静态空框；肖像、大招轨道／充能与就绪效果以后独立添加。|
| B | 经验球外框 | 仅静态空框；球内进度、待选数与角色详情点击范围以后独立添加。|
| C | 饰品通用槽外框 | 一个空框母版，未来最多复用四次；暗底、物件图标及实际开放状态独立。|
| D | Boss 肖像外框 | 一件空框；Boss 对应肖像独立添加，不能固定曹仁。|
| E | 玩家生命条外框 | 仅横向空框；底槽、从左向右变化的填充、`最大/当前` 文字、将来的护盾均独立。|
| F | Boss 生命条外框 | 仅横向空框；底槽、填充、名字、肖像、状态及 Poise／眩晕独立。|

**不放进本图**：已验收 G1 武装环；武装／饰品具体图标、玩家／Boss 肖像；暂停、防御；装备奖励具体标记；暗源标识／进度（语义待确认）；暗源火焰；普通敌人血条（先评估复用）；任何血量填充、经验填充、进度轨道、数字、文字、冷却遮罩或其他动态层。P0 整体仍包括暗源和普通敌人信息；不生产它们不等于取消功能。当前文档不修改玩法或内容。

### 1.2 与旧分批方案的关系

旧总交接把玩家头像／经验球、生命／饰品、Boss 拆成 G2、G3、G4 分批；本提案将其中上述六个静态外框合成一次，不自动扩展 G5 暗源等其他待决组件。画布降低到 1536×1024，**每件共享画布像素预算**，但项目 `quality=max` 偏好不变；画布缩小／合图不是降低质量档位，也不保证接口费用按件数比例降低。

现有交接快照：HeroHUDRoot 为 960×1920 画布单位，Player HealthBar 756×34；在当时记录的 1080 宽显示条件下 scaleFactor=1.125，约为 851×38 屏幕像素。**只是本组图的横条预算参考，不是新 HUD 最终规格**。Boss 长条实际显示尺寸、多分辨率、点击范围、材质显示及横条可拉伸结构均尚未确定。

### 1.3 前置与停止

- 本会话最近获悉 Unity 在 Edit Mode，活动场景 `Assets/Scenes/Battle.scene`；只是时点快照，**此项生图无需 Unity 状态切换**，若它变成 Play 也不要为了生图去停止玩家操作。
- 工作区当前存在并行战斗内容的未提交改动，且状态可能继续变化；本次生图不涉及这些文件，不得还原或覆盖。旧总交接 §6 是当时的只读工程快照，不代表当前代码与资产现状，后续获工程实施授权后再重新检查。
- G1 与参考图放在 `_art_process/`，本机 `.git/info/exclude` 排除，不保证跨机器存在；准备上传前核对 §3 的两个文件和 SHA-256。缺失、哈希不符、路径已被覆盖、内容被更改时停止并报告，不用相似图冒充、不自动切换参考。
- 不自动重试或变更模型、尺寸、质量、背景、输入数量、`input_fidelity`、提示词；HTTP 失败／超时或返回不清楚时报告，特别是超时可能已计费，不盲目重发。
- 本方案的图片生成、之后裁切／技术规整、Unity 导入／接线／运行检查分别是边界：**本次拟议审批只包括一张候选组图、原始记录与验证预览**，不包含切出正式 Sprite、修图、自动重试、改工程或进 Play；如用户另行明确授权，则遵循其授权范围。

## 2. 请求体与会话安全纪律（本任务的硬性执行要求）

- 必读 `skill/session-image-payload-discipline.md`；事故详见 `memory/known-issues.md` §8 和 `plan/endless-ground-road-uv-handoff-20261124.md` §0.1。这里的事故是**聊天请求包含累计图片附件／历史太大**，不是“图像 API 只要多传参考图就一定导致聊天崩溃”；两种请求的失败应分别诊断。
- 历史实例出现 `400 request body exceeds 128 MB` 或 nginx `413 Payload Too Large`；限制及每轮是否重发全历史会依当时服务、上下文裁剪配置而异。base64 本身约是原始字节的 4/3，再加编码和请求元数据。保守控制单会话累计图片原始大小 ≤30 MB，接近约 20 MiB 则准备新对话，不等自动压缩兜底。
- **不要**为准备而反复 `read` 3 MB 概念原图、G1 原图、多个大预览或多张截图；已经看过的图以本文件路径／SHA／结论接续。需要查看结果时优先制作一张长边约 640 px 的预览或局部裁图（用户需细节时再适当提高），一次只附一张，记录附件字节；原图落盘后给用户 Windows 绝对路径。若用户明确要原图，再附一次、不重复。
- 图片 API 上传必须由本地脚本直接读取两张文件并以 multipart `image[]` 发送，**不能把图片 base64、完整 multipart 字节、携带 base64 的 JSON、大型截图或完整 API 返回体打印到聊天／工具输出**。请求、响应归档只保留非敏感元数据；图片先解码/下载并落盘，再脱敏保存响应，避免覆盖唯一 `b64_json` 导致丢图。
- 确认入参 `background=transparent`、`output_format=png` 确实位于**实际 multipart**，只在准备 JSON 或提示词中写不算已发送；核对两图数目、顺序、文件路径、字节数、哈希、总字节和文本字段。**只打印小的结构化核验摘要**；密钥只从环境变量读取、不记录。
- 若上游已报请求体超限，不在原会话反复重试；写出文字交接后开**不恢复旧图片历史**的新会话。必要时用户给另一台机器提供文件和哈希。

## 3. 六框体历史请求的两张参考图（仅供追溯）

> 本节两图是六框体当年已执行请求的输入，不是下一批 HUD 生图的默认清单。当前 HUD 的首要权威图见文首；新生成必须另行审批其实际输入。

历史请求提交 **2 张 `image[]`，顺序如下**。以下文件职责仅反映当时的六框体请求，不是当前通用风格基准。

### Image 1：已验收 G1 武装圆环

- 路径：`H:/Project/threeKingdomSlayer/threeKingdomSlayer/_art_process/Authoring/combat_hud_p0/g1_armament_frame/g1_armament_frame_v1.raw.png`
- 实测：1024×1024、RGBA PNG、1,145,321 bytes；SHA-256 `c2e249fe57a4e87a9dbe8ffe548da5f1f0d2c73856433e9e55e90d3f402aa2cf`。
- **历史请求输入 Image 1**：已验收 G1 武装圆环。仅服务当时六框体资产的材质与小图可读性；不表示当前每个新 HUD 图标都应以 G1 为主风格参考。
- **G1 状态（现已覆盖）**：G1 圆环历史上曾验收；按 2026-11-28 用户决定，该独立 HUD 产物不再采纳或复用，文件只留审计，不要用于切片、再次生成或作后续风格参考。

### Image 2：屏内武装内容遮罩后的 HUD 概念图

- 路径：`H:/Project/threeKingdomSlayer/threeKingdomSlayer/_art_process/Authoring/combat_hud_p0/g1_armament_frame/g1_concept_armament_interiors_masked_v1.png`
- 实测：1024×1536、RGB PNG、3,071,899 bytes；SHA-256 `5c5004570a5349014a4f8dcd7960156bc9d583651f88bee42420e0b5406c8967`。
- 来源为概念图 `H:/Project/threeKingdomSlayer/threeKingdomSlayer/_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`（SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`）；已把两个武装槽内原有技能图／倒计时遮为中性灰。除此之外仍有其他人物、文字、图标和数字。
- 职责：**造型分类与上下文参考**，分别看左下玩家头像／经验球、右下饰品方槽及玩家生命条、顶部 Boss 血条和右侧肖像框；灰色遮罩不是素材。其布局与纹样只作参考、尚未逐件获批；不复制人物、武器、标记、战场、示例数值或文字。
- 两图原始大小合计 **4,217,220 bytes ≈ 4.02 MiB**（不含 multipart 协议开销）；不是聊天内联大小或任何 API 体积上限。不得以这项数字保证不会超时，也不能因体积小就省略实际图像传输核对。

## 4. 图集画布、安全区与实际请求参数

### 4.1 生产图版，不是游戏 UI 布局

图集 1536×1024，左上原点；以下格与安全区为 `[x0,y0,x1,y1)`，右下边不含。四小件上排，两个长条各占一整排。每件完整地保持自身比例，中心与外周均透明，**不画格线／编号／标签**。

| 件 | 格区 | 建议安全区（完整外框落在其中） | 安全区宽 × 高 |
|---|---|---|---|
| A 玩家头像／大招 | `[0,0,384,384)` | `[24,24,360,360)` | 336×336 |
| B 经验球 | `[384,0,768,384)` | `[408,24,744,360)` | 336×336 |
| C 饰品槽 | `[768,0,1152,384)` | `[792,24,1128,360)` | 336×336 |
| D Boss 肖像 | `[1152,0,1536,384)` | `[1176,24,1512,360)` | 336×336 |
| E 玩家生命条 | `[0,384,1536,704)` | `[48,408,1488,680)` | 1440×272 |
| F Boss 生命条 | `[0,704,1536,1024)` | `[48,728,1488,1000)` | 1440×272 |

安全区已做边界与两两不相交校验。各自上下左右留白可形成隔离，但**模型服从格位未经验证**；该表为生成目标，不保证精确像素位置，且不要求把细长条拉高到填满安全区。输出后按实际 Alpha 分布和形态检查，每件完整、相互独立、有切割空隙比死守分界线重要；越界但完整且不粘连时记录再评估，主体互相重叠／粘连、缺失或切断时不能冒充六件。

### 4.2 已执行请求规格（历史记录；不可复用）

| 字段 | 当时历史请求值 |
|---|---|
| Endpoint | `POST https://api.muskapis.com/v1/images/edits`，`multipart/form-data` |
| 模型 | `gpt-image-2.6-sunburst` |
| 输入 | `image[]` ×2，历史顺序为 G1 → 遮罩 HUD 概念图；这是已完成请求记录，不是新调用输入指令。 |
| 画幅／数量 | `size=1536x1024`，`n=1`：一张包含六件的组图，不是六张 |
| 质量／格式 | `quality=max`、`output_format=png` |
| 透明 | 请求 `background=transparent`；画布空白及六个框心要求真实透明 |
| `input_fidelity` | **不传**，沿用本次已成功的 G1 两参考请求方式；本组图这一参数组合尚未实测，不保证效果或服务支持 |
| 实际 prompt | §7 英文正向 + 空行 + §8 英文负面约束，合并在一个 `prompt`；中文 §5–§6 用于用户审阅，不额外作为第二次请求 |
| 密钥 | 环境变量 `MUSK_API_KEY`，不打印、不写请求归档 |
| 次数／失败 | 一次请求；无自动重试。参数不支持、未返回 Alpha、假棋盘格、响应丢失或视觉不合格时保留证据并停止，先向用户汇报 |
| 预计候选目录 | `H:/Project/threeKingdomSlayer/threeKingdomSlayer/_art_process/Authoring/combat_hud_p0/g2_g4_six_frame_atlas/`；真正获批后创建，不覆盖已有目录或文件 |

该模型、接口、画幅、透明和两张参考的**这一组合未为本组图实测**；G1 1024² RGBA 成功不能保证组图也原生透明。`quality=max` 是用户偏好；如用户之后明确要求 `high` 或其他质量档位，应先更新本请求参数与审批，不静默降档。

## 5. 完整中文正向提示词（历史审批稿；不可重发）

```text
请参考提供的两张图片，为竖屏三国战场动作游戏制作一张由六件独立空心外框组成的 UI 素材组图。这不是游戏整屏，也不是六个带图标的按钮：每件只画静态外框，内部和外部均需真实透明，以便以后分别添加图标、底槽、数值和动态进度。

参考图 1 是已经验收的武装圆环，仅用作本套素材的材质和风格基准：暖金金属边、暗色墨笔、受控高光和缩小时清楚的明暗层次。不要把这一件武装圆环作为额外素材重画，也不要把六件其他框体都画成相同圆环。

参考图 2 是局部遮住武装按钮内部内容的战斗 HUD 概念图，只参考各部件的位置线索、原有轮廓与整套界面的视觉关系：左下的玩家头像与经验球、右下的饰品槽与玩家血条、顶部的 Boss 血条和右侧肖像框。参考图中的灰色遮罩只是遮挡，不是素材颜色或底板。不要复制图中的人物、战场、技能、武器、图标、名字、数字、文字或整屏布局。概念图仅作造型方向参考，不要把示例内容画进任何外框。

输出一张 1536×1024 的横向 PNG，真实透明背景，包含恰好以下六件独立外框。画布左上为坐标原点，矩形右边和下边不包含；下列矩形是每件外框的安全区。四件小框在上排、两个长条分占下方两行。每件必须完整、互不接触，按自身原有宽高比居中，不因填满安全区而拉伸。不要绘制格线、编号或标签：

A，玩家头像兼大招按钮外框，安全区 [24,24,360,360)：一个正面、空心、稳定的头像外框；与参考图 2 左下头像框同族，和已验收武装环材质协调。只画静态外框，中心真实透明，为将来单独放置玩家肖像、充能轨道和进度留空间；不要画人物、分段充能刻度或就绪效果。

B，经验球外框，安全区 [408,24,744,360)：一个正面、空心的小球形外框，材质与整体同族，同时在造型上能与头像框区分。中心真实透明，为将来单独放入经验进度留空间；不要画液面、EXP、文字或角标。

C，饰品通用槽外框，安全区 [792,24,1128,360)：一个正面、空心、近方形的金属槽框，参考概念图右下的饰品槽。造型简洁、稳定，作为被动信息承托，不要变成武装圆形技能键。中心真实透明，后续将单独放入任意饰品图标和槽底；不要画饰品、加号或品质标记。

D，Boss 肖像通用外框，安全区 [1176,24,1512,360)：一个正面、空心、完整的肖像外框，参考概念图右上肖像边框的稳定轮廓和战争金属材质。中心真实透明，便于未来独立替换不同 Boss 的肖像；不要画人物、头盔或血条。

E，玩家生命条外框，安全区 [48,408,1488,680)：一个细长、正面、水平、空心的生命槽外框，参考概念图底部玩家血条的金属边和少量墨笔。两端完整收口，上下边的中段相对平直、材质连续，为后续确认延展方式留出可能；中间透明，不画底槽、血色填充或文字。按细长条自身比例摆放，不因安全区高度拉高。

F，Boss 生命条外框，安全区 [48,728,1488,1000)：一个细长、正面、水平、空心的 Boss 生命槽外框，参考概念图顶部 Boss 血条的战争金属轮廓；与玩家血条同族，但层级可更醒目。两端完整，中段相对平直且材质连续，中心透明。不要附带名字、头像、血槽底、血色填充、状态或架势刻度；那些内容以后分开添加。

六件外框共同使用厚重而克制的金属与少量墨笔语言，区别各自功能而不是做成六件同样的装饰。高光和暗边帮助在明亮战场上辨认，不要堆砌细密纹样或大型面板。各外框的中心镂空和整个画布外部区域均为真正透明；不绘制内面、底板或投在地上的阴影。保留足够透明间隔与外边距，任何物件和装饰都不接触、覆盖或侵入其他物件。不要人物、文字、数字或任何示例 UI 内容。只交付六件外框的透明组图候选。
```

## 6. 完整中文负面约束（历史审批稿；不可重发）

```text
不要人物、人物肖像、头盔、武器、技能图标、饰品物件、战场、场景、手机模型、Unity 编辑器或整套 HUD。不要红色斩击、火焰、能量光环、冷却遮罩、倒计时、进度条填充、血色填充、液面、充能刻度、状态图标、护盾、品质边、等级或待选角标。不要文字、数字、EXP、百分比、名字、标注、格线、分隔线或水印。不要按钮底板、暗色内槽、不透明圆心或方形槽心、假透明棋盘格、白色或彩色底、地面投影、彩边和光晕。不要新增第七件、重复武装圆环、部件粘连、叠放、截断、拉伸、透视倾斜、过大的尖刺、华丽雕花、仙侠、科幻霓虹、软萌塑料、照片写实或无意义的碎像素噪点。
```

## 7. Full English positive prompt (pending approval; actual submitted positive)

```text
Using the two supplied reference images, create one UI asset atlas for a portrait Three Kingdoms battlefield action game. It contains six separate hollow static frames. This is not a complete game screen and not a set of buttons with icons: draw only the static outer frame of each item, with genuinely transparent interiors and surroundings, so that icons, troughs, values and dynamic progress can be added separately later.

Reference 1 is an approved armament ring. Use it only as the material and style benchmark for the family: warm gold metal edging, dark ink-brush accents, controlled highlights, and clear light-dark separation at small size. Do not redraw this armament ring as an extra item and do not turn the six other frames into copies of the same circle.

Reference 2 is the combat HUD concept with the interiors of the armament buttons masked. Use it only for the role-specific visual cues and overall relationship of the interface: the player portrait and experience orb at lower left, accessory slots and player health bar at lower right, and the Boss health bar and portrait frame at the top. The neutral gray masks are merely concealment and are not frame material or button backing. Do not copy the people, battlefield, skills, weapons, icons, names, numbers, text, or full screen layout. The concept guides the shapes; do not bake its example content into any frame.

Output one horizontal 1536x1024 PNG on a genuinely transparent background, containing exactly the following six separate frames. Coordinates use the top-left origin, with right and bottom edges exclusive. The rectangles below are safety regions for complete frames. Place four smaller frames in the upper row and one horizontal bar in each of the two lower rows. Keep every item complete and separate, centered proportionally in its own region. Preserve each item's natural aspect ratio; do not stretch it to fill the region. Do not draw grid lines, numbers or labels:

A, player portrait and ultimate-button outer frame, region [24,24,360,360): one complete front-facing hollow portrait frame. Keep it in the family of the lower-left player portrait frame in Reference 2 and harmonize its material with the approved armament ring. Draw only the static outer frame; its center is genuinely transparent for a separately added player portrait and charge track. Do not draw a person, segmented charge ticks, or a ready effect.

B, experience-orb outer frame, region [408,24,744,360): one complete front-facing hollow orb frame. Its material belongs to the same family, while its shape remains distinguishable from the portrait frame. Its center is genuinely transparent for a separate experience-progress layer. Do not draw a liquid level, EXP, lettering, or a badge.

C, generic accessory-slot outer frame, region [792,24,1128,360): one complete front-facing hollow approximately square metal frame, referencing the lower-right accessory slots in the concept. Keep it simple and stable as a passive information holder, distinct from a circular armament button. Its center is genuinely transparent for an independently added accessory icon and slot backing. Do not draw an accessory, plus sign, or rarity marker.

D, generic Boss portrait outer frame, region [1176,24,1512,360): one complete front-facing hollow portrait frame. Reference the stable silhouette and martial metal material of the upper-right portrait frame in the concept. Its center is genuinely transparent so different Boss portraits can be added separately. Do not draw a person, helmet, or health bar.

E, player-health-bar outer frame, region [48,408,1488,680): one complete front-facing hollow horizontal health-bar frame with a long, slender aspect ratio. Reference the metal edging and restrained ink-brush touches of the player bar at the bottom of the concept. Finish both end caps; keep the upper and lower middle edges comparatively straight and materially continuous, allowing the possibility of later extension to be evaluated. The center is transparent. Do not draw the trough, red fill, or text. Preserve the slender proportions; do not make the bar taller merely to fill its region.

F, Boss-health-bar outer frame, region [48,728,1488,1000): one complete front-facing hollow horizontal Boss-health-bar frame with a long, slender aspect ratio. Reference the martial metal silhouette of the top Boss bar in the concept. It belongs to the same family as the player bar but may be more prominent in visual hierarchy. Complete both ends; keep the middle comparatively straight and materially continuous, and keep the center transparent. Do not attach a name, portrait, trough, red fill, status, or poise marks; those will be added separately later.

Use weighty but restrained metal and a small amount of dark ink-brush texture throughout the six frames. Distinguish their functions instead of making six copies of the same ornament. Highlights and dark contours should remain legible over a bright battlefield; do not accumulate intricate micro-patterns or bulky panels. The interior opening of every frame and all unoccupied areas of the canvas must be genuinely transparent. Do not draw button faces, backing plates, or ground-cast shadows. Keep transparent padding between the items and around the canvas; no item or ornament may touch, cover, or intrude into another. No characters, letters, numbers, or example UI content. Deliver only this six-frame transparent asset atlas candidate.
```

## 8. Full English negative constraints (pending approval; appended verbatim to prompt)

```text
No people, portraits, helmets, weapons, skill icons, accessory objects, battlefield, scenery, phone mockup, Unity Editor, or complete HUD. No red slash, flame, energy halo, cooldown overlay, countdown, progress fill, red health fill, liquid level, charge ticks, status icons, shield, rarity edging, level marker, or pending-choice badge. No lettering, numerals, EXP, percentages, names, annotations, grid lines, dividers, or watermark. No button backing, dark inner trough, opaque circular or square center, painted checkerboard, white or colored background, ground-cast shadow, colored fringe, or glow. No seventh item, duplicate armament ring, touching or overlapping items, clipping, stretching, tilted perspective, oversized spikes, ornate carvings, xianxia motifs, sci-fi neon, cute plastic styling, photorealism, or meaningless scattered pixel noise.
```

## 9. 单次生成后的保存与验收

生成请求批准后，保存图集原始 PNG，不覆盖输入图或 G1；保留两输入哈希／大小与顺序、实际提交的完整英文 prompt、中英审核稿、参数、请求时间、HTTP 状态、响应中的非敏感 ID 和 usage（有则记，无则明确无），以及不含 base64／密钥／签名 URL 的响应元数据。若服务提供 URL 而下载中断，可在 `Library/Locus/tmp/` 安全保留用于恢复同次结果的必要响应，不要打印签名链接；不重发生成。

1. **文件真实性**：HTTP 和保存结果分开记录；确认原 PNG 确实落盘、可解码、尺寸 1536×1024，记录 bytes／SHA-256、RGBA/Color Type、Alpha 范围和完全透明／半透明／主体近不透明分布。不要因为 Alpha 最大值 254 就否决；主体若整体半透明仍需实查。
2. **六件真空心／隔离**：外周和每件可辨认框心必须有真实透明；不把“外四角透明但六个框心不透明”“RGB 棋盘格”“无主体”判为通过。观察六件有无重复、缺失、混类、接触、物件跨界与裁断；按实际 Alpha 轮廓和人物目测综合判定，不死切预设格线。低 Alpha 散点与完整外沿分别记录；不自动阈值清理、重绘或当成已切片成品。
3. **职能独立**：不含肖像、技能／饰品图标、数字、文字、进度／冷却、血槽底、火焰；Boss 头像与血条要分开；经验球和饰品槽不能各带已绘图案。
4. **视觉**：本地合成浅底／深底／暖土底及缩小预览，比较与 G1 的材质家族、轮廓与可读性；小件按预计手机显示尺寸给例子即可，不能将旧尺寸宣布为最终尺寸。只返回一张轻量总预览；原图完整路径同时给用户，用户需要原图时再附一次。颜色／造型以用户实际审阅为准。
5. **长条可延展不预支结论**：检查两端完整、中段是否连续；具体 9-slice／两端件＋中段是否适用、变长时会不会扭曲，必须在后续实际处理／目标尺寸验证后决定，不可仅因提示词要求就判通过。
6. **停止并交图**：只交候选及验证记录，等待用户判断六件哪几件可用。任何补生、去背、重绘、逐件裁切／规整、Unity 导入、运行游戏或后续 G5/G6 均按独立授权进行。

## 10. 新对话可直接使用的入口

在新会话给出以下指令即可从本文件接手，但**仍须先展示完整方案并等待本次明确生图批准**：

```text
请阅读 plan/combat-hud-six-frame-atlas-generation-handoff-20261127.md、
skill/session-image-payload-discipline.md 和 memory/user-preference.md。
按交接先核对两张现有参考和哈希；先展示六件范围、参考职责、完整中英文正向与负面提示词、模型参数和验收点，我确认后再发起一次组图生成。
不要把大图、base64 或完整 multipart 请求体读入聊天；不自动重试、裁成正式素材、导入 Unity 或运行游戏。
```
