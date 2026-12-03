---
id: kd_6737cd78-c772-43d2-a6ee-b92ef7c504bb
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD｜图片工作流与经验球透明外环生成审阅（2026-12-02）

> **执行结果｜2026-12-02**：用户要求查找已有工作流并批准生成后，已提交经验球外环一次，HTTP 200，70.71 秒，原生 1024×1024 RGBA，SHA-256 `b454f5599204501bd978f1aec02ee2b3c8cf7d10d628fbc9db19c4850c055803`；四角 8×8 Alpha 全 0，中央检测到透明开口，浅／深底对照已落盘。参考框启发式估算宽高比差约 7.17%，仅供目视复核，不是精准保形证据。**用户已明确表示外环“已验收”**；未制作内底、导入 Unity 或修改场景／Prefab。请求 ID `20261202115704735770614JMvfh1uN`，usage 输入 1216（图像 870、文本 346）、输出 7024、合计 8240 tokens；实际费用以服务商为准。
>
> **最终候选文件**：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\experience_orb_frame_v1\combat_hud_experience_orb_frame_v1.png`。**仅供预览／技术检查**：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\_check\experience_orb_frame_v1\`。**请求与响应审计**：`C:\Users\Administrator\Pictures\gptGen\combat_hud_transparent_v1\experience_orb_frame_v1\`。
>
> 下方为生成前流程与审批内容的历史记录；“未生成／待审批”状态不覆盖本条。后续派生、导入或部署仍需另行授权。

> 状态：**流程记录 + 下一项生成方案，未调用任何图片接口，未生成经验球素材，未改 Unity**。本文件本身不是图片生成、派生、导入或部署授权。技能键和饰品槽外壳已由用户验收；此前请求及产物见 §1。

## 1. 已确认状态与边界

- 两张 2026-12-02 生成的 1024² RGBA 外壳已由用户明确表示“已验收”，且已接入 Battle 场景的两个主动技能槽与四个被动／饰品展示槽；视觉内底仍未制作，Prefab 和其他场景未改。场景结构及验证见 `plan/combat-hud-transparent-assets-handoff-20261130.md` 顶部。
  - 技能：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\skill_slot_shell_retry1\combat_hud_skill_slot_shell_v1_retry1.png`；SHA-256 `aad2a8ff22af4b64d6b6098f9e50aab1cdddc2026c2ff08de923a868f3bbf142`。
  - 饰品：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\accessory_slot_shell_v1\combat_hud_accessory_slot_shell_v1.png`；SHA-256 `8953632ceffd6b173192d6f2cf40d41378e645e92e63dd286f8f886d29b99979`。
  - 饰品外壳四角 8×8 共有 1 个 Alpha=1 像素：透明判定的技术记录仍在，用户的目视验收不是“已清理这个像素”。不擅自修改。
- 两个槽的内底、经验球、正确的大招侧条仍未制作完成。两个内底是各自外壳的后续静态层，并非本批经验球生成请求；不擅自改变它们的生成／派生方式。
- 用户纠正：**头像中央留给头像，大招充能在头像右侧的红色条**。旧 `portrait_fill_v1_derived` 取自头像中央，位置错误、不得部署；已有头像框上的红色区域与动态侧条如何分离仍待处理。
- 原分批顺序中经验球的外环尚未制作，左侧球壳、承托与角标关系已选为方向，因此本文件仅准备**经验球外环与承托**一件，不把整套经验球描述为已完成。
- 经验液体／液面外观尚未定稿；不将参考图已有液面或固定进度当成需求，也不在本批生成或更换液面。

## 2. 图片工作流｜减少重复上传和浪费

### 2.1 两种上传与两种成本分开

1. **聊天／Locus 对话附件**：`read` PNG、截图附件或把图片放进对话会使图像进入会话请求，可能增加多模态上下文 token 和请求体。历史现场发生 128 MB 请求体限制（`memory/known-issues.md` §8），这是字节限制，不等于通用 token 规则；不同模型和服务计费、历史重传与缓存不同，不能承诺节省多少 token。
2. **图片生成 API 的参考图**：每次单独的 `/v1/images/edits` 请求如需参考图，服务端需要收到本次指定的图片。通常逐次请求都要传；不能假装跨请求复用了图片或服务端缓存，除非当时 API 明确提供并实测可靠的复用机制。参考图片输入 tokens 与生成输出 tokens 都可能产生费用，具体以接口 usage 和服务计价为准。
3. 上次两张实测：技能外壳 input image tokens **928**、output image tokens **7024**；饰品外壳 input image tokens **729**、output image tokens **7024**。输出占比较大，减少无必要生图／重试同样重要；字节变小不保证 token 线性下降。

### 2.2 执行步骤

1. **先盘点再选图**：从现有交接和记录核对文件路径、尺寸、SHA-256、用户选择、各图职责；相同文件已经读过且哈希未变时复用既有结论，不重复 `read` 图片或再发对照图。必须判断新视觉细节时，才准备并读取足够小的预览；本任务当前规则为**原图和预览只写盘，提供本地路径，不将图片附件读入对话**。
2. **最少且有职责的 API 输入**：各件只上传必要图像，每张必须承担明确作用；不为保险重复附同一图或每次默认附整屏概念图。已有已选定局部裁片能准确表达本件时，优先提议单张裁片；需要风格和结构不同职责时，新增参考须列明并重报批。不得为了省输入损坏必要边缘、细节或改变已批准参考。
3. **使用可追溯的本地文件**：记录原图与裁片的路径、分辨率、SHA-256、字节数和职责；校验图片确实存在、哈希匹配。图片 API 由本地脚本读取文件，通过 `image[]` 上传；不要把 base64、完整图片响应、整张截图或大量原图字节打印进会话。对用户交付给出 Windows 可粘贴绝对路径，并分别标注候选目录和仅供预览／追溯的目录。
4. **完整审阅后再发**：每次新图片／视频生成前提供完整中文与英文正负提示词、图像参考职责及具体文件、数量、尺寸、质量、背景和相关参数，等待用户明确批准；重复上传虽已在上次使用，若本次参考、提示词或关键参数实质变化仍须重报批。简单的“分析／准备”不是生图授权。
5. **先核对再提交**：确认本批请求数量、目标、授权和输出目录，拒绝覆盖。模型可用性用 `GET /v1/models` 等读操作检查，仅证明列表／网关可访问，不证明生成能力。**禁止把 `1×1` 或空 prompt 探针一概视为必然零成本**：旧记录中无效参数曾被后端忽略而真实出图；不要未经批准发送可能产图的探针。
6. **失败不自动重试**：每次只按明确授权提交；503／超时／结果不明先保存错误和 request ID 并报告，不自动连发、更换模型、降 `quality`、改词或换参考。超时也可能已计费；如有 URL 优先恢复或重新下载同一返回结果，不重复创建生成任务。
7. **先保存再验收**：先将 API 原图落盘并核验大小、格式、Alpha 和 SHA-256，再保存脱敏响应、实际 prompt／参数、usage、请求 ID；不可先删唯一的 base64 导致丢图。自动统计四角、边缘、主体、中央透明及尺寸，仅作证据；颜色、造型、残留与实际观感由用户目视判断。生成与部署是独立阶段。
8. **预算与会话交接**：同时估算图像输入 token、输出 token 及附件字节。长会话累计上传的原图字节接近约 20 MiB 时准备交接、≤30 MB 为保守阈值而非服务保证；若遇 413／128 MB 限制，不在同一会话反复重发，留文字摘要与文件哈希后切换不携带旧图历史的新会话。

### 2.3 已有的正式工作流与本任务适用顺序

项目已存在以下 Skill，本文件是**本次 HUD 任务对它们的应用记录**，不是新建一套替代流程：

1. `skill/workflows/image-asset-generation.md`：素材任务编排、透明 PNG 分级验收、保存与失败处理。
2. `skill/gpt-image-generation.md`：图生图接口、模型、multipart `image[]`、透明参数、版本化结果及历史排障。
3. `skill/session-image-payload-discipline.md`：对话附件与截图的体积预算、写盘和避免重复读图。

直接按本任务已经确认的额外边界执行：图片及预览仅落盘并提供本地路径，**不重复作为附件读进会话**；因此通用素材 Skill 的“默认附图”不覆盖本次用户要求。已有 Skill 没有因本轮查找而修改；如需改进通用 Skill，应先说明改动并取得用户批准。`GET /v1/models` 只表明模型在列表，不证明实际生图正常；`1×1` / 空 prompt 在现有路由不应笼统认定必然零成本（既有项目实践曾意外出图）。

## 3. 下一项：经验球透明外环和承托

### 3.1 本次只生成什么

生成 **1 张透明外环候选**：经验球外缘、承托与小角标座作为一个静态整体，中心及外围透明。去掉参考图球内的液体／液面及数字等示意内容。**仅留角标座外形，不画数字**；未来文字、进度和角色信息点击由现有或后续 UI 层负责。

内底／遮罩不在本次生成：外环通过后，可比较由其开口本地派生与另行生成两条路线，但不预先改变方案、不替用户决定、不自动派生。具体数量和形式需基于实际外环开口、用户选择和验收确定。

### 3.2 参考图

- 唯一上传文件：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop06_experience_orb_reference.png`
- 450×465 PNG，**RGBA 容器但 Alpha 恒为 255，带审阅背景，不是透明成品**；328,303 bytes。
- SHA-256：`15ef79251256068626f8656f204530cd1cab4fdce559bf4a7de0714bd7278ece`，与已有 `crops.manifest.json` 一致。
- 职责：仅提供已选左侧经验球的外环、承托、角标座的造型比例、位置、材质与配色。球内液体、液面和数字为待移除示意；不上传额外整板或 HUD 概念图。总体 HUD 风格权威仍是 `combat_hud_concept_v1.png`，本次不将其作为 API 第二张参考。
- 原比较板保留：`C:\Users\Administrator\Pictures\gptGen\combat_hud_b04_experience_orb_liquid_v2.png`；SHA-256 `d284fd96a07e420584acbdd29abc38e0b2778b57a9ccd2b2049d615aca4fd13b`；不上传整板。

