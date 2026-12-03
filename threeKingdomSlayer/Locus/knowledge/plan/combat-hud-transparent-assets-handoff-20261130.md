---
id: kd_0a6468e6-a3f7-4db0-8071-33303a7335bf
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 透明件｜交接（2026-11-30）

## 最新决定｜四项整体排布先由用户出概念图

> **用户最新决定**：重新思考**经验球、大招充能、头像框、装备计数**四者的排布关系；用户表示“我先出个概念图”，并确认这部分功能可以独立制作整体概念图。当前等待用户提供概念图；之后依据用户给出的图讨论排布和拆件。概念图是这一局部功能组的设计依据／沟通阶段，不改变最终需要可部署分层素材的目标。
>
> **经验球来源已确认**：用户选择此前列出的现有裁片 `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop06_experience_orb_reference.png` 作为已验收经验球造型的拆分参考；其本身带审阅背景，不是独立透明生产件。已接入的经验球外环 `Assets/Sprites/UI/Combat/hud_exp_orb_frame_v1.png` 保留；**不要再问用户经验球来源**，也不要把旧文中“液面未定”覆盖最新确认。
>
> **头像框仍需重做**：具体造型和它与经验球、大招充能、装备计数的排布关系，以用户将提供的概念图及后续明确要求为依据；不要先按旧头像候选锁定造型，也不要把旧组合审阅图当成新方案。
>
> **当前停止边界**：用户要先出概念图，本次不生成、不裁切、不拆分、不改 Unity；不假定装备计数的具体位置、视觉样式或交互行为。收到概念图后先确认内容和图中四项关系，再讨论实现方案与分层；任何远程生图另按工作流提交提示词与参数等待批准。
>
> 下方「前一轮纠正」保留拆分素材需求和技术线索；其中旧的执行顺序**由本条用户最新决定覆盖**。另一个对话生成的旧错误组合图及请求记录仍保留审计，不重用或删除。


## 前一轮纠正｜交付可部署拆分素材（执行顺序以文首最新决定为准）

> **历史纠正（阶段顺序已更新）：**“我要的是可以部署在游戏内的拆分美术素材……当前经验球的造型已验收缺乏拆分，而头像框需要重做。”这些最终交付目标仍有效；用户后来明确选择先自主出一张涵盖四项功能关系的局部概念图，见文首，不应把当时针对错误方案的否定扩大成禁止用户提出的概念图。
>
> **上轮错误及结果：**上一轮误把正式拆分素材需求写成不透明组合审阅图；另一对话已据此生成 1 张，HTTP 200，事实与请求记录保留在后文历史记录 §I。该图是 RGB 审阅图，不能作为本任务可部署分层成果；用户指出任务方向错误，**不得把其视为已验收、自动用于生产或继续按下方旧提示词生成**。不得删除现有图及审计记录，也不要覆盖。
>
> **当前范围和状态：**经验球是**沿用用户已验收的现有造型做分层**，不是设计新经验球；头像框是**需要重做**，不是把现有候选当成已确认的新款。尚未制作本轮经验球正式拆分件或重做头像框正式件；本次只修正交接，不生图、不裁切、不派生、不改 Unity。

### 1. 经验球：保形拆分，目标为可部署图层

- 用户最新确认以 `crop06_experience_orb_reference.png` 现有裁片作为经验球已验收造型的拆分参考，见文首；旧文关于液面未定的说法不覆盖用户的最新确认。该裁片是带背景的完整参考，不等于透明分层已制作。
- 已确定的外环 Sprite 是 `Assets/Sprites/UI/Combat/hud_exp_orb_frame_v1.png`，SHA-256 `b454f5599204501bd978f1aec02ee2b3c8cf7d10d628fbc9db19c4850c055803`，已接入 Battle 场景。可复用，**不要重画或覆盖已验收外环**。
- 用户已确认的裁片：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\crop06_experience_orb_reference.png`，450×465，SHA-256 `15ef79251256068626f8656f204530cd1cab4fdce559bf4a7de0714bd7278ece`，是原比较板左侧**带审阅背景的不透明参考裁片**，不是已分离的透明正式素材。其原板 `C:\Users\Administrator\Pictures\gptGen\combat_hud_b04_experience_orb_liquid_v2.png` SHA-256 `d284fd96a07e420584acbdd29abc38e0b2778b57a9ccd2b2049d615aca4fd13b`。用户将先出四功能整体概念图，之后再据此处理拆分。
- 场景目前仍有旧 `hud_orb_disc.png` 和纯白染色 `hud_orb_liquid.png`；已验收整体造型与现有游戏中的临时内部不能混为一谈。实测新外环开口与旧 `BallMask` 尺寸不完全吻合，需要按最终源图和实测外环开口对位。
- 建议按运行职责准备独立透明层：①复用已有外环／承托；②与已验收造型一致的内部静态底层；③可按经验进度从下往上变化的液体／填充视觉；④如实际叠合需要，提供内部形状技术遮罩。必要的遮罩是技术层，**不替代真实美术层**；最终层数和是否本地派生按参考实际结构确定，不多拆无用件。数字由 UI 运行时显示，不烘入 PNG。
- 如果源图为 RGB、背景与内部已烘焙或遮挡，不能承诺“无损直接拆成全部层”；应先检查源文件与 Alpha，说明哪些可以真实提取、哪些只能保形补绘或重新生成，并将候选方法、对位方式和输出数量给用户审核。禁止把提取的示意固定液面当成动态进度完成。
- 所有相互叠装的层应明确共同基准：源画布、开口坐标、主体 bbox／锚点与显示 Rect；实际检查 0%、50%、100% 视觉、边缘和接缝，不能只凭要求模型“像素一致”就假设对齐。经验球实际保留 `HeroHUD.SetLevelExp` 的自下向上进度、待选次数数字、宝石飞行目标，是否实际改工程另看授权。

### 2. 玩家头像框：重做并分层

- 目标是**新的可部署头像框美术**，不是此前组合审阅图。人物头像独立可替换，**红色大招充能在头像右侧轨道**，不填头像中央；沿用既有运行时自下而上充能语义。
- 产出至少需要能表达静态框／空底轨和独立动态红色充能；可让框与静态底轨一体，或按实际需要分开，但不能把固定红色进度烘进静态框。新头像窗应能容纳已有独立玩家头像；不生成具体人物肖像，不沿用错误 `portrait_fill_v1_derived`。
- 现有 `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\portrait_frame\combat_hud_portrait_frame_v1.png` 只是未验收旧候选，其右侧红色已烘焙；**用户已说头像框要重做，不得自动把旧候选当作新框的保形目标、批准款式或直接部署件**。重做以哪张图为造型依据、需要避免什么、旧左侧款式是否仍保留，需要用户明确；HUD 主画风可参考 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，不擅自把它具体某个局部解释成已批准造型。
- 正式头像框与充能层需实际对位；验证 0%、50%、100% 时右侧轨道连续、0% 不留固定红色、头像开口透明且不被遮挡。大面积透明留白下，UGUI 直接按整张画布竖向裁切可能造成视觉进度延迟或提前满格，需实际检验，不能先宣称已解决。
- 未来若获准接入：场景实例 `Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot/HudCard/UltPortraitButton`、`Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab`、`Assets/ScriptableObjects/Warrior/HeroHUDSkin_Zhangfei.asset` 存在各自职责及覆盖关系；`HeroHUD.ApplySkin` 会设置大招与头像 Sprite，且须保护现有点击／轮廓热区与 QTE，不可只改一处就声称完成。

### 3. 前一轮接续建议（步骤顺序已过时，见文首）

1. **已被最新决定覆盖**：不再询问经验球源图；用户已选择 `crop06_experience_orb_reference.png`。头像框和四项功能的排布等待用户先出概念图。
2. 在用户概念图提供并讨论确认后，再制定**透明可叠装生产件**清单、每件尺寸与共同坐标、参考职责、可复用／派生／需要生成的区别和目标显示检查；远程生成前给完整中英文正负词、参考图、参数、请求数与交付路径供用户明确审批。不要使用下方错误组合图的词或参数。
3. 外部生成逐批审批、`quality=max`、失败不自动重试；图像与预览只落盘、不读大图进对话。输出应为独立透明文件或明确可切分的透明生产图，并实测 Alpha、互相重叠、共同画布、目标尺寸；透明通道不等于已经验收。**生成完成不自动授权 Unity 导入或工程修改。**

可复制接续语（已更新）：

```text
请阅读 plan/combat-hud-transparent-assets-handoff-20261130.md 文首「最新决定｜四项整体排布先由用户出概念图」及 skill/session-image-payload-discipline.md。经验球已选现有 crop06 裁片，头像框需重做；我会先提供经验球、大招充能、头像框、装备计数的整体概念图。等我提供图后再讨论这四项的关系及可部署分层，不要按旧错误组合图或旧提示词推进；未经明确批准不生图、不裁图、不导入或修改 Unity。图片和预览只落盘并提供 Windows 绝对路径。
```

---

## 历史审计｜错误的经验球与头像框组合审阅方案（已作废）

> **重要：本节 A–I 为历史审计，不是当前执行计划或当前素材验收口径。** 用户已明确纠正：需要可部署拆分美术，经验球造型已验收、头像框需重做；后来用户决定先自主出四功能整体概念图。不得使用下方“待定”“待批准”“待验收”以及旧接续语指导后续执行；以文首「最新决定」为准。

> **历史状态（2026-12-03 更新）：用户已明确批准，已按本方案提交 1 次，组合审阅图已生成（HTTP 200，46.56 s）并落盘，待用户目视验收；未拆图、未派生正式层、未导入 Unity、未改工程资产。** 经验球新内底／液体与头像框正式分层仍未制作。原「尚未生成、尚未收到批准」的方案文本与提示词保留在 §C–§H 作历史；本轮生成结果见 §I。方案通过后是否做正式层、走派生路线或改 Unity，仍须另行批准。
>
> **阅读优先级（已过时）**：此前本节是这两件的接续入口；现在仅保留审计，实际任务与优先级以文首「最新决定」为准。

### A. 已确认的进度与边界

**经验球**

- 已验收的透明外环已接入 `Assets/Scenes/Battle.scene`：`Assets/Sprites/UI/Combat/hud_exp_orb_frame_v1.png`，与生成原图 SHA-256 一致，均为 `b454f5599204501bd978f1aec02ee2b3c8cf7d10d628fbc9db19c4850c055803`。**不要重做或替换已验收外环。**
- 当前内部仍是旧 `Assets/Sprites/UI/Combat/hud_orb_disc.png`、`Assets/Sprites/UI/Combat/hud_orb_liquid.png`；液体图是纯白像素，现由场景 Image 染成蓝色，**这不是新液体美术已验收的意思**。
- 用户之前选择比较板左侧的外壳、承托和角标关系作为组件方向，但**球内液体颜色、液面和内底外观没有定稿**。不能把旧比较图里的金色液面当成用户已认可。
- 现有功能须保留：经验进度从下向上增加；球内数字是待选三选一次数，0 时不显示；`HeroHUD.levelOrbTarget` 是经验宝石的飞行目标。数字由运行时显示，不画进正式底图。
- 本轮只读核对的场景层级为 `Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot/HudCard/LevelOrb`：根 Rect 112.5×112.5 Canvas 单位，子级 `BallMask` 70×86（旧底图 + Mask）、`BallMask/OrbLiquid` 66×80（Filled / Vertical / Bottom）、`OrbFrame` 150×150（新外环）、`OrbLevelText`。这是当前 Edit Mode 观察，不是统一设备上的屏幕像素，也不代表动态显示已在本轮测试。
- 新外环的透明开口统计范围约为源图 `(225,168)–(802,708)`，按 150×150 的外环 Rect 换算约 84.5×79.1 Canvas 单位；旧 `BallMask` 为 70×86。两者并不完全相同，**正式内底／遮罩须根据实际开口重新对位和验证**，不能只把图按整张画布叠上。

**玩家头像／大招框**

- 用户此前只选择头像比较板**左侧头像框造型方向**；现有透明候选 `_art_process/Authoring/combat_hud_transparent_v1/portrait_frame/combat_hud_portrait_frame_v1.png` **尚未目视验收、尚未接入**，其右侧红条已画进框里，不能直接当作无充能底轨。
- 头像中央留给可替换人物头像；**大招充能在头像右侧红色条**。`portrait_fill_v1_derived` 是从中央头像开口派生的错误层，**禁止使用或部署**。
- 只读核对 `Assets/Scenes/Battle.scene/BattleHUD(Canvas)/Combat/Hero/HeroHUDParent/HeroHUDRoot/HudCard/UltPortraitButton`：当前仍是旧 `UltBase`、`UltFill`、`Head`，其中 `UltFill` 是 Filled / Vertical / Bottom，旧 `PortraitFrame` 停用。`Assets/ScriptableObjects/Warrior/HeroHUDSkin_Zhangfei.asset` 运行时会覆盖 `ultimateBaseSprite`、`ultimateFillSprite` 和 `portraitSprite`。以后若获准部署，不能只改场景 Sprite 而忽略皮肤、Prefab／场景 overrides 及点击热区。
- 旧头像充能 Sprite 在 400×400 画布内只有一部分是不透明轨道。若新动态层也带大量透明留白，沿整个 Rect 自下而上填充可能出现视觉延迟或提前满格；这是需要验证的风险，不是本轮已测出的运行时故障。
- 当前 HUD 美术和布局权威始终是 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`。已否决的是过去那张**整体组合**，不能恢复为组合参考；仅用户选中的左侧头像框造型方向有效。