### 3.3 Unity 现状：影响后续接线，不改变本批生图范围

- 2026-12-02 在 Edit Mode 只读核对当前场景 `Assets/Scenes/Battle.scene` 的 `BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot/HudCard/LevelOrb`：RectTransform 当前为 **115×115 Canvas 单位**、`Image` 使用 `hud_orb_disc`、`Mask` 启用且 `Show Mask Graphic=true`；其子级含 `OrbLiquid` 和 `OrbLevelText`。这是当前场景数据，不等于 115 屏幕像素。
- `Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab/HudCard/LevelOrb` 当前默认 `43×53` Canvas 单位；旧交接把 Prefab 值当场景目标不准确。生成校验按场景 115×115 Canvas 单位的候选尺寸做缩小预览，并在实际部署时结合 CanvasScaler 验收。
- 现有球壳 `Image + Mask` 同时显示并遮罩子级；若把本次**中心透明的外环**直接替换到这个 Mask，球内可见性会受到遮罩影响。之后应让外环装饰与合适的实体遮罩职责分开，具体结构另审，不能声称换 Sprite 就完成。
- `HeroHUD.SetLevelExp` 控制当前进度，`SetPendingChoiceCount` 在有待选三选一时显示数字；`BattleHUD` 将 `levelOrbTarget` 交给经验宝石目标。未来接线必须保护这些功能，不在本次更改。