### B. 先做什么、通过后做什么

1. **拟先做 1 张完整组合审阅图**：同一张图内展示经验球内部候选 + 玩家头像框／右侧部分充能，组成可辨认的一组。经验球保留已验收外环；头像框使用尚未验收的透明候选作造型起点；人物只用中性占位，不画真实头像。**这是不透明概念审阅图，不是最终透明分层 Sprite，不得直接切图部署。**
2. 用户目视确认后，再讨论正式生产：经验球保留现有外环，另处理内底、动态液体及必要技术遮罩；头像框处理静态外框／右侧空底轨、单独红色充能层，以及已有可替换头像。**内底要生成还是本地派生、动态层外观与像素对位，须在审阅图确认后另行确定。**
3. 正式素材验收需要看目标尺寸及 0% / 50% / 100% 叠合，检查空轨、充能、开口、透明边和数字可读性；生成图不保证同像素对位。实际导入、场景／Prefab／皮肤接线和运行验收是独立阶段，须按届时授权处理。

### C. 一张组合审阅图：参考与参数（待批准）

| 顺序 | 参考文件 | 本次职责 | 文件事实与 SHA-256 |
|---|---|---|---|
| 图 1 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\experience_orb_frame_v1\combat_hud_experience_orb_frame_v1.png` | **已验收**经验球外环，约束外环、承托造型及材质；重点设计内部 | 1024×1024 RGBA，811,086 bytes；`b454f5599204501bd978f1aec02ee2b3c8cf7d10d628fbc9db19c4850c055803` |
| 图 2 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\portrait_frame\combat_hud_portrait_frame_v1.png` | **尚未验收**头像框候选，仅作为头像框轮廓、材质与右侧轨道起点；不把烘焙红色当正式动态层 | 1024×1024 RGBA，890,996 bytes；`1ac4afb8498099668f9b2d1d3f80faa333adf299f5f1e7f3e5e8107885ce45b8` |
| 图 3 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_concept_v1\combat_hud_concept_v1.png` | 当前 HUD 整体画风、材质、尺度和两个组件的位置关系；不复制整屏或示例内容 | 1024×1536 RGB，3,333,141 bytes；`d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0` |

以上文件本轮已核对存在且哈希与记录一致；**跨会话或设备须在提交前重新核实**，不以相似文件替代。按图 1、2、3 的顺序各上传一次；HUD 权威图只负责整体语境，不改已验收外环的身份。

| 项目 | 提案，未提交 |
|---|---|
| 接口 / 模型 | `POST https://api.muskapis.com/v1/images/edits`；`gpt-image-2.6-sunburst` |
| 画布 / 次数 | `1536x1024`，PNG，`n=1`；普通不透明审阅背景，**不发送 `background=transparent`** |
| 质量 | `quality=max`；不发送 `input_fidelity`（该路由与 max 同发曾稳定 502/503；不擅自降档） |
| 参考 | 上表 3 张 `image[]`，按顺序上传 |
| 失败 | 只执行本次获得明确批准的 1 次请求；失败或超时先保存状态和 request ID 并报告，不自动重试、不改词、不降档、不换参考 |
| 费用 | 实际输入、输出 usage 和费用以服务商响应及账单为准，不把聊天 token 与接口费用混算 |
| 拟议候选目录 | `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_p0\orb_portrait_content_review_v1\` |
| 拟议审计目录 | `C:\Users\Administrator\Pictures\gptGen\combat_hud_orb_portrait_content_review_v1\` |
| 本轮范围 | 仅审阅图与审计记录；不裁图、抠图、制作正式层、导入或改 Unity |

两处拟议输出目录在本轮检查时均不存在；真正提交前再次检查，**不得覆盖现有产物**。生成前按需只做 `GET /v1/models` 等不会产图的可用性检查；它不保证实际生图成功，不发送可能产生计费图片的探针。先保存原图，再校验格式、尺寸、文件大小和 SHA-256，并保存实际提示词、参数、request ID 和脱敏响应 / usage。图片、预览和 base64 不读入对话，按 `skill/session-image-payload-discipline.md` 写盘并给用户 Windows 绝对路径。

### D. 中文正向提示词（待批准）

```text
请使用三张参考图，制作一张竖屏三国动作游戏战斗 HUD 的局部视觉审阅图，集中展示一组相互搭配的经验球和玩家头像／大招按钮。这是一张设计审阅图，不是可直接切片部署的透明素材。

图1是已经确定造型的经验球外环。保留其外缘、承托结构、轮廓、装饰关系和材质风格，不要重新设计或替换外环。请重点为它设计球内的静态底色与经验液体外观：在球体内部展示部分经验，液体从底部向上占据球体的一部分，上方保留可辨认的空余区域。内底与液体需要有清晰的视觉区分，缩小后仍能看出经验进度。液体颜色、质感和液面是本次提出的候选，应与图1外环及整套 HUD 协调，不将任何参考图中的示意液面或固定进度视为已确定样式。

图2是尚待验收的头像框候选。以其中的头像框轮廓、金属边缘、装饰与右侧弧形轨道作为造型起点，形成一枚完整的玩家头像／大招按钮。中央明确留作可替换的人物头像区域，可用简单中性占位表达，不绘制具体人物。右侧轨道清楚展示部分红色充能：下段有红色，上段仍可辨认为空轨。红色应位于头像右侧的轨道，而不是填满头像中央。

图3只用于理解当前战斗 HUD 的整体画风、材质、尺度层级，以及经验球和头像按钮之间的位置关系。请让经验球与头像按钮读作一组：经验球在头像附近的上方，二者各自是可辨认的不同组件，不画成两个头像框，也不合并成一个无法区分功能的图形。组内摆放与相对尺度参考图3，不复制整屏游戏画面。