## 4. 完整中英文提示词（待审批）

### 4.1 中文正向

```text
使用图1中的经验球作为唯一直接造型参考，制作一件独立的经验球外环与承托透明素材。尽可能保持图1中已选球壳的正面外轮廓、球体与承托的相对比例、外缘层次、承托结构、小角标座的位置、材质和配色；不要换成另一款经验球。

只保留静态外环、承托和角标座的造型。彻底去掉球内的液体、液面与其他填充示意，中央球体区域留出完整的真实透明开口，供以后独立叠加内底、进度与文字；不在角标座上画数字或文字。保留属于外环和承托的边缘，不要为了挖空而破坏外壳结构。

只画一件完整组件，正面平视，保持自身比例居中，四周留适当透明安全边；组件外和中央开口均真正透明。保持参考图的战斗 HUD 形体与材质层次，不画其他界面、人物、文字或数字。
```

### 4.2 中文负向

```text
球内液体、液面、波纹、球内颜色填充、中央实心圆盘、进度示意、数字、文字、EXP、百分比、人物、技能或饰品图标、第二个经验球、多个候选、缺失承托或角标座、额外装饰、明显改变比例或变形、侧视、透视、裁切、地面、投影、外发光、光晕、彩色背景、棋盘格、九宫格线、水印、模糊、噪点、塑料质感。
```

### 4.3 English positive