整体沿用图3的墨色、深铁、克制暖金属边缘与三国动作游戏 HUD 气质。保持组件造型清楚，装饰服务于小尺寸阅读，不增加与功能无关的大型饰物。

只画一组经验球和头像／大招按钮，正面、完整展示，使用干净的中性审阅背景。不要绘制数字、文字、人物、战场或其他 HUD 控件。经验液体与右侧红条仅为局部填充示意；最终经验进度、充能进度、头像和数字将由游戏独立控制。
```

### E. 中文负面提示词（待批准）

```text
不要把经验球画成第二个头像框，不要遗漏经验球或玩家头像框，不要拆成彼此无关的零件示意图，不要画多组候选或完整游戏界面。

不要改变已验收经验球外环的主要轮廓、承托和装饰，不要移除头像右侧轨道，不要把红色充能画在头像中央，不要把经验液体画到外环之外。不要具体人物、面孔、名字、文字、数字、百分比、EXP、技能图标或额外状态图标。

不要把内部液体、头像内容和充能表达为必须永远固定的一体玩法；不要复杂微雕、夸张兽首、霓虹科幻、仙侠、塑料质感、过曝高光、过强外发光、倾斜透视、画面裁切、标题、编号、网格、水印或棋盘格背景。
```

### F. English positive prompt (pending approval)

```text
Use the three supplied references to create one local visual-review image for the combat HUD of a portrait-oriented Three Kingdoms action game. Show one coordinated group consisting of an experience orb and a player portrait/ultimate button. This is a design-review image, not a transparent production atlas or a directly deployable sprite.

Image 1 is the already approved outer frame of the experience orb. Preserve its outer rim, mounts, silhouette, ornament relationships, and material language; do not redesign or replace the outer frame. Focus on proposing the orb's inner backing and experience-liquid appearance. Show a partially filled state: the liquid rises from the bottom and occupies part of the orb, with a clearly distinguishable empty area above it. The backing and liquid must remain visually distinct and readable when reduced to game HUD size. Liquid color, material, and surface are proposals for this review; do not treat a reference image's example liquid or fixed progress as an already approved design.

Image 2 is an unapproved portrait-frame candidate. Use its portrait-frame silhouette, metal edging, ornaments, and curved track on the right as the starting point for one complete player portrait/ultimate button. Keep the center clearly reserved for a replaceable character portrait; a simple neutral placeholder is acceptable, but do not draw a specific person. Show partial red charge in the right-side track, with the lower segment red and the upper segment visibly empty. The red charge belongs in the track to the right of the portrait, not across the portrait center.

Use image 3 only for the current combat HUD's overall visual language, material treatment, scale hierarchy, and the positional relationship between the experience orb and portrait button. The orb and portrait button should read as one coordinated group, with the experience orb near and above the portrait. They must remain recognizable as two different components: do not draw two portrait frames, and do not merge their functions into one indistinguishable shape. Follow image 3 for their general relationship and relative scale without copying the complete game screen.

Keep the dark ink, deep iron, restrained warm-metal edges, and Three Kingdoms action-game HUD character of image 3. Use clear forms and details that support small-size readability; do not add large unrelated ornaments.

Show exactly one complete orb-and-portrait group from the front on a clean neutral review background. Do not draw numbers, text, characters, battlefield, or other HUD controls. The shown liquid and red charge are only partial-progress examples; experience progress, ultimate charge, portrait, and numbers will remain independently controlled in the game.
```

### G. English negative prompt (pending approval)

```text
Do not turn the experience orb into a second portrait frame. Do not omit either the experience orb or the player portrait frame, separate the group into unrelated exploded-view parts, show multiple alternatives, or draw a complete game screen.

Do not change the approved orb frame's main silhouette, mounts, or ornaments. Do not remove the right-side portrait track, put red charge across the portrait center, or spill the experience liquid outside the orb frame. No specific character, face, name, text, number, percentage, EXP label, skill icon, or extra status icon.

Do not imply that the internal liquid, portrait content, and charge must be a permanently fixed single gameplay layer. No dense micro-engraving, oversized animal-head ornaments, sci-fi neon, xianxia, plastic material, blown-out highlights, strong outer glow, tilted perspective, cropped components, title, numbering, grid, watermark, or painted checkerboard.
```

### H. 审阅重点与接续语

- 经验球外环的主体轮廓、承托、装饰是否与已验收件一致；球内暗底、液体颜色／质感、液面及空满区是否易读。
- 头像框与经验球是否是两个不同组件并形成一组；头像中央是否留给人物、红色是否只在右侧轨道；整体缩小后是否清楚。
- 生成前展示上述中英文正负提示词、参考职责、参数及一次请求范围，等待用户在接续对话中明确批准。任何对参考、提示词或关键参数的实质调整须重新报批。
- 审阅图、预览和历史输入只写盘，不把大图读入聊天；用户判断视觉是否通过。是否制作正式图层、选择派生路线或改 Unity，均不由本次审阅图自动授权。

可复制的接续语：

```text
请阅读 plan/combat-hud-transparent-assets-handoff-20261130.md 顶部「接续重点｜经验球内部与玩家头像框组合审阅方案」和 skill/session-image-payload-discipline.md。先复述两件当前进度与生成范围，核对三张参考文件路径、尺寸和哈希，并展示完整中英文正负提示词、参数与输出位置；等我明确批准后，再按获批内容发起一次生成。不要自动重试、拆图、导入 Unity 或修改工程。图片和预览只落盘，提供 Windows 绝对路径，不作为附件读入聊天。
```

### I. 历史生成结果（2026-12-03；组合审阅方向已被用户纠正，仅供审计）

**提交**：按 §C–§G 原样提交 1 次，未改词、未降档、未换参考、无重试。`POST /v1/images/edits`、`gpt-image-2.6-sunburst`、`1536x1024`、`quality=max`、`output_format=png`、`n=1`；未发送 `background`（响应回显 `opaque`），未发送 `input_fidelity`。提交正文 3706 字符，SHA-256 `72817b970a0743db422e9a20dc2679d356a95aaa3c817474daf9c9ab8d2682f0`。脚本 `Tools/visual_brief/submit_combat_hud_orb_portrait_content_review.py`（`--dry-run` / `--approve`），提示词真源 `Tools/visual_brief/prompts/combat_hud_orb_portrait_content_review_v1.{txt,cn.txt,negative.txt,negative_cn.txt}`。

**产物**

| 路径 | 内容 |
|---|---|
| `C:\Users\Administrator\Pictures\gptGen\combat_hud_orb_portrait_content_review_v1\` | 审计原图 + prompt / prompt_cn / negative / negative_cn / request / response(.raw) / status |
| `_art_process/Authoring/combat_hud_p0/orb_portrait_content_review_v1/combat_hud_orb_portrait_content_review_v1.png` | 候选目录同一份拷贝 |

1536×1024、PNG Color Type 2（RGB，符合「不透明审阅图」预期）、2,045,364 bytes、SHA-256 `40a3cc5dc2ee2b6dd2eadebf7e53a2c10d6f9382c8247201d43c3bc5e8ee06ba`（两处一致）。usage：in 4320（image 3584 / text 736）、out 5488。

**机器初检（只统计数字，未把图读入对话）**

- 背景：四角 64×64 均值 34–38、标准差 1.4–2.0；无棋盘格、无纯白板（near-white 0.01%）。
- 内容 bbox x 565–980、y 17–950，上下分离为两件：上件（经验球区）400×438 于 y 17–454，下件（头像区）409×474 于 y 477–950，中间 22 px 空隙 → 两件读作一组且未被合并成一个形状。
- 构图偏离：竖排组合在 1536×1024 横画布上占满高度（上边距 17 px、下边距 74 px），左右各约 565 px 空白。若要更充分的审阅排版应改横排或改画布比例，须另行报批。
- 红色像素：球区占该区 6.9%、头像区占 3.8%；最大红色连通块 x 630–901 / y 243–339（在球区内部，疑似球内液体或红色装饰带），头像区另有 x 896–964 / y 656–827 的红色块。**「红色只在头像右侧轨道」无法用数字判定，需目视。**

**未做**：裁切、抠图、内底／液体正式层、头像框「无红色空底轨」版本、技术遮罩、Unity 导入与接线。§B 第 2、3 步仍待审阅图通过后单独批准。

---

> **四类生命 HUD 组图｜2026-12-02**：用户明确要求同张概念图包含玩家生命 HUD、普通敌人生命 HUD、Boss 生命 HUD 和精英敌人 HUD。上一张只含玩家／Boss 的双条审阅板是范围遗漏，保留审计，不代表四类任务完成或用户验收。用户批准后新版四类同板已提交 1 次、HTTP 200，1536×1024 RGB，待用户目视验收，未拆图／部署；路径、哈希、完整提示词与使用量见 `plan/combat-hud-four-health-hud-board-review-20261202.md`。

> **生命槽组图｜2026-12-02（历史，两类范围已被上条纠正）**：用户要求先按组而非逐件生图；已批准并提交玩家＋Boss 两条生命槽 1 张不透明审阅板，HTTP 200，1536×1024 RGB，待用户目视验收，未拆图／部署。成图、原始参数、哈希和费用口径见 `plan/combat-hud-light-decorated-health-bars-generation-review.md` 顶部；此前头像空轨单件方案暂未执行。

> **参考比例与轮廓热区｜2026-12-02**：用户指出按钮大小排布偏离参考，随后选择“轮廓热区”。底部 HUD 已按概念图宽度等比、底部锚定重排；头像和前两个主动技能槽挂载由 Sprite 生成、中心填实的轮廓射线过滤，避免矩形透明角互相抢点。布局代码与场景均已保存并从磁盘回读；保存前为原 dirty 场景留了副本。Play Mode 下使用临时 HUD 可见状态验证中心命中、空槽禁用、装备和冷却，未推进路线或修改存档；实机触控、QTE和其他分辨率仍未验收。代码、技术遮罩、对照图与完整后续 UI 生图方案见 `plan/combat-hud-reference-proportion-and-portrait-charge-generation-20261202.md`，**该方案尚未获生图批准，未发起生成**。

> **最新状态覆盖｜2026-12-02**：技能键与饰品槽透明外壳已生成并获用户目视验收，且已接入 `Assets/Scenes/Battle.scene` 的主动技能槽 0–1 和被动／饰品展示槽 0–3；仅改场景实例，未将新外壳套用 Prefab 或其他场景。两者视觉内底未制作，当前使用旧底面与为对齐外壳开口而本地派生的技术遮罩。头像中央是头像，不是大招填充；大招充能应在右侧红色条，`portrait_fill_v1_derived` 因位置错误不得部署，现有头像外框候选的右侧红色部分是否可供动态充能仍需处理和验收。**经验球透明外环已生成并获用户目视验收；内底／遮罩未制作、未接入 Unity。** 结果及图片工作流见 `plan/combat-hud-image-workflow-and-experience-orb-generation-review-20261202.md`。以下内容为 2026-11-30 历史快照，凡与本条冲突以本条为准。
>
> **问题 1 修复｜2026-12-02**：用户指出“武装槽和饰品槽应常驻，且似乎没有使用验收素材”。此前接线确实有两处遗漏：① `FrontItemBar.RefreshActiveSkillSlots` 和 `PassiveSkillRow.FillSlots` 原本隐藏空槽；② 旧 `ButtonFace`（`hud_slot_token`）绘制在新外壳前方，图形覆盖外壳约 96%，因此场景虽然引用了新图，实际仍看似旧占位。现 `FrontItemBar` 按 `ActiveSkillInventory.Capacity` 显示已开放空主动槽、禁用空槽按钮；`PassiveSkillRow` 按 `AccessoryLoadout.Capacity` 保留已开放的空槽并关闭空内容图标。`ButtonFace` 的图形改用各自既有技术遮罩，将旧底的深色局限在开口，露出通过验收的外壳；未制作新的美术内底。V1 限次道具路径不改。
>
> **验证**：C# 完整编译成功、Console error 0；Play Mode 真实场景中的空库存验证 2 主动+2 饰品常驻、空按钮禁用；内存模拟解锁后 3+3、恢复后 2+2；模拟装备、同级替换、饰品移除、主动冷却及冷却期间列表刷新均通过。EventSystem 在临时显示 HUD 下射线能够命中装备槽（未触发战斗技能）。临时切换落地页显示做图像验证：遮挡修复后与禁用外壳基线比对，4 个槽区域均有明显像素差，空槽及一件主动/一件饰品的示例截图已落盘 `Library/Locus/tmp/hud_slot_visibility_20261202/`。这是落地页中的临时 HUD 显示，不是正式战斗、真实装备来源或用户体验验收。退出 Play 后重新从磁盘 Preview Scene 验证 6 处素材，场景当前仍 dirty（本次已保存槽图引用，未覆盖后续内存状态）。**已有内容限制**：只有前两个武装槽有通过验收的布局与新美术；额外主动槽沿用原先的旧布局/旧美术，具体目标位置尚未确定，不得据此宣称额外槽已完成新 HUD 视觉接入。此前场景保存自动序列化的无尽装备池引用属于并行工作，不得误回滚。
>
> **场景接入验证**：四张新 Sprite 为 `Assets/Sprites/UI/Combat/hud_skill_slot_shell_v1.png`、`Assets/Sprites/UI/Combat/hud_skill_slot_mask_v1.png`、`Assets/Sprites/UI/Combat/hud_accessory_slot_shell_v1.png`、`Assets/Sprites/UI/Combat/hud_accessory_slot_mask_v1.png`；遮罩由对应外壳最大封闭透明开口向外扩 4 个源像素派生，是点击／背景／冷却所需的技术轮廓，不是新设计的彩色内底。
>
> **历史口径｜2026-12-03（其他 HUD 部署事实可参考；经验球内部和头像框以文首最新纠正为准）**：四类生命 HUD 与经验球外环已接入 `Assets/Scenes/Battle.scene`；主动技能槽放大到 190 / 180 像素（原设计 121 / 130），饰品槽 120 不变，槽内图标 129 / 122 对 72；旧 `ItemSlot_2/3` 已关。实现与实测数字见 `plan/combat-hud-health-modular-production-plan-20261203.md` §11。
>
> **一、已接入（游戏里能看到）**
>
> | # | 件 | 素材 | 落点 |
> |---|---|---|---|
> | 1 | 玩家生命外框／底槽／填充 | `hud_player_health_{frame,trough,fill}_v1` | `HeroHUD_Zhangfei.prefab` + 场景实例 + `HeroHUDSkin_Zhangfei`；填充改左→右单条 |
> | 2 | Boss 生命外框／底槽／填充 | `hud_boss_health_*_v1` | `BossHealthBar.prefab` 主条 693×76.6 |
> | 3 | Boss 状态行外框／底槽／填充 | `hud_boss_aux_*_v1` | 同行 693×36（架势；疾病／灼烧只换填充） |
> | 4 | 普通敌人短血槽外框／底槽／填充 | `hud_enemy_health_*_v1` | 全部非 Boss 敌人 prefab；实机 1.0×0.118 世界单位 |
> | 5 | 精英标识底板 | `hud_elite_badge_plate_v1` | `Enemy_2011/2013/2109`，按 TMP 文字宽度自适应 |
> | 6 | 经验球外环 | `hud_exp_orb_frame_v1`（SHA `b454f559…`） | `HudCard/LevelOrb/OrbFrame` 150×150，球体 70×86 |
> | 7 | 暂停键／防御键／主动技能槽外壳 0–1／饰品槽外壳 0–3 | 见 §2 | 2026-12-02 已接 |
>
> **二、已验收或有素材但未接入**
>
> - 头像外框候选（`_art_process/Authoring/combat_hud_transparent_v1/portrait_frame/`）：未验收，且右侧红色部分与动态充能冲突，未导入。
> - `portrait_fill_v1_derived`：位置错误，**禁止部署**。
> - 其余已验收件均已接入，无待接的孤立素材。
>
> **三、未制作（美术缺口）**
>
> | # | 件 | 现状 | 备注 |
> |---|---|---|---|
> | 1 | 主动技能槽内底 | 旧底面 + 技术遮罩 | 外壳是空环，里面还是旧图 |
> | 2 | 饰品槽内底 | 同上 | 同上 |
> | 3 | 经验球内底／液体 | 沿用旧 `hud_orb_disc` / `hud_orb_liquid` | 外环已换，球体缩到 70 |
> | 4 | Boss 头像框 | 无 | `BossHealthUI` **没有头像字段**，需先改代码 |
> | 5 | Boss 名牌／名字带 | 无 | 名字现在直接叠在主血条上 |
> | 6 | 玩家状态 1–3 | 无对象 | 设计盒 `H1–H3` |
> | 7 | 经验球角标 | 无对象 | 设计盒 `LB` |
> | 8 | 暗源条／火焰 | 无对象 | 设计盒 `S`；场景中无 `ShadowSourceBar` 组件 |
> | 9 | 装备奖励次数徽章 | 无对象 | 设计盒 `R` |
> | 10 | Boss 状态图标 1–3 | 无对象 | 设计盒 `BS1–BS3` |
> | 11 | 疾病／灼烧行外框 | 只有填充 | Boss 端共用状态行外框但无独立底槽；普通敌人端状态条仍是程序化方块 |
> | 12 | 技能／饰品内容图标 | — | 已在另一对话制作，不在本文件范围 |
>
> **四、要动代码才能落地的**
>
> - Boss 头像：`BossHealthUI` 加字段 + 布局（对应上表 #4）。
> - 普通敌人／精英状态条换美术：`EnemyHealthBar` 的疾病／灼烧条仍是 Quad Mesh，只有主血槽接了图。
>
> **五、已知遗留**
>
> - 玩家生命条高度仍沿用 66.4（外框按九宫格压到该高度，内开口 37.2）。
> - 经验球外环固定 150 px、球体固定 70；换分辨率时环／球不随布局等比（目前只针对 1080×1920）。


> **历史快照｜2026-11-30（已过时，以文首及 2026-12-03 更新为准）**：7 张已选款式裁片全部完成；暂停键、防御键已生成并**部署进工程**；头像外框已生成、**待目视验收**；内部填充物生成**连续 5 次 503**（含 E1 单变量实验），已改用**派生版**；经验球、两个技能槽、饰品槽、暗源火焰均未动。
>
> 本文是给下一个对话的接手入口。分件表、11 组提示词、验收口径、已知问题对照在
> `plan/combat-hud-transparent-split-generation-plan-20261130.md`（下称「方案」）。

---

## 0. 先读这些（按顺序）

| 用途 | 文档 |
|---|---|
| 本交接 | `plan/combat-hud-transparent-assets-handoff-20261130.md` |
| 款式选定与裁切口径 | `plan/combat-hud-approved-crops-and-layer-generation-handoff.md` |
| 分件表 / 参数 / 提示词 / 验收 / §11 已知问题对照 | `plan/combat-hud-transparent-split-generation-plan-20261130.md` |
| 画风权威（HUD 画风高于旧参考） | `design/art-style-guide.md` |
| 美术制作工作流入口（S0–S5；主体是角色向，HUD 沿用其中的报批/验收纪律） | `memory/art-production-workflow-entry.md` |
| 生图接口规则（多后端、max+input_fidelity=502、探针） | `skill/gpt-image-generation.md` |
| 会话图片体积纪律（128 MB、422 敏感） | `skill/session-image-payload-discipline.md` |
| 已知 bug 清单 | `memory/known-issues.md` |
| 用户交互偏好（先分析、生图报批、不自动重试） | `memory/user-preference.md` |

---

## 1. 授权边界

- 只做战斗 HUD 透明素材：裁切 → 生成/派生 → 导入 → 接线。
- **生成前必须报批提示词与参数**；失败**不自动重试**；产物只写盘、**不把图读进对话**。
- 不改战斗数值、不改其它 UI、不删旧素材（保留回滚）。
- Unity 侧改动前先看 Editor 是否在 Play Mode（本轮的场景改动都是 Edit Mode 下做的）。

---

## 2. 已完成

### 2.1 裁片（7 张，已核验）

目录：`_art_process/Authoring/combat_hud_approved_crops_v1/`

| 文件 | 尺寸 |
|---|---|
| `crop01_active_skill_action_reference.png` | 648×584 |
| `crop02_accessory_slot_reference.png` | 428×427 |
| `crop03_pause_button_reference.png` | 395×379 |
| `crop04_defense_button_reference.png` | 387×406 |
| `crop05_ultimate_portrait_reference.png` | 448×467 |
| `crop06_experience_orb_reference.png` | 450×465 |
| `crop07_shadow_source_flame_reference.png` | 252×326（RGBA） |

附 `crops.manifest.json`、`crops_contact_sheet.png`、`crop07_flame_check_{light,dark}.png`。
逐张核验：像素与源图一致、四边外圈 2 px 全为背景、火焰低 alpha（1–8）3332 个未丢。

### 2.2 生成件（3 件）

| 件 | 结果 | 尺寸 | 位置 |
|---|---|---|---|
| 暂停键（整体） | 200，109.3 s | 1024² | `_art_process/Authoring/combat_hud_transparent_v1/pause_button/combat_hud_pause_button_v1.png` |
| 防御键（整体） | 200，60.4 s | 1024² | `…/defense_button/combat_hud_defense_button_v1.png` |
| 头像外框（含侧弧） | 200，44.0 s | 1024² | `…/portrait_frame/combat_hud_portrait_frame_v1.png` |

初检数据见 `…/_check/batch1_check.json`、`batch2_check.json`、`*_check.png`。

- 防御键：轮廓 IoU 0.987、宽高比差 4.5%、ΔE 10.5（边界通过，已验收）。
- 暂停键：透明干净、连通域 1，但**烘入的两条纯白矩形比参考大 16%**（106×357 / 100×357，填充率 0.99/1.00），人眼读作「白板」；未修，用户先验收了整件。
- 头像外框：透明干净、连通域 1、中央开口保留、宽高比差 0.48%；**尚未目视验收**。

### 2.3 派生件（1 件）

内部填充物：生成 4 次 + E1 1 次全部 503（见 §4），改从**已验收外框的开口**派生：

- 开口 bbox `(123,97)–(853,797)`（731×701），内缩 3 px + 1.2 px 羽化；
- 渐变取自**大招侧弧**暖金（中位 `(196,139,85)`，p80 `(223,175,105)`，p95 `(246,214,157)`），顶 `(140,88,50)` → 底 `(232,180,110)`；
- 产物：`…/portrait_fill/combat_hud_portrait_fill_v1_derived.png`（1024²）、`…_derived_390x390.png`（130 目标 3×）；
- 叠合预览：`…/_check/portrait_fill_derived_check.png`（0% / 50% / 满）、参数记录 `…/_check/portrait_fill_derived.json`。
- **尚未目视验收**。

### 2.4 已部署（2 处）

| 目标 | 改动 | 现状 |
|---|---|---|
| `Assets/Scenes/Battle.scene / PauseButton` | Image sprite → `Assets/Sprites/UI/Combat/hud_pause_button_v1.png`（273×279） | 已保存 |
| 同上 / 子物体 `PauseIcon` | **GameObject 停用**（`m_IsActive=0`）、sprite 恢复 `hud_pause_icon.png`、`raycastTarget=false` | 已保存 |
| `Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab / HudCard/DefenseButton` | Image sprite → `Assets/Sprites/UI/Combat/hud_defend_button_v1.png`（480×480） | 已保存 |

Importer（两张新图一致）：Sprite / Single / PPU 100 / Center pivot / Point / 无压缩 / Max 2048 / AlphaIsTransparency。
旧图 `hud_pause_frame.png`、`hud_pause_icon.png`、`hud_defend_shield_pixel.png` **保留未删**，可回滚。

---

## 3. 本轮最重要的事故与修法

**暂停键中心出现 38×38 白色方块**。根因：UGUI 的 `Image` 在 `sprite == null` 时会画一个纯色矩形（白色）。上一轮为了隐藏旧符号把 `PauseIcon.sprite` 置空，于是变成白块。

- 规则：**隐藏某一层一律 `SetActive(false)`，禁止把 sprite 置空**。
- 已修：`PauseIcon` 恢复贴图 + 停用；磁盘回读 `m_IsActive=0`、`m_Sprite` 指回 `hud_pause_icon`、`m_RaycastTarget=0`。
- 用户复验尚未进行（改动在 Edit Mode 落盘，需要重进 Play 才能看到）。

---

## 4. 生成失败调查（503）

### 4.1 事实

- 填充件请求：**4 次普通提交 + 1 次 E1，全部 `HTTP 503 upstream_unavailable`，1.4–4.3 秒 fast-fail**（正常出图 44–110 s，说明没进生成阶段）。
- request id：`20261130060936726875383AeyMXAq5`、`2026113006114126037165600U4e1pp`、`20261130063018215271666lIJuueBw`、`20261130063638307825160keWzaF8D`、`2026113006385091613180TJ1Izhtk`。
- 同一时段、同一参考图（sha `d1ffb136…`）的「画外框」请求 **200**。

### 4.2 逐字段对比（外框成功 vs 填充失败）

`model` / `size` / `quality` / `background` / `output_format` / `n` / 参考图 sha256 **全部相同**，只有 `prompt` 不同；服务端回包 `param` 为空。

### 4.3 实验

| 实验 | 改动 | 结果 |
|---|---|---|
| E1 | 只去掉 `background=transparent`，其余不变 | **仍 503（1.42 s）** |

⇒ **参数假设被排除**；剩余变量只有 prompt 的请求内容（"画一块几乎无细节的纯色平板"）。
未做 E2（换朴素措辞）。判断：这类"空画面"请求上游画不出来，改措辞大概率无效，因此改走派生。

### 4.4 未做的实验（万一将来要追）

- E2：参数不变、prompt 换成极简描述；
- 换参考图（crop01）配同一 prompt。

---

## 5. 未完成

| 项 | 状态 | 说明 |
|---|---|---|
| 批次 3 经验球（外环 + 内底） | 未做 | 目标 43×53 太小，建议外环生成、内底派生 |
| 批次 4 主动技能槽（外壳 + 内槽） | 未做 | 外壳可生成；内槽建议派生（同填充物的道理） |
| 批次 5 饰品槽（外壳 + 内槽） | 未做 | **工程里没有显示它的 UI 对象**，只能先出图 |
| 批次 0 暗源火焰判定 | 数据已出 | 16/20/24/32/40 px 均为单连通域；半透明占比 45%→22%；16 px 只剩一个斑。判定待用户看图 |
| 头像外框 / 派生填充验收 | 待目视 | |
| 经验球/槽体的落地接线 | 未做 | 见 §6 |

---

## 6. 待拍板

1. 头像外框、派生填充是否验收。
2. 两个槽的「内槽内容」是否也改派生（省 2 次生成，且天然对位）。
3. 主动技能槽位宽高比：现 62×96（0.65）、参考件 1.11 —— 改槽位还是按 0.65 重排造型。
4. 经验球目标只有 43×53，是否接受重画粗轮廓 / 改尺寸。
5. 暗源火焰：直接缩现有 RGBA，还是按 §7.11 重画。
6. 饰品槽将来放在哪个界面（当前无落点）。
7. 是否把「Image 无 sprite = 纯色方块」写进 `memory/known-issues.md`（本轮未写）。

---

## 7. 工具与命令

| 脚本 | 用途 |
|---|---|
| `Tools/visual_brief/crop_combat_hud_approved_crops_20261130.py` | 7 张裁片（幂等，重算覆盖） |
| `Tools/visual_brief/hud_batch0_flame_scale_check.py` | 火焰缩小辨识 + 对照图 |
| `Tools/visual_brief/submit_combat_hud_transparent_batch2.py` | 批次 2 提交；支持 `--only frame|fill`、`--no-background`（E1）、`--tag e1` |
| `Tools/visual_brief/check_combat_hud_transparent_batch1.py` / `batch2.py` | 初检（透明/连通域/宽高比/ΔE/缩小辨识/叠合预览） |

用法：`python … --dry-run` 看请求；`--approve` 才真正提交（一次一提交，不自动重试）。
提示词真源：`Tools/visual_brief/prompts/combat_hud_*.{txt,cn.txt,negative.txt}`。
审计原图与 request/response/status：`C:/Users/Administrator/Pictures/gptGen/combat_hud_transparent_v1/<job>/`。

---

## 8. 复用坑清单

1. **`Image` 无 sprite 会渲染成纯色矩形** → 隐藏用 `SetActive(false)`。
2. **"平白矩形"能骗过机器验收** → 加"单色矩形检测 + 符号相对比例"（方案 §8 第 8、9 条）。
3. **生成件留白比概念板大**（81% vs 94%）→ 落地按主体 bbox 归一化。
4. **成对件必须按 bbox 对位**；被外壳包住的层最好直接派生开口，别生成。
5. **503/504 是上游故障**：fast-fail（<5 s）就是没进生成；不改词、不连发，等 ≥10 分钟。
6. **多后端**：`color_type=2` 说明是 B 后端（不执行透明），拿到就等，别连发。
7. **提交前跑零成本 `GET /v1/models`**。
8. **会话体积**：128 MB 上限；截图/大图只写盘，不进对话（本轮 7 张 1080×2160 截图全部只落盘）。
9. **Play Mode 下不要改场景/prefab**，改动不会落盘。

---

## 9. 文件索引

```
裁片          H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_approved_crops_v1\
生成/派生     H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\
初检          H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\_check\
工程内精灵    H:\Project\threeKingdomSlayer\threeKingdomSlayer\Assets\Sprites\UI\Combat\hud_pause_button_v1.png
              H:\Project\threeKingdomSlayer\threeKingdomSlayer\Assets\Sprites\UI\Combat\hud_defend_button_v1.png