```text
Use the experience orb in image 1 as the sole direct design reference and create one isolated transparent asset for its outer ring and supports. Match the selected orb shell's front-facing outer silhouette, relative proportions of the orb and its supports, layered rim, support structure, small badge mount position, materials, and palette as closely as practical. Do not replace it with a different experience-orb design.

Keep only the static outer ring, supports, and badge-mount shape. Completely remove the liquid, liquid surface, and other example fill inside the orb; leave the central orb area as a complete genuinely transparent opening for a separate backing, progress display, and text to be added later. Do not draw numbers or text on the badge mount. Preserve the edges that belong to the ring and supports; do not damage the shell structure when creating the opening.

Draw exactly one complete assembly, front view, centered without changing its proportions, with a reasonable transparent safety margin. Both the region outside the assembly and the central opening must be genuinely transparent. Preserve the reference's combat HUD shapes and material layering. Do not draw other UI, characters, text, or numbers.
```

### 4.4 English negative

```text
liquid inside the orb, liquid surface, ripples, colored inner fill, solid central disc, progress example, numbers, text, EXP, percentage, character, skill or accessory icon, second experience orb, multiple alternatives, missing supports or badge mount, extra ornaments, visibly changed proportions or distortion, side view, perspective, cropped subject, ground, cast shadow, outer glow, halo, colored background, checkerboard, nine-slice guides, watermark, blur, noise, plastic material.
```

实际请求计划把上述 **English positive + 空行 + `Negative constraints: ` + English negative** 合并为 `prompt`；中文仅用于审阅。批准后如这些文本实质变化须重新审批。

## 5. 一次请求参数（提案）

| 项目 | 拟议值 |
|---|---|
| 内容 | 经验球静态外环＋承托＋无数字角标座；不含球内液面、底盘或文字 |
| 请求 | `POST https://api.muskapis.com/v1/images/edits`，`gpt-image-2.6-sunburst` |
| 参考 | 仅 §3.2 的 `crop06_experience_orb_reference.png` 1 张；提交前核对 SHA-256 |
| 尺寸／质量 | `1024x1024`，`quality=max`，`output_format=png`，`n=1` |
| 透明 | `background=transparent`；必须实际检查 Alpha，不能只看请求或响应回显 |
| 输入保真 | 不发送 `input_fidelity`，沿用本批成功单图透明件的参数；不变相降低 `quality` |
| 次数 | **一次生成请求，一张**；失败不自动重试、不换参数、不进入内底制作 |
| 成本口径 | 最近两个 1024² 的模型结果各 output 7024 image tokens；参考输入及总 usage 依实际响应，金额依服务商价格，无固定承诺。提交前核对模型、输入哈希及可获得的价格信息 |
| 候选目录（拟） | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\experience_orb_frame_v1\`；如已存在不覆盖 |
| 审计目录（拟） | `C:\Users\Administrator\Pictures\gptGen\combat_hud_transparent_v1\experience_orb_frame_v1\`；保留图片、提示词、请求、脱敏响应、状态和 usage |
| 预览目录（拟） | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\_check\experience_orb_frame_v1\`；仅预览／技术记录 |

## 6. 验收重点与停止条件

1. 成图格式为 1024² RGBA；检查四角、画布外边、中央开口及半透明边缘。若返回 RGB 或画出棋盘格，透明不成立。仅当真实四角 8×8 每像素 Alpha=0 才称**严格四角透明通过**；若仅有极低 Alpha 边缘，记录数量与强度并交用户判断，不擅自清零。
2. 外环、承托、小角标座与已选参考可辨认地对应，无遮挡／裁切；正视、比例自然，中央不烘液体、填充、数字或文字。图生图可能重绘，不承诺逐像素不变，不能只依靠量化阈值通过。
3. 以生成图主体框保持纵横比，提供深／浅底与参考对照，以及约 115×115 Canvas 单位尺度的 1:1 模拟和放大预览；它不是最终屏幕截图，不代表真实缩放或部署通过。
4. 后续需要真实内底时，检查开口与内底／Mask 的实际叠合；不能直接把中空外环交给当前 Mask 并宣称正确。需要单独批准内底处理和 Unity 导入。
5. 仅在用户明确批准后发送一次请求；错误、透明不符或结果丢失即报告，不自动重试。不把本审批扩展到头像／大招、技能／饰品内底、其他 UI 或工程部署。