脚本          H:\Project\threeKingdomSlayer\threeKingdomSlayer\Tools\visual_brief\
审计          C:\Users\Administrator\Pictures\gptGen\combat_hud_transparent_v1\
```

---

## 10. 工作区状态（本次改动，未提交）

- 修改：`Assets/Scenes/Battle.scene`（暂停键换图 + PauseIcon 停用）、`Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab`（防御键换图）
- 新增：`Assets/Sprites/UI/Combat/hud_pause_button_v1.png` + `.meta`、`hud_defend_button_v1.png` + `.meta`
- 新增：`Tools/visual_brief/` 下 6 个脚本 + 12 个提示词文件（4 个 prompt base × txt/cn.txt/negative.txt）
- 新增知识文档：本交接、`plan/combat-hud-transparent-split-generation-plan-20261130.md`
- `_art_process/`、`Library/Locus/tmp/` 为本地产物，不进版本库

---

## 11. 开场语（复制到新对话）

```text
这是战斗 HUD 透明件线的接手。先读这三份：
- Locus/knowledge/plan/combat-hud-transparent-assets-handoff-20261130.md（本交接）
- Locus/knowledge/plan/combat-hud-transparent-split-generation-plan-20261130.md（分件表/提示词/验收/§11 已知问题）
- Locus/knowledge/plan/combat-hud-approved-crops-and-layer-generation-handoff.md（款式选定）

现状：7 张裁片完成；暂停键、防御键已生成并部署（含 PauseIcon 停用修复）；头像外框已生成待验收；
内部填充物生成连挂 5 次 503（含 E1），已改派生版待验收；经验球、两个技能槽、饰品槽、暗源火焰未做。

规矩：生成前先把中英正负提示词与参数给我批准；失败不自动重试；截图/大图只写盘不进对话；
隐藏 UI 层用 SetActive(false)，禁止把 Image.sprite 置空（会渲染成白色方块）。

下一步问我要做哪一件：批次 3（经验球）、内槽内容改派生、还是先验收外框与填充。
```
