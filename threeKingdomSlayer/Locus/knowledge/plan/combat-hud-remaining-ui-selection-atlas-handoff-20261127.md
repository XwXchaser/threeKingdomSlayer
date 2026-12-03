---
id: kd_f853faf0-b830-4183-8b5c-3fbfd326bded
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 静态 UI 功能组图｜生成方案与旧产物审计

> **最新交接入口**：用户要求先整理已选款式，交由其他对话裁切参考，再准备拆分生成。已选位置、原图绝对路径／哈希、参考裁片与生产图层的区别，统一见 `plan/combat-hud-approved-crops-and-layer-generation-handoff.md`。本次只更新文档，没有裁切或调用生图；后续执行以用户在对应对话中的明确授权为准。下文此前的“不裁切／不抠图”是截至当时的已做／授权状态，不表示本次已产出裁片。

> **用户决策｜2026-11-28**：① V1 边框不采纳；② 此前所有独立 HUD 素材与候选组图均抛弃；③ 重新设计全部 HUD 静态标记，不再按“先做全套通用底框／边框、再往里放内容”拆分，而按功能模块生成完整静态 UI，例如主动技能 UI 将其底／承托和边框作为一个功能单元一起设计。旧生成文件只留审计，不删除、不覆盖、不作为参考。
>
> **当前唯一画风／布局权威**：用户确认的 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536 RGB，不透明，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。此前 G1、G2–G4、G5 与四家族组图原则上弃用；**最新单项例外**为用户指定四家族组图下排左数第三个火焰作为暗源图标，其他候选仍按旧决定处理。
>
> **生成策略判断**：一张总览图可以展示全部模块的大致关系，但当前尚未验证超大画幅及可分件质量。常用画幅下，组件数量多、形状跨度大、还有候选方案时，单画布会稀释每件像素预算；故建议按功能模块分批，每批内部仍组图比较，并以同一权威概念图与同一风格描述贯穿各批。


## 0.1 重新生成的有效原则（覆盖本文旧参考和旧 prompt）

1. **权威图优先**：以用户确认的 HUD 概念图为所有功能组的主参考。不得用 V1 资产、失败候选、旧 HUD Sprite 或纯色色板替代它。
2. **旧输出归档及暗源单项例外**：G1、G2–G4、G5 v1 与四家族 `remaining_ui_selection_board_v1` 原则上弃用，不删除原图与请求日志；用户后来选定四家族图下排左数第三个火焰为暗源图标，唯此项作为当前选款，不代表整图其他项目通过。
3. **按功能构成资产**：不再制作一套适用于所有功能的独立通用边框。每个功能模块根据概念图决定其必要构件：底／承托、边框、固定标记可在同一功能设计中共同生成；动态文字、数字、头像、技能／物品内容、冷却和进度按实际功能保持可替换。
4. **批次数量按像素预算决定，不由模块清单直接换算**：一张 overview 可以表达全局关系，但生产候选图要保证每个完整功能模块可读；全部内容一次塞入并同时比较多个方向会稀释单件像素。按目标显示尺寸和候选数核算后，可把相近模块合为同一 API 调用，也可把尺寸冲突模块拆为关联子批。F1–F7 只是功能盘点，不承诺七次请求或一次总请求。
5. **统一跨批画风**：每批都重复引用同一张专属 HUD 权威图、同一套材质／光影描述和验收对照；不能因为分批就换成不同参考或重新解释画风。批间可制作一张非生产的并排对照审阅板，检查趋同，不把审阅板当资产。


## 1. 范围与执行边界（2026-11-28）

> **当前对话边界更新｜2026-11-28**：用户收到饰品内容图第一批（6件）返图后明确反馈**内容不认可**。返图与提示词／请求记录仅留审计、不作通过素材或后续造型参考；饰品内容图移交另一对话负责。本对话只继续战斗 HUD 外壳、槽位、控件、布局与信息层级，不继续饰品物件图标制作。
>
> B01 右侧技能动作图标方向与 B05 左侧槽体设计是独立验收的 HUD 成果，仍有效；B05 原功能身份仍是饰品展示槽。B02 文档规格版防御／暂停组图中，用户已选择上排左侧暂停和下排左侧防御作为对应组件款式；原图不裁切、不抠图、不导入。

本线重做覆盖当前战斗 HUD 的静态 UI 功能与标记，包括此前四家族、原 V1 框体所服务的功能，以及暂停／防御等控制标记。用户要求按功能模块而非“纯边框全集”组织；具体状态和 Buff 清单、是否包含具体技能／饰品身份插图、件数、组图尺寸与候选数量仍需核实后列出，不能凭概念示例增删玩法或扩大到未讨论的页面。以下分组和画布示例尚未批准执行。

**交接指路**：本文件 §3 的 F1–F7 是功能盘点，不表示生产批次已冻结；逐批路线见 §3.2，已生成 / 历史提示词与当前审阅状态见各批执行记录，新增装备内容图标准备度见 §10。更早的 `combat-hud-full-plan-and-p0-art-handoff-20261126.md` §5 是旧功能清单，只可查功能职责；按旧方案制作通用边框已被用户否决。

**分层是功能需要，不是把模块割裂**：例如技能槽在同一功能批次中共同构思底／承托、外边缘和可能的固定标识，并检查组装效果；是否作为一张完整静态图，或为动态变化再分为可叠层，按实际目标决定。技能内容图、冷却、数字、血量/经验填充等保持可替换；疾病／灼烧图标不自动替换现有程序条。

旧四家族 `1536×1024`／每家族两候选的版面和“一律无框”等要求只在 §4 及其子节保留为历史记录，**不作为本轮自动执行规格**。除非用户单独授权，不调用生成服务、不切片、不导入 Unity、不改工程或存档。

## 2. 画风和参考职责

### 2.1 当前权威层级与风格来源

- **当前 HUD 首要权威**：用户确认的 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`（1024×1536 RGB，不透明，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`）。该图决定当前战斗 HUD 的布局与 UI 画风；具体示例图标和文字仍不自动定稿。
- **弃用的旧 HUD 生成产物及单项例外**：用户于 2026-11-28 决定 G1 圆环、G2–G4 六框体、G5 v1 与四家族 `remaining_ui_selection_board_v1` 弃用，只留审计。用户之后从四家族图选择下排左数第三个火焰作为暗源图标；仅此项获选，尚未裁切或导入，其他旧候选依原决定处理。
- **生产单元改为功能模块**：一个功能模块中共同设计其必要的底／承托与边框关系；例如主动技能 UI 应作为槽位模块评估“槽底 + 边框”，不是先做覆盖所有功能的通用底框图集。动态图标、数值、冷却／进度填充与文字仍须按数据需求分层，不自动烘入。
- **批次策略**：一张总图只能作为概览，能否按更大画幅得到可用分件尚未验证；若需要清楚候选与可用像素，不应强行一张塞进所有模块。建议按玩家操作、资源、装备／奖励、生命／Boss 信息、战斗状态等功能分批；具体分组、内容数量与像素格待组图方案核定。
- **暗源图标（用户已选）**：用户明确选择旧四类组图中**下排从左数第三个红橙色火焰**作为暗源图标；旧请求虽然把该项叫灼烧候选，但现用途以用户指定为准。暗源数值、进度条和消费效果的设计仍不能从静态图直接推断。疾病／灼烧的显示形式另议。


### 2.2 实际失败请求的参考图（历史记录；不可复用为下次方案）

> 本节图 1、图 2 是生成 `remaining_ui_selection_board_v1` 时真实上传的参考；图 3、图 4 是当时讨论过但未上传的可选参考。以下均为历史，不是未来输入建议。色板 + 宝箱占位图未能锁住画风；未来应以用户确认的专属 HUD 概念图为首要参考，所有旧 V1 产物（包括六框体）均不作辅助样本，并重新审批完整输入与提示词。

**Image 1：纯色色板（本次实际上传；只提供颜色）**

- `H:/Project/threeKingdomSlayer/threeKingdomSlayer/Library/Locus/tmp/hud_crops/hud_frame_style_color_swatch_v2.png`
- 768×128 RGB，680 bytes；SHA-256 `642a7d3418db2a8516fab07eec1385a1f1ccb75792c201b89601d8a88b2e5f69`。
- 只含近墨黑、铁黑、深旧铜、旧铜、暖金、淡暖金的纯色色块；没有笔触、金属纹理、边缘高光或图标绘制方式。实际结果证实它不能锁定画风；**不得再次把它单独当作风格主参考**。未来如补充上传，只能辅助色彩关系。

**Image 2：装备宝箱占位图（本次实际上传；只提供语义）**

- `H:/Project/threeKingdomSlayer/threeKingdomSlayer/Assets/Sprites/EquipmentChest_placeholder.png`
- 48×48 RGBA，332 bytes；SHA-256 `bf1bcc14737029f4676adf3780c450a6f7166b779523b2299c83c07b1130d1e3`。
- 只提示“这件提示与装备奖励宝箱／收取物相关”，不得继承其 48px 旧像素风格、构图尺寸或精确轮廓。它没有补足第一批金属／墨刷材质参考。

**Image 3：现有疾病图标（审计参照，默认不上传）**

- `H:/Project/threeKingdomSlayer/threeKingdomSlayer/Assets/Sprites/31Reward/icon/icon_31_disease.png`
- 100×100 RGBA，8,741 bytes；SHA-256 `5b2366f4e94f34d977770a7472fd0725f9b3658dec51f23d2a4a9af702eede37`。
- 拟只提示“疾病／持续异常”状态，不能复制旧图里的剑形和旧笔触。该图本身是一把剑＋紫色异常效果，**容易把模型带回剑或技能图标的剪影**；因此默认不作为 Image API 输入。若用户明确要求把它作为语义对照，须先展示并审批上传；否则疾病候选依文字定义，不再称它是生成参考。

**Image 4：暗源紫色语义裁片（可选，默认不上传）**

- `H:/Project/threeKingdomSlayer/threeKingdomSlayer/Library/Locus/tmp/hud_crops/g5_shadow_semantic_reference_crop_v1.png`
- 88×88 RGB，17,306 bytes；SHA-256 `e34dc32af461282f32b1bad8f5b7f57e08892a1eb7b23e8a24ed325d6b2add62`。源是通过整体画风反馈的概念图在 `(16,1035)-(104,1123)` 的暗源／紫火焰示意局部，裁切避开了旁边 `240` 数字。
- 此图未获批为真实《影之刃零》暗源外形权威。**默认不上传**；本批只将暗紫作为文字候选，不宣称原作或用户已确定该形色。若用户明确批准“只取紫色／资源语义、不继承火焰轮廓”，则将其追加为实际第三张输入，并更新中英文 prompt、输入编号、数量和审批。

**Image 5 不存在／不准备**：灼烧状态没有经批准的旧图标语义参考，也不上传火龙／火焰技能图；通过文字的“异常燃烧小状态符号”做候选。代码色值只作讨论用颜色 cue。

- 本次实际上传 **2 张**：上述纯色色板 + 宝箱语义参考，原始文件合计 1,012 bytes；疾病剑形旧图与暗源紫色裁片都没有上传。该参考搭配的结果是画风不统一，不得按原样重用。
- G5 v1、G1 圆环、六框体整张 Atlas、带编号 review sheet **均未作为本次图像输入**。注意：这是历史输入事实，不是建议下次继续避开真实 style authority。

## 3. 按功能模块分批的组图方案（建议稿，待冻结范围）

> **方案性质**：以下七组是按功能盘点的初步建议，不等于七张图或七次请求。先核对实际内容、目标显示尺寸、每项构件和候选数量，再决定哪些相关功能可同板、哪些需拆批。权威 HUD 概念图是布局／画风主参考；本方案不是生图授权。

| 建议功能批次 | 同组完整功能视觉模块 | 保持动态／可替换的层 |
|---|---|---|
| F1 主动技能 | **影之武装槽模块 ×2**：每个槽的槽底／承托、边缘与整体效果一起设计。首批优先评估，用来落实“技能 UI 底＋边框”按功能成组。 | 技能身份图、冷却数字／遮罩、按压态及暗源反馈可替换。|
| F2 防御与暂停 | 防御控制模块（承托＋边缘＋盾牌主体）与暂停控制模块（承托＋边缘＋暂停符号）；依预算决定同批或关联子批。 | 输入行为、长按／点击状态及禁用由真实工程规则驱动。|
| F3 玩家头像与成长 | 玩家头像／大招组合模块；经验球／升级入口模块，分别设计但可在一批比较。 | 肖像、进度、次数和文字。|
| F4 装备与奖励 | 饰品槽模块；装备待选入口模块（奖励识别主体＋必要承托／计数区）。 | 饰品／装备身份图、品质、奖励数量。|
| F5 玩家生命与资源 | 玩家生命槽完整模块；暗源标记及必要承托／边缘。长条与小型标记可按比例拆子批。 | 生命填充和最大／当前文字；暗源数字／进度。|
| F6 Boss 信息 | Boss 头像承托／边缘与 Boss 血槽整体信息模块，按头像／长条像素比例分配。 | 肖像、名字、血量／Poise 填充和数值。|
| F7 普通敌人与状态 | 普通敌人血条及需重做的 Buff／状态标记，按世界空间目标尺寸组织。疾病／灼烧和其它标记须先盘点实际清单。 | 状态层数、时长、数值及程序填充不烘焙；疾病／灼烧是否以图标呈现仍待确认。|

F1–F7 是**功能清点**，不是固定 7 次调用。同一功能组中可比较多个关联完整组件；若长条与小标记等像素需求冲突，可拆成保持设计关系的子批。不得从 HUD 图的示例数量推断新增状态或玩法。

### 全部一次生成的评估

一次生成全部在**空间上可能可排版**，但需把“单张模块图集”与“清晰度已经得到保证”分开判断。举例：沿用 `1536×1024`，四个圆形／方形区各分配约 `384×384`，两条生命／Boss 长条各分配约 `1536×200`，即可粗略容纳六个只各出现一次的完整模块，剩余高度约 224 px 供留白。此是布局估算，不是用户已选清单，也未包含两候选、长条纹饰安全区、敌人小标记或每个功能模块的组装预览；插入这些元素会重新挤压像素预算。

若再为同一模块放多个方案与底／边构件视图，区域数会迅速增加。以预算示例说明：12 个模块、每模块两候选、每方案展示组合、底和边共 72 区，按 8×9 均分约 `192×114 px`／区。相较单方案按自然比例摆放，候选板更可能让精细边缘和标记缩小。这是面积预算风险，不代表接口一定无法生成；生成模型的格位遵从、透明边缘、材质一致性与最终目标尺寸清晰度都尚未实测。

**建议结论**：若用户只要每功能一件的总图，先可规划一张按自然比例分层的整体功能 Atlas 候选；若还要看方案选择与完整组件关系，建议按 F1–F7 功能组做候选板，同组内容可以合批，尺寸冲突可拆成相关子批。功能清单行数不是 API 调用次数，合批／拆批由真实像素预算与验收结果决定；不额外生成只复述权威 HUD 风格的 overview。

旧响应式布局交接的灰盒尺寸仅用于比较：在 `1080×2160`、Canvas scale `1.125` 时，玩家血条历史目标约 `728×66 screen px`、Boss 血条约 `693×59 screen px`。这些不是新贴图规格。若某条仅分配 `192 px` 源图宽度，接近旧灰盒长度需放大约 `3.6–3.8×`，边缘有清晰度风险。最终需要按实际内容、滤波／压缩与目标设备验收；当前尚未核实更大画布的接口支持。

## 3.1 早期首批组板估算（已由 §3.2–§3.3 的新提案覆盖）

> **历史估算，不是现行版式或 prompt**：早先曾按两种方案 × 每方案三个视图，估算 `1536×1024` 上 3×2 的 `512×512` 格位；当时还把中心内容和透明沟作为组板前提。这个估算未批准，也未执行。当前首批改为不透明设计审阅板、左右两种完整主动技能槽方案，主视图及简化构件关系示意按 §3.3 排版；不再要求旧版六格布局、透明输出或空心通用环。

## 3.2 逐批路线（2026-11-28 提案；头像与经验球选择已按最新反馈更新）

> 目的：记录逐批路线、已选组件款式、尚待用户审图的生成结果与新内容图标准备度。B01 技能图形、B05 饰品槽，以及头像／大招与经验球各自选定的左侧组件款式方向均已获用户确认；经验球液体效果待后续讨论。B02 防御／暂停文档规格版已选各自左侧款式。选中款式仅指功能组件的外观方向，不把比较板当作生产素材。本表不授权收费生图或工程部署。

| 顺序 | 功能模块 | 候选 / 组板提案 | 画布预算提案 | 状态与前置 |
|---|---|---|---|---|
| B01 | 影之武装主动技能槽模块 ×2 | 同一母版功能的 2 种造型候选；每个候选主视图为完整组合槽，使用相同临时图形示意可替换内容；另附小型构件关系示意，评估承托、外缘、内承载面的整体关系。 | `1536×1024`，左右两列，每列约 `768×1024`；主视图约 480–520 px，构件关系图较小，仅供设计审阅。 | **已生成 v1b；用户选定返图右侧图形作技能图标方向。** 本轮不切图；本板不作生产 Sprite。
| B02 | 防御键 + 暂停控制 | 使用文档规格版 `b02_defense_pause_controls_v2_docspec.raw.png`，用户选择上排左侧暂停、下排左侧防御作为各自组件款式。 | `1024×1024` RGB 不透明比较板。 | **两种功能均已选左侧款式。** 原图未切片／抠图／导入；不等于生产 Sprite。|
| — | 头像／大招组件款式 | 已选头像比较图左侧作为局部外形方向。 | `1024×1024` RGB 比较板，仅定位造型。 | 整张图不通过为头像框与经验球组合；不裁切、不抠图、不导入。 |
| — | 经验球组件款式 | 已选经验球比较图左侧作为外壳／承托／角标方向。 | `1024×1024` RGB 比较板，仅定位造型。 | 球内液面待讨论；不裁切、不抠图、不导入。 |
| B05 | 饰品展示槽 | 2 款同功能槽位；画一个代表母版即可，实际按当前开放槽数复用，不把物件身份、品质或等级固定在槽中。 | `1024×1024`，左右候选区；单槽约 420–480 px。 | **已生成 v1；用户选定返图左侧槽位方向。** 仅记录方向选择；不切图、不据审阅板宣称生产素材完成。|
| B06 | 装备奖励待选次数入口 | 2 款同语义的奖励入口整体构图；数字角标为可替换层。 | `1024×1024`，左右候选区；单件约 420–480 px。 | **暂缓提示词定稿**：概念图中的宝箱只是例子，当前材料未确认最终应读作宝箱、装备令牌还是其他奖励标识；不得沿用旧宝箱像素图或已弃用候选。|
| B07 | 玩家生命槽 | 按轻装饰条重新设计完整模块，审阅图包含外壳、暗色底槽与红色填充示意，不再只出空框。 | 首批与 Boss 生命条拟同一张横向 `1536×1024` 审阅板，上下各一条；非生产尺寸。 | **完整双语审阅稿待用户批准**，见 `plan/combat-hud-light-decorated-health-bars-generation-review.md`；九宫格／拉伸方式后续实测。|
| B08 | 暗源资源模块 | 用户选定四类组图**下排从左数第三个红橙色火焰**作为暗源图标；原图旧请求曾将该位置列为灼烧候选，现用途以用户选择为准。 | `_art_process/Authoring/combat_hud_p0/remaining_ui_selection_board_v1/remaining_ui_selection_board_v1.raw.png`。 | **该单个图形已被用户指定为暗源图标**；不等于整张组图通过，尚未裁切、导入或接线。暗源条和数值另议。|
| B09 | Boss 信息 | 首批仅与玩家生命条同板重做 Boss 生命条完整模块；架势、状态和头像承托不在首张板，保持后续独立范围。 | 首批拟横向 `1536×1024`，一张板上玩家／Boss 各一条。 | **审阅稿待批准**，见 `plan/combat-hud-light-decorated-health-bars-generation-review.md`；多 Boss、头像数据和架势／状态关系仍待核实。|
| B10 | 普通敌人世界空间血条 | 2 款横条候选；主图按实际世界空间显示比例设计，而不是套用屏幕 HUD 尺寸。 | `1536×1024`，两款上下排，长条每款最多占完整宽度的一部分；实际有效像素需结合游戏截帧和最远 / 最近镜头测试决定。 | **待核实实机尺寸**：`EnemyHealthBar.cs` 字段默认 `barWidth=2`、`barHeight=0.2` 世界单位，实际实例可覆盖；既有记忆曾记录验收宽度 `1.0`，不能把默认值当作实机值。本轮没有当前屏显像素证据；先取当前战斗 Game 视图，确认表现与程序化填充的关系后再确定贴图规格。|
| B11 | 普通敌人状态 / Buff 标记 | 按同一实际状态逐件做 2 种剪影候选；只对已确认要视觉重做且需要静态图的标记出板。 | 若图标目标一致，可 `1024×1024` 同板；尺寸不同则小图另拆，不能把小世界空间标记塞进长条板。 | **待清点**：当前敌人条有疾病 / 灼烧进度条和叠层数字；独立显示的加攻标记取自现有连击图标。冻结状态虽登记在状态系统，是否要在 HUD 显示尚未确认。不能自动把这些进度条改成新图标，也不能扩大到未确认状态。|
| B12 | 玩家护盾 / 临时增益等 P1 静态标记 | 先核实当前运行时已有对象和实际状态清单，再决定所需视觉设计；不生成整张角色面板 / 奖励面板。 | 尺寸和板数由已确认标记的实际屏显尺寸决定，不能预先承诺一个固定 Atlas。 | 作为 P0 核心模块之后的补充批；代码中已见连击加攻标记、`ElementalBuffHUD` 的冰系破冰预备图标，实际场景及显示时机仍须核实。完整 QTE、教学、对话、角色详情与波末换装面板不自动纳入。|

### 暗源图标选定：四类组图下排第三个火焰

- **用户指定的暗源图标**：`_art_process/Authoring/combat_hud_p0/remaining_ui_selection_board_v1/remaining_ui_selection_board_v1.raw.png` 的**下排从左数第三个**，即下排两个紫色图标右边、红色裂纹碎片左边的红橙色火焰。用户明确要求将此火焰作为暗源图标，已选定该单个图形，不是整张组图通过。
- **原用途与新用途**：当年请求把此位置标为灼烧候选 `B-A`，但那仅是历史生成命名；用户最新指定它用于**暗源图标**，不得继续把它作为已选的灼烧图标。其他旧候选与独立紫色圆珠原状态不变。
- 源图为 1536×1024 RGBA，SHA-256 `ab66c1deef4fe0a9397d32c0ea22fd529a10a3bd65249d76c1298929e57a7ff8`。本次只记录选择，未裁切／抠图、导入 Unity 或接线；是否及如何处理原图需另行授权。
- 暗源目前代码显示当前值／最大值及进度；此选择只确定**图标**，不自动确定暗源条、动态效果、位置或机制。

### 批次合并 / 拆分规则与全套终点

- 防御／暂停及圆形、近方控件按相近像素预算组织；横向生命、Boss 状态和普通敌人血条必须按自然长宽比审阅，不与小图标挤在同一格。
- 画布采用接口文档列出的标准候选规格 `1024×1024`、`1536×1024`；超大自定义画布不作为当前前提。具体请求时仍须以当前路由是否接受、实际返回尺寸为准。所有候选默认是视觉审阅板，背景可用普通设计板底色；不请求透明、不切片。若将某个方向选为生产目标，再独立准备透明资产 / 分层图请求并重新批准。
- 统一参考：新设计候选以专属 HUD 概念图 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png` 作视觉／布局主参考，不把图中示例当成玩法定稿。旧候选默认不复用，**用户明确从四类旧组图选定的下排第三个火焰仅作为暗源图标的例外**，不代表整板其他图形通过。是否将选中候选用作后续图像输入，须连同职责、提示词和参数另行呈批。
- 在每批前另核对候选数量、目标尺寸与模型支持；本表的“两款”是美术方向比较提案，不表示必须每功能付费生成两款。用户可逐批改为单方向，或先暂停。拒绝后不自动重试、改画幅、换模型或顺延生成其他批次。
- 历史批次表曾粗估 13 张设计候选板；由于头像／大招与经验球现已转为左侧组件款式选择、液面待议，且进度条外观进入讨论，该数量估算**不再代表当前批次规划或执行数量**。透明生产素材及可能的重新审阅另计，不预估实际费用。
- 各模块的交付路径：先审阅完整模块候选并获得方向选择；再依据选中方向确定动态层与静态承托的分界、拟用图像参考和透明生产稿；生产图需检查 Alpha、边缘、留白与实际目标尺寸，组合不同内容验证；最后另行获准后才切图 / 导入 Unity 并在目标场景核对布局、叠层和输入。候选板无法保证像素精准拆件，分层若对不齐需要重新商定制作方式，不承诺一次生成直接可用。
- B01、B05 已有返图并已收到用户验收方向：B01 右侧动作图标作技能方向；B05 左侧槽主方案作饰品槽方向。两张返图不抠图或裁切。
- B02 文档规格版 `_art_process/Authoring/combat_hud_p0/b02_defense_pause_controls/b02_defense_pause_controls_v2_docspec.raw.png`：用户选定**上排左侧暂停**与**下排左侧防御**作为对应组件款式。选款不等于图片已裁切、抠图或导入。
- 已有方向选择但尚非生产素材：头像／大招组件左侧款式、经验球外壳／承托／角标左侧款式。液面未定。详情见 `plan/combat-hud-portrait-experience-style-selection-handoff-20261128.md`。
- 生命值等条：用户选择**轻装饰条**，要求重新生成完整功能模块，不能只生成外框。最初六框图的两条仅为玩家生命外框和 Boss 生命外框；首批拟将对应两条设计成含底槽与填充示意的完整模块。Boss 架势、普通敌人条、暗源条和疾病／灼烧条是后续相关范围，不擅自挤进首张板。完整中英文正负词、唯一参考职责、参数和验收点见 `plan/combat-hud-light-decorated-health-bars-generation-review.md`；等待用户明确批准后才可生成。
- 用户原目标为玩家生命从左到右填充，而当前 `HeroHUD.SetHealth` 是双半条向中心收缩；首批只审阅目标外观，不改变现有代码，实际分层和行为差异在后续实施前处理。历史六框长条已弃用，不作本批参考。
- **饰品内容图分工更新｜2026-11-28**：accessory icon batch B1（6 件）返图内容未获用户认可。完整返图 `_art_process/Authoring/accessory_icons_b1/accessory_icons_b1_v1.raw.png`、prompt、request／response／result 保留在 `_art_process/Authoring/accessory_icons_b1/`，**仅作审计**；不作为通过素材、风格母本、物件身份定稿或后续提示词／图像参考。饰品 Icon 后续由用户另一对话负责；本 HUD 对话不继续饰品图的造型、prompt、生图、处理或接线。
- **本 HUD 对话继续范围**：专注战斗 HUD 本身的功能组件、按钮／槽体、布局和信息层级。头像／大招与经验球的左侧组件款式方向已选定，经验球液面待讨论；暂停／防御各选左侧款式。**暗源图标已选四类组图下排左数第三个红橙色火焰**；生命值等条重新生成完整模块的方案待审批。

## 3.3 B01 影之武装技能槽模块（已生成；提示词仅作历史留档）

> B01 已按旧版§3.3提示词生成v1b。用户现在验收该返图右侧动作图标方向。原始提案和实际执行提示词如下，仅供审计，勿重发；用户本轮明确不做抠图或裁切。

### 输入与参数提案

| 项目 | B01 提案 |
|---|---|
| 唯一参考输入 | `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536 RGB。每次调用只上传这张图；不先裁参考、不上传旧边框或旧生成图。 |
| 参考职责 | 只从图中左下的两个影之武装按钮读取“武装可操作槽在 HUD 中的形态比例与视觉层级”，并从整图读取墨笔 / 厚重金属 / 暖色边缘和高细节三国战场 UI 的整体材质语言。只作风格与功能位置参照，不复制具体形状或任何技能内容。 |
| 方式 / 模型 | 单图编辑：`POST /v1/images/edits`，当前 Skill 记录的默认 `gpt-image-2.6-sunburst`。使用前仍须核实当时的模型访问与路由；本轮未探测或调用。 |
| 画布 / 数量 | `1536×1024` 横向设计比较板，`n=1`。左右各一个候选区，每区约 `768×1024`，目标主槽直径约 480–520 px；这是提案，不保证模型严格遵从分区或回传尺寸。 |
| 质量 / 保真 | `quality=max`、单参考编辑 `input_fidelity=high`；二者职责不同。 |
| 背景 / 输出 | 普通不透明审阅板，不要求透明；`output_format=png`，不传 `background=transparent`。图不是生产 Sprite，背景不参与 Unity 资产。 |
| 目标 / 边界 | 比较完整主动技能槽模块的两种造型及构件关系；不切图、不部署、不修改 Unity。API 是否计费及当前实际费用以调用前服务信息核对为准，且需单独明确批准后才能调用。 |
| 结果验收 | 正好两种方案；每种均有完整正视组合主图，并有能对应其主图的简洁构件关系示意；底 / 承托、外缘、内承载面有统一功能设计。两款剪影差异可辨但同属一个项目 HUD。主图使用相同的临时抽象图形展示内容区域，示例不作为正式技能图标或生产素材；技能内容、冷却、倒计时和资源动画仍独立。板上文字、图号和格线不作生成目标。输出尺寸 / 造型不符就停止作人工审阅，不按格线硬切、不自动重试。 |

**实际调用时 prompt 结构**：中文稿供审阅；英文正向与负面约束合并为单个 `prompt` 字段，不假设有独立 negative-prompt 参数。提示词或参数被实质修改后，需要重新审批。

### 中文正向提示词（供审阅）

```text
请使用所附的一张战斗 HUD 概念图，制作一张“影之武装主动技能槽模块”的造型比较设计板；这是一张审阅用的设计稿，不是可直接切片的生产图集。只比较两个、且恰好两个同属本项目 HUD 的武装槽模块方向，左右各一款，保持正视、大小相近、容易并排比较。

参考图的职责仅有两项：第一，观察左下区域两个影之武装按钮在整套 HUD 中的功能位置和大致视觉层级；第二，从整张图读取厚重克制的金属边缘、墨色笔触、暖色金属点缀与高清像素化三国战场 UI 的整体绘制语言。请重新设计形体，不要描摹参考中的圆环、红色斩击图案或另一槽的冷却图形。不要把参考图当作需要重画的整屏背景。

每个候选都必须先展示一个清晰、完整、正视的武装槽组合主视图：外轮廓、武装槽自身的承托底 / 背板、厚薄有层级的外缘，以及供运行时单独替换技能内容的内承载面应作为一个协调的主动技能按钮模块共同设计。两款主视图中心使用同一个简单的、明暗分明的抽象动作符号作为临时示例，展示真实内容与槽体的整体关系；它不是正式技能图标，不可描绘具体武器或任何已有技能身份。之后制作资产时示例将被移除，实际技能图可独立替换。按钮应有可信的实体厚度和清楚轮廓，装饰不得挤占中心内容安全区。

每个候选的大主图下方，再以较小的、互相分开的设计示意展示构成该候选的承托底、外缘和内承载面之间的关系。它们只帮助解释主视图的组成，不要求对齐到可直接叠装，也不是 Sprite 切片说明。主视图与其构件示意必须属于同一款设计。两款候选要有可读的轮廓和结构差别，而不是只换颜色；同时材质、细节密度和画风应像同一套 HUD 中的两个合理方案。

整体保持高细节但清晰的像素化战争 UI 质感，使用可控的深墨色、铁色和少量暖金属高光；对比服务于手机尺寸下快速认出“可点击的武装槽”，不要堆满微刻线。将所有内容放在干净、均匀的中性暗色设计板底上，使两款候选易于比较；该底色只是本审阅板背景，不是素材的一部分。横向 1536×1024 版面，留足边距，两个候选不接触、不裁边。不要标题、标签、字母、编号、说明文字、格线或水印。不得增加第三款或其他 HUD 模块。
```

### 中文负面约束（供审阅）

```text
不要复制参考图中的整屏战场、人物、敌人、Boss 肖像、武将脸、旗帜、血条、经验球、饰品槽、暂停键或防御键。不要描摹参考图里的确切按钮轮廓、红色斩击 / 具体武器 / 技能图标、冷却箭头、计时数字或任何技能身份。不要暗源火焰、环绕火焰、火花飞行、就绪特效、红色血量填充、百分比、计时、名称、品质标记或任何运行数据。

不要只生成两个跨功能通用空圆框；不要删掉主动槽自身所需的承托底、内承载面或厚薄边缘关系；不要把中心画成镂空透明孔。不得把构件关系图误做成三个独立方案，不得加入第三种造型。禁止镜像重复、不同视角透视、倾斜摆拍、手机模型、游戏截图、棋盘格、纹理背景、额外控件、标注、乱码、文字、水印、过亮霓虹、科幻 / 仙侠风、软塑料质感、摄影写实、低分辨率粗像素、无意义碎点和影响小尺寸读形的繁密细线。
```

### Full English positive prompt (review draft)

```text
Using the single attached combat HUD concept image, create a visual design-comparison board for the Shadow Armament active-skill slot module. This is a review sheet, not a production sprite atlas that can be sliced directly. Compare exactly two design directions for the same project HUD function, one on the left and one on the right. Keep both straight-on, similarly scaled, and easy to compare side by side.

The reference has only two roles: first, observe the functional placement and approximate visual hierarchy of the two Shadow Armament buttons in the lower-left area; second, read the full image for its restrained weighty metal edges, dark ink-brush marks, warm metallic accents, and high-detail pixel-art Three Kingdoms battlefield UI language. Redesign the forms rather than tracing them. Do not copy the exact circular rings, the red slash illustration, or the cooldown graphic in the other slot. Do not redraw the reference as a full-screen background.

For each option, show one clear, complete, straight-on assembled button as the primary view. Design its silhouette, the slot's own backing/support plate, layered outer rim, and inner carrier surface together as one coherent active-armament module. Place the same simple high-contrast abstract action symbol in the center of both primary views as a temporary example, so the board shows how replaceable content and slot work together. It is not a final skill icon; do not depict a specific weapon or any existing skill identity. It will be removed for production, where the actual skill image remains a separate replaceable layer. Give the button believable physical depth and a clear silhouette; keep ornament outside the safe area needed for replaceable center content.

Below the main view for each option, show a smaller, separated construction study of that same option's backing/support, outer rim, and inner carrier surface. These secondary views only explain the design relationship; they do not need to align for direct assembly and are not sprite-slicing instructions. Each construction study must correspond to its own main design. Make the two options visibly different in silhouette and structure, not merely in color, while keeping their material treatment, detail density, and overall art direction plausible within one HUD family.

Use a crisp, high-detail pixel-art war-UI treatment with controlled dark ink and iron tones and restrained warm-metal highlights. Contrast must support fast recognition of a tappable armament slot at mobile size; avoid tiny engraved clutter. Place both options on a clean, uniform neutral-dark design-board background for comparison. That background belongs only to the review sheet and is not part of any asset. Use a horizontal 1536x1024 layout with generous margins; keep the options separate and fully inside the canvas. No title, labels, letters, numbers, explanatory text, grid lines, or watermark. Do not add a third option or any other HUD module.
```

### Full English negative constraints (review draft)

```text
Do not copy the full-screen battlefield, characters, enemies, Boss portrait, warrior face, banners, health bar, experience orb, accessory slots, pause button, or defense button from the reference. Do not trace the exact button silhouette, red slash, specific weapon or skill icon, cooldown arrows, countdown digits, or any particular skill identity. No Shadow Source flame, orbiting flame, flying sparks, ready effect, red health fill, percentage, timer, name, quality marker, or runtime data.

Do not produce only two cross-functional generic hollow rings. Do not omit the active slot's own backing/support, inner carrier surface, or layered rim relationship. Do not make the center a transparent hole. Do not let a construction study read as three separate alternatives, and do not add a third design. No mirrored duplicates, perspective views, tilted product photography, phone mockup, gameplay screenshot, checkerboard, textured background, extra controls, annotations, gibberish, lettering, watermark, excessive neon, sci-fi or xianxia styling, soft plastic material, photorealism, coarse low-resolution pixels, meaningless speckle, or dense fine lines that harm small-size readability.
```

> **历史说明（准备 B01 时）**：本节提示词是生成前审阅稿；B01 后续已执行，结果见 §3.4–§3.4.1。用户选择返图右侧动势图形作为技能图标方向；本稿勿重发。本轮不做抠图或裁切。B02 文档规格版的生成与审阅状态见 §3.6–§3.6.1。

## 3.4 B01 执行记录（2026-11-28：三次上游 502，未出图）

> 用户 2026-11-28 授权“请按照文档内容发起生成”，按 §3.3 参数提交 B01。三次均为 `HTTP 502 upstream_error`，**没有任何图片落盘**，未切片、未导入 Unity。每次参数与 prompt 逐字相同，没有改词、改图、改画幅、换模型。

| 次 | 本地时间 | request id | HTTP | 耗时 | 结果文件 |
|---|---|---|---:|---:|---|
| 1 | 16:50 | `20261128084554231261855RYvQBhGk` | 502 | 233.5 s | `b01_shadow_armament_slots_v1.attempt1.result.json` |
| 2 | 16:59（等 5 min 后原样重发） | `20261128085459570707317d5LtoHi0` | 502 | 236.0 s | `…attempt2.result.json` |
| 3 | 17:19（等 15 min 后原样重发） | `20261128091412502378788TKvzkgoz` | 502 | 160.4 s | `…attempt3.result.json` |

实际提交（每次一致）：`POST https://api.muskapis.com/v1/images/edits`，`model=gpt-image-2.6-sunburst`、`size=1536x1024`、`quality=max`、`input_fidelity=high`、`output_format=png`、`n=1`、**不传 `background`**；`image[]` 1 张＝权威概念图 3,333,141 B / SHA `d0cf1c85…78eb0`（与 §2.1 一致）；multipart body 3,338,221 B，`image_parts=1`；prompt 4,165 字符（§3.3 英文正向 + 空行 + 英文负面，全文存目录内 `.prompt.en.txt`）。

已排除项与已知事实：

- 免费 `GET /v1/models` 在三次失败之间返回 HTTP 200（0.5 s），图像模型仍列出 `gpt-image-2.6-sunburst` ⇒ 网关与令牌正常，故障在上游出图后端。
- 同日 12:32 成功出过一版 `remaining_ui_selection_board_v1`（`quality=max`、`background=transparent`、2 张极小参考、75.5 s），且早前六框体板体量 4.2 MB 也成功（96.3 s）⇒ **载荷体积本身不是已证实的根因**。与本次的差异是单张 3.3 MB 大参考 + `input_fidelity=high` + 不传 `background`。
- 两次失败耗时 233–236 s、第三次 160 s 后被上游判 502；未返回 `data[]`。是否计费未知，不得声称免费。

未做与不再自动做的事：不再连续重发（已重试 2 次）；不擅改 prompt / 参考图 / 画幅 / 模型 / 通道；不切片、不导入、不改工程。下一步需用户选择：

1. **隔更久原样重发**（例如 30–60 分钟后，参数逐字不变）；
2. **只去掉 `input_fidelity=high`**，其余不变（回到今日已成功过的参数组合，需重新批准）；
3. **把参考图降采样**（如 512×768）再提交，代价是细节参考变弱；
4. **暂缓**，等上游恢复。

留档目录：`_art_process/Authoring/combat_hud_p0/b01_shadow_armament_slots/`（prompt、每次 request/result、无原图）。生成脚本：`Library/Locus/tmp/hud_atlas_gen/gen_b01_shadow_armament_slots_v1.py`。

### 3.4.1 成功出图（v1b：用户批准去掉 `input_fidelity`）

> 用户在四个选项中选“去掉 `input_fidelity=high` 再发”，其余参数与 prompt、参考图均不改。本地 17:29 拿到 HTTP 200。

| 项目 | v1b 实际值 |
|---|---|
| request id | `202611280927282359824341S790lCp` |
| 字段顺序 | `model, prompt, size, quality, output_format, n`（**无 `input_fidelity`、无 `background`**） |
| 结果 | HTTP 200，80.0 s，1 张 1536×1024 **RGB（color_type 2，不透明）** → 符合 §3.3 “不要求透明”的设计板背景 |
| 图片 | `b01_shadow_armament_slots_v1b.raw.png`，2,014,621 B，SHA-256 `7c5f06bd60e485abff78e8f53709ee75284f479b93d57770ade9708428ace90d` |
| 回显 | `size=1536x1024`、`quality=max`、`background=opaque`；usage in 2360 / out 5488 |
| 上传 | 1 张权威概念图 3,333,141 B，multipart 3,338,113 B，`image_parts=1`，prompt 4,165 字符 |

结论与偏差记账：

- **`input_fidelity=high` 是本轮三次 502 的唯一变量**：去掉后 80 s 成功，参考图、prompt、画幅、质量、通道全部未变。仍不能证明因果（上游时段恢复也说得通），但至少下一批应先不带 `input_fidelity` 试第一发。
- 该偏差需写进后续批次提案：§3.2、§3.3 的“`input_fidelity=high`”不再作为默认；若某批确实需要强保形，先小成本试点再申批。
- 目前**只完成生成与用户选向**：B01 用户选择返图右侧动势图形作为技能图标方向；未切片／抠图、未导入 Unity。本轮明确暂停对这两张已验收返图做任何抠图或裁切。
- 审阅图：`b01_shadow_armament_slots_v1b.preview_half.png`（768×512）供快速查看，正式判断仍用原图。
- 脚本：`Library/Locus/tmp/hud_atlas_gen/gen_b01_shadow_armament_slots_v1b.py`。

## 3.5 B05 饰品展示槽（2026-11-28 已生成 v1）

§3.2 的 B05 行只有口径、没有现成 prompt，本轮按该行要求新写完整中英正负词后提交。口径原文：2 款同功能槽位、画一个代表母版即可、不把物件身份／品质／等级固定在槽中、与可点击主动槽区别（不画冷却或施放符号）。

### 输入与参数（实际提交）

| 项目 | 实际值 |
|---|---|
| 参考 | 仅权威概念图 3,333,141 B / SHA `d0cf1c85…78eb0`，`image[]` 1 张；multipart 3,338,347 B |
| 参考职责 | ① 观察 HUD **右下方那排小方形饰品槽**的功能位置与视觉层级（血条旁成行）；② 整图的墨笔／厚重金属／暖色金属／高清像素化三国战场 UI 材质语言。不描摹确切槽边框、角饰、槽内物件插图 |
| 画布／型号 | `POST /v1/images/edits`、`gpt-image-2.6-sunburst`、`size=1024x1024`、`n=1` |
| 质量／保真／背景 | `quality=max`；**不传 `input_fidelity`**（沿用 §3.4.1 结论）；**不传 `background`**，按 §3.2 “不透明审阅板” 处理 |
| Prompt | 4,399 字符：英文正向 + 空行 + 英文负面；目录内 `.prompt.en.txt`（实际提交）与 `.prompt.zh.txt`（审阅对照） |
| 内容约定 | 两款主视图各一次；内凹区用**同一个不可识别的抽象剪影**占位，不得读成宝石／钱币／戒指／武器；内区无数字、品质星、等级点、数量、冷却弧；每款下方配该款自己的构件示意图；要读成“承接物件的托座”而不是圆形技能按钮 |

### 结果

| 项目 | 值 |
|---|---|
| request id | `20261128094829882581519euyaG2zq` |
| 响应 | HTTP 200，95.3 s，无重试 |
| 图片 | `b05_accessory_slots_v1.raw.png`，1,182,999 B，SHA-256 `22bd0667e33c7f7efed3c8106edd061176181ac39b6df0d9d7e7e17a80d55aca` |
| IHDR | 1024×1024，**RGB（color_type 2，不透明）**；回显 `size=1024x1024`、`quality=max`、`background=opaque`；usage in 2421 / out 7024 |

### 边界与下一步

- 本轮**只完成生成**：未做选区、术语判定、未切片／抠图、未导入 Unity。审阅与“B05 选哪款”曾由用户反馈，当前已选择**返图左侧主槽方案**。该返图仍是带审阅底色和构件示意的完整候选板；本轮明确暂不切图。除非之后另行讨论，不将该选向当作透明生产素材已完成。
- 留档：`_art_process/Authoring/combat_hud_p0/b05_accessory_slot/`（`b05_accessory_slots_v1.prompt.en.txt`、`.prompt.zh.txt`、`.raw.png`、`.preview_half.png`、`.request.json`、`.response.redacted.json`、`.result.json`）；脚本 `Library/Locus/tmp/hud_atlas_gen/gen_b05_accessory_slots_v1.py`。

## 3.6 B02 防御／暂停按钮模块（文档规格版已生成；提示词与执行记录）

> **历史说明**：本节提示词用于 2026-11-28 文档规格版 B02，已执行并落盘（见 §3.6.1）。用户随后选择上排左侧暂停和下排左侧防御作为对应组件款式；提示词只作审计，不自动重发。原图不切图、不抠图、不导入。

### 输入与参数提案

| 项目 | B02 提案 |
|---|---|
| 唯一图像参考 | `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`（当前 HUD 画风与布局权威）。不上传 B01 / B05 返图或任何旧框件；暂停／盾牌小图不作为图像输入，以免旧风格干扰。 |
| 参考职责 | 概念图只提供暂停键和防御盾牌各自的功能语义、布局层级，以及全局笔触／材质／颜色关系；不照搬它们的具体外形，不将整屏战场重画到设计板。 |
| 方式 / 模型 | 单图编辑：`POST /v1/images/edits`；目前 Skill 默认 `gpt-image-2.6-sunburst`。调用前重新确认模型访问、路由和价格。 |
| 画布 / 数量 | 方形 `1024×1024`，`n=1`；上下两条功能带：上半为暂停 A/B，下半为防御 A/B，每条约 `1024×512`，左右各一候选。每个主按钮可用约 `480×440` 安全区。实际分区服从与返回尺寸需检查；不依格线硬切。 |
| 质量 / 保真 | `quality=max`；按 B01 v1b、B05 已成功提交组合不发送 `input_fidelity`。当前模型的单图 edits 仍须以执行时 API 响应为准。 |
| 背景 / 输出 | 普通不透明审阅板；`output_format=png`，不发送 `background=transparent`。本图只作方案审阅，非 Sprite、非抠图目标。 |
| 设计边界 | 暂停与防御各自有固定识别符号并与自身底／承托、边缘组合设计；暂停保留“双竖条”，防御保留“盾牌”语义。防御为按住使用的控制按钮，但本批不画按下、冷却、禁用等状态。 |
| 验收 | 正好四件完整按钮，各占一个分区：暂停 A/B 两个功能一致且轮廓有差异的方案；防御 A/B 同理。四件均为正视、清楚可读、同一 HUD 画风。不要只产空框，不增加第五件、构件拆解视图、文字或状态图。输出不符则停下来报告，不重试或自行改参。 |
| 批准状态 | 仅准备提示词；用户明确批准这份具体 prompt 和参数之前不调用服务。 |

### 中文正向提示词（供审阅）

```text
请使用唯一附带的战斗 HUD 概念图，制作一张防御按钮与暂停按钮的完整功能造型比较板。这是供选择方向的审阅稿，不是生产 Sprite 图集。采用方形画布，上下分为两个宽阔的功能区：上半区左右并排两款暂停按钮，下半区左右并排两款防御按钮，恰好四件完整按钮。每个功能区只比较对应功能的两种方案；不同方案间留有明显间隔。所有按钮均正面朝向观察者，完整留在画布内，尺寸足够大，便于比较小尺寸轮廓和辨识度。

参考图只负责提供两类依据：一是暂停与防御在当前 HUD 中各自的功能语义和大致视觉层级；二是整套 UI 的墨色笔触、厚重克制的金属边缘、暖色金属点缀和高清像素化三国战场美术语言。请按这些职责重新设计，不要照描参考图中的具体按钮形状、装饰或布局坐标，也不要将参考图的战场、人物、Boss、旗帜或其它 HUD 元件复制到设计板。

暂停按钮 A 与 B 都必须清楚表示“暂停”，各有自己的完整承托底、外缘和固定暂停符号；符号为两个高对比的竖直暂停条。A、B 的整体剪影与结构要能区分，不能只换颜色或只加减小纹样；但两者的功能、可读性与视觉份量相当。它们应像战斗 HUD 左上方的小型辅助控制，不得抢过战场与 Boss 信息的视觉优先级。

防御按钮 A 与 B 都必须清楚表示“防御／举盾防守”，各有自己的完整承托底、外缘和固定盾牌符号。盾牌主体与按钮共同构成一个完整的可操作防御模块，不能只画通用空框后把盾牌遗漏。两款均保持适合主要触控按钮的稳定、容易辨认的整体轮廓；A、B 在承托结构、轮廓组织或边缘造型上有明确差异，不以换色冒充不同方案。使用清楚的盾形图案，不添加武器、攻击或技能身份。

整体保持清楚的大形体，使用有控制的像素细节与克制的高光。四件的主按钮应占据各自功能区大部分面积，供小屏尺寸读形审阅；不要为了装饰拆解而把完整按钮缩小。横向细节或主形体若与构图冲突，应简化装饰，而不是压缩按钮。暂停与防御可在细节密度和构图上区分，但属于同一套 HUD。设计板使用干净、均匀的中性暗色背景以便审阅，该背景不是任何按钮素材的一部分。方形 1024×1024 画布，上下为暂停区／防御区，每区左右两个按钮，留足内外边距；不要生成格线、标题、文字、字母、编号、说明或水印；位置只按上述区域关系安排，不画坐标和标签。不得增加其它 HUD 模块或第五件设计。
```

### 中文负面约束（供审阅）

```text
不要复制整屏战场、人物、敌军、Boss 肖像、旗帜、血条、生命数值、经验球、技能槽、饰品槽、暗源图标、QTE 或其它 HUD 元件。不要复刻参考图的精确按钮轮廓或装饰。不要遗漏暂停符号或盾牌符号；不要把暂停按钮画成防御按钮，或把防御按钮画成暂停键。不要生成只有外框的空按钮，不要将四件做成同一个无差别通用框。

不要武器、刀剑、攻击斩击、技能图标、火焰、飞行特效、就绪光效、冷却环、计时数字、血量填充、资源数字、品质标记、文字或新的控制语义。不要按下态、长按进度、禁用态、冷却态或动画分镜；本批只展示中性常态的静态完整模块。不要为防御按钮添加圆形仪表盘或抢眼的攻击装饰；不要让暂停图标变成菜单清单或关闭叉号。

不要多于或少于四件，不要在格内重复按钮、添加构件拆解图或叠加多个候选；不要交叠、接触、裁边或越出设计格。不要倾斜透视、侧视、手机模型、游戏截图、格线、标签、乱码、标注或水印。不要科幻霓虹、仙侠符号、软塑料、摄影写实、过度渐变、细碎刻线噪点或影响小尺寸辨认的复杂纹样；不要把审阅用背景误画成素材底板。
```

### Full English positive prompt (review draft)

```text
Using the single attached combat HUD concept image, create a complete functional design-comparison board for the Defense button and the Pause button. This is a review sheet for choosing visual directions, not a production sprite atlas. Use a square canvas divided into two broad horizontal functional regions: place two Pause designs side by side in the upper half, and two Defense designs side by side in the lower half, for exactly four complete buttons. Each functional region compares only its two corresponding designs. Leave clear spacing between options. Every button faces the viewer straight on, remains fully inside the canvas, and is large enough to compare silhouette and readability at small UI sizes.

The reference has only two roles: first, provide the functional meanings and approximate visual hierarchy of Pause and Defense in the current HUD; second, provide the overall visual language of dark ink-brush marks, restrained weighty metal edges, warm metallic accents, and high-detail pixel-art Three Kingdoms battlefield UI. Redesign the forms from these roles. Do not trace the exact button geometry, ornament, or layout coordinates from the reference. Do not copy its battlefield, characters, Boss, banners, or other HUD elements onto the design board.

Pause designs A and B must both clearly mean “pause.” Each is a complete module with its own backing/support, outer edge, and fixed pause symbol made of two high-contrast vertical bars. A and B must differ visibly in overall silhouette and structure, not merely in color or tiny surface decoration, while remaining equally clear and equivalent in function. They should read as compact auxiliary controls near the upper-left of a combat HUD and must not visually outrank the battlefield or Boss information.

Defense designs A and B must both clearly mean “defend / raise a shield.” Each has its own complete backing/support, outer edge, and fixed shield symbol. The shield and its button form one complete tappable Defense module; do not omit the shield and leave only a generic empty frame. Both designs should have a stable, readily recognizable silhouette suitable for a primary touch control. Make A and B visibly different in their support structure, silhouette organization, or rim design; do not present a color swap as a different option. Use a clear shield symbol and add no weapon, attack, or skill identity.

Use a unified, restrained dark-ink, iron, and warm-metal treatment across all four modules, with readable large forms, controlled edge highlights, and deliberate pixel detail. Preserve small-screen legibility; metal patterns, brush extensions, and highlights must not swallow the pause bars or shield silhouette. Each primary button should occupy most of its functional region for small-size silhouette review; do not shrink the complete buttons to make room for decorative exploded views. If fine details conflict with the composition, simplify the ornament rather than compressing the buttons. Pause and Defense may differ in detail density and composition while still belonging to one HUD family. Use a clean, uniform neutral-dark background for the review board only; it is not part of any button asset. Use a square 1024x1024 canvas, with Pause above Defense and two side-by-side options in each region, leaving generous outer and inner margins. Do not draw grid lines, titles, text, letters, numbers, callouts, or watermarks. Arrange the regions only by the described relationship; do not print coordinates or labels. Do not add any other HUD module or a fifth design.
```

### Full English negative constraints (review draft)

```text
Do not copy the full-screen battlefield, characters, enemies, Boss portrait, banners, health bars, health values, experience orb, skill slots, accessory slots, Shadow Source icon, QTE, or other HUD elements. Do not reproduce the exact button silhouette or ornament from the reference. Do not omit the pause symbol or shield symbol. Do not make a Pause button read as Defense or a Defense button read as Pause. Do not generate empty frames with no symbol, and do not make all four items indistinguishable generic frames.

No weapons, swords, attack slashes, skill icons, flames, flying effects, ready glow, cooldown rings, countdown digits, health fill, resource values, quality markers, text, or new control meanings. No pressed, long-press progress, disabled, cooldown, or animated states; this board shows only neutral static complete modules. Do not turn the Defense button into a circular gauge or decorate it with aggressive attack imagery. Do not turn the Pause symbol into a menu list or a close/X icon.

Do not show more or fewer than four designs. Do not duplicate buttons within a region, add exploded construction diagrams, or overlay multiple alternatives. Keep all items separate, non-touching, uncropped, and inside their design regions. No tilted perspective, side views, phone mockups, gameplay screenshots, grids, labels, gibberish, annotations, or watermarks. No sci-fi neon, xianxia symbols, soft plastic, photorealism, excessive gradients, noisy micro-engraving, or dense ornament that harms small-size readability. Do not mistake the review-board background for an asset backing plate. Use a square board with two horizontal functional bands; do not use four tiny equal cells or reduce the primary buttons to fit unnecessary diagrams.
```

> **已执行｜2026-11-28**：用户指示“按照文档内容生成B02”，据此以本节英文正向 + 空行 + 英文负面**逐字**提交一次（prompt 从本文档程序化抽取，5,327 字符），结果见 §3.6.1。下面原闸门文字保留作历史。
>
> **执行闸门（历史）**：B02 提示词和参数目前只是供审阅稿，未发起生成。用户明确批准此批 prompt 与关键参数前，不调用 API；若用户反馈改变目标、参考职责或版式，先更新中英文完整稿再提交。

### 3.6.1 执行记录（2026-11-28，按 §3.6 提示词逐字提交）

| 项目 | 实际值 |
|---|---|
| 提示词 | 从本文档 §3.6 代码块抽取：正向 3,569 字 + 空行 + 负面 1,755 字 = 5,327 字符；存 `b02_defense_pause_controls_v2_docspec.prompt.en.txt` |
| 参考 | 仅权威概念图 3,333,141 B / SHA `d0cf1c85…78eb0`，`image[]` 1 张；multipart 3,339,283 B |
| 参数 | `/v1/images/edits`、`gpt-image-2.6-sunburst`、`size=1024x1024`、`quality=max`、`output_format=png`、`n=1`；**不传 `input_fidelity`、不传 `background`**（与 §3.6 提案一致） |
| request id | `20261128102711700144591ZQCH2Vzp` |
| 响应 | HTTP 200，95.7 s，无重试 |
| 图片 | `b02_defense_pause_controls_v2_docspec.raw.png`，1,282,893 B，SHA-256 `02991e05ba07fa16074e4b9fd77e9670e691150b03791b93716efdfae2540b61` |
| IHDR | 1024×1024，**RGB（color_type 2，不透明）**；回显 `size=1024x1024`、`quality=max`、`background=opaque`；usage in 2589 / out 7024 |

- 文档规格版 B02 为方形比较板，上半区暂停、下半区防御。**用户已选上排左侧暂停、下排左侧防御的款式**；选款不代表生产素材已经完成，原图未切片／抠图／导入 Unity。
- 留档：`_art_process/Authoring/combat_hud_p0/b02_defense_pause_controls/`（`.prompt.en.txt`、`.raw.png`、`.preview_half.png`、`.request.json`、`.response.redacted.json`、`.result.json`）；脚本 `Library/Locus/tmp/hud_atlas_gen/gen_b02_defense_pause_controls_v2_docspec.py`。

## 3.7 B02 非文档版试跑（2026-11-28，仅作对照，不作 B02 结论）

> 第一次提交时本文档还没有 §3.6 的 B02 成稿提示词（该节随后由另一处更新补入），当时按 §3.2 的 B02 行口径自拟了一版 prompt：`1536×1024` 四象限、防御圆形占地、暂停近方。该图版式与 §3.6（方形、上下两带）不同，**不作 B02 结论**，仅留作版式对照；若你偏好四象限版式，需另立方案并重写 prompt。

§3.2 的 B02 行只有口径、没有现成 prompt，本轮按该行新写完整中英正负词后提交（口径：两种控制各 2 款；防御与暂停各自有语义，不共用同个通用按钮；`1536×1024` 四区约 `768×512`；保留按住防御与暂停现行行为）。

### 输入与参数（实际提交）

| 项目 | 实际值 |
|---|---|
| 参考 | 仅权威概念图 3,333,141 B / SHA `d0cf1c85…78eb0`，`image[]` 1 张；multipart 3,337,706 B |
| 参考职责 | ① 观察现有防御／暂停控件在 HUD 中作为可点控件的摆放与相对视觉分量（**不写硬坐标，文档已有“读图坐标不可信”的教训**）；② 整图材质语言。不描摹既有控件轮廓，不复制战场／肖像／血条等 |
| 画布／型号 | `POST /v1/images/edits`、`gpt-image-2.6-sunburst`、`size=1536x1024`、`n=1` |
| 质量／保真／背景 | `quality=max`；**不传 `input_fidelity`**；**不传 `background`**（不透明审阅板） |
| Prompt | 3,758 字符：英文正向 + 空行 + 英文负面；`.prompt.en.txt`（实际提交）与 `.prompt.zh.txt` |
| 内容约定 | 四个完整控件分四区，每区一个；防御两款：**盾牌纹样为主语义**、圆形／近圆形占地、读成“按住以格挡”；暂停两款：**两条粗竖条为主语义**、近方／圆角方形、禁止齿轮／叉／菜单／音量；不烘按下·禁用·发光态；不得“通用底板只换中心符号”，也不得盾牌与暂停混体 |

### 结果

| 项目 | 值 |
|---|---|
| request id | `20261128102522499719542ICeh6g4O` |
| 响应 | HTTP 200，72.3 s，无重试 |
| 图片 | `b02_defense_pause_controls_v1.raw.png`，1,679,449 B，SHA-256 `60dc9f25c933f03899848aa159513b42f279190b58a9bd4a93288fb7f90298ed` |
| IHDR | 1536×1024，**RGB（color_type 2，不透明）**；回显 `size=1536x1024`、`quality=max`、`background=opaque`；usage in 2293 / out 5488 |

### 边界与下一步

- 只完成生成：未判断四款是否真的分成两种功能、未数件数／越区、未切片、未导入 Unity。
- 审阅时建议重点看：防御与暂停是否一眼区分为两个功能；盾牌与暂停条是否各自占主导；是否出现“同一底板换符号”或混体。
- 接受后按 §5 另备透明生产稿（四个控件各自独立透明）并重新审批；按住／禁用等状态仍由工程驱动，不进贴图。
- 留档：`_art_process/Authoring/combat_hud_p0/b02_defense_pause_controls/`（`.prompt.en.txt`、`.prompt.zh.txt`、`.raw.png`、`.preview_half.png`、`.request.json`、`.response.redacted.json`、`.result.json`）；脚本 `Library/Locus/tmp/hud_atlas_gen/gen_b02_defense_pause_controls_v1.py`。

## 10. 当前战斗 HUD 内容图标画风与已有装备图标准备度（2026-11-28）

### 10.1 当前画风理解

- 当前总体风格／布局权威为用户确认的 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`；材质关系不能退回旧“简洁白边”或旧 `31Reward` 色表。
- B01 技能槽返图中，用户选择**右侧槽内动作图形**作为技能图标方向。它补充动作图标的动势、明暗对比和槽内比例；不等于具体武装已换图标或图形本身为透明成品。
- B05 饰品槽返图中，用户选择**左侧槽体主方案**作为装备／饰品槽方向。它补充被动图标的槽内尺度、材质共存和内容对比；不是物件身份图标，不把槽边缘套在每件饰品外面。
- 两张返图均为含多个方案／构件和审阅背景的 RGB 整图。尊重用户当前“先不抠图”的要求，不做抠图、裁切、像素提取、重绘分离或 Unity 接入。
- 内容图标的原则是：技能内容表现具体技能／武器动作；饰品内容表现真实可识别的被动器物；槽体、冷却／等级／数量／品质等动态 UI 信息保持各自职责，不混进内容图。

### 10.2 基于当前工程资产的图标准备度

| 范围 | 当前资产／审阅状态 | 本 HUD 对话职责 |
|---|---|---|
| HUD 控件／槽体 | B01 技能图形、B05 饰品槽及 B02 上排左暂停／下排左防御的组件款式已由用户选择；比较板仍不是生产素材 | 继续讨论 HUD 按钮／槽体的外形、布局、层级与 HUD 场景关系。B05仍按饰品槽资产定义，用户对其槽型可作“装备槽”的造型判断不自动改数据分类。|
| 饰品内容图 | B1 首批6件返图内容不获认可，留档在 `_art_process/Authoring/accessory_icons_b1/`；AccessoryDefinition 身份事实供内容线核查 | 饰品 Icon 与剩余内容图均移交另一对话；本 HUD 对话不继续 prompt／生图／参考重定／接线。返图和请求只供审计，不作风格样本。|
| 主动武装内容图 | 现有8个入池主动有 Icon 引用，视觉多数为旧图。B01图中右侧动作标记只作为用户验收的方向样本。 | 当前 HUD 对话可讨论内容在槽内的显示空间和可读性；不因B01样本自行批量重画具体武装内容图。|


这说明当前从“是否具备风格依据”推进到“可以为已有装备逐项准备新图标方案”；仍不等于12件造型完全定稿、都必须马上生成、或某批API调用已获授权。

### 10.3 本 HUD 对话的当前设计边界

1. 暂停与防御均已选择文档规格版左侧款式；继续讨论进度条与其他 HUD 功能模块，不推进已移交的饰品内容 Icon。
2. 讨论槽体／控件时可考虑图标在槽内的尺寸、留白、遮挡、明暗层级与动态层的关系，但不决定饰品物件形状或重生被否决的 B1 内容。
3. 若出现新的 HUD 物件或状态内容图需求，先确认它属于 HUD 外壳／布局还是具体物件内容；具体内容图按当前用户指定分工，不自动加入 HUD 生图队列。
4. 所有后续 HUD 生图仍需按批完整提交中英提示词、参考职责、参数与验收重点，取得用户明示批准后再调用。



- 一张 `1536×1024` 透明 PNG。四个家族占四个 `768×512` 区域；每个区域左右摆两个形状候选，选项不叠加、不接触。图上不写家族名称、方案编号或格线；候选之后在本地审阅副本上加字，不把标记生成进透明图。
- 建议每个候选安全范围 `312×384`，每格左右候选 x 坐标：左项约 `[40,352)`、右项约 `[416,728)`（对于右列 family x 整体 +768）；上下行 y=`[64,448)` 与 `[576,960)`。这是**生产约束目标，不是最终游戏布局**；服务可能误放／超界，必须依实际透明分界审核和裁取，不按固定格线硬切。
- 左上家族 Shadow Source，右上 Equipment Reward，左下 Disease，右下 Burn；每家族两款。需两种候选**同语义、同风格**，主要区别在 silhouette；不能拿两个完全不相关物件冒充选项。
- **历史候选构想说明**：下列 B-A 火焰当时作为灼烧方案生成，但用户之后明确选择该图形作为**暗源图标**；请以最新用途为准，不将其视为当前灼烧选定图标。
  - **Shadow Source**：A 非对称暗墨／能量印记、B 倾斜破边暗色能量残片；二者都不加框／按钮底。
  - **Equipment Reward**：A 低矮宽口、可读锁扣的装备小匣；B 高窄、有不同开盖结构的绑带装备箱。都保持“这是装备奖励收取物”的语义，不在箱内放随机装备图、金币或数字。
  - **Disease**：A 破损药滴／腐化液滴轮廓；B 有共同主核的克制菌斑／孢点剪影。不得呈现具体病名、层数、堆叠数量或多个散开的独立 icon。
  - **Burn**：A 单个短小灼热余烬／火舌标志；B 黑化焦片带红色裂口和极小燃点。两者只表示灼烧状态，不画飞行火焰、爆炸、持续路径或施放技能。
- 疾病 A 的“药滴”和 B 的“菌斑”都是候选假说，用于验证读形；它们**不证明疾病按药物中毒或菌类设定**。如疾病视觉类别需要用户另行指定，则在正式审批阶段再改。
- 暗源和疾病目前均提议以紫色为少量提示，**存在同屏混淆风险**；本批必须依靠可读剪影、明暗与色彩职责区分，不能声称现已验证。若用户希望彻底分色，应在批准前重定色彩并同步中英文提示词；真实战场辨识度须待以后获授权验证。
- 灼烧候选共用同一暗红／火红提示色；疾病共用紫色家族；Shadow Source 用暗紫为试探 accent；装备奖励用暖铜／金为材质提示。全部色值是**选型建议**，不是锁定机制／正式色码，候选 board 的审核目标是在新 UI 家族中可读且易区分。

## 4.1 历史请求提示词与参数（仅供追溯，不可复用）

> 以下中英文 prompt 与请求参数只记录已完成的 `remaining_ui_selection_board_v1`；该候选及所有 V1 独立 HUD 产物现已弃用，不能作为新参考或直接重新提交。未来以专属权威 HUD 概念图为主，按功能组重新编写完整 prompt 并在实际请求前审批。

> **历史请求稿，不能复用**：以下中英文 prompt 在旧参考方案下整理并执行，使用色板 + 宝箱占位图，产生了风格未统一的候选。保留文本仅为审计历史；不得把其中“色板是 HUD 家族参考”的措辞当作现行要求。

### 4.1.1 中文正向（历史）

```text
请根据用户已确认的项目视觉风格和所附的轻量参考，制作一张战斗 HUD 余下组件的“视觉设计选型组图”，而不是直接可用的生产图集。输出一张横向1536×1024、真正RGBA透明背景的PNG。把四个组件家族安排在四个区域，每个家族内部左右并排两种候选，总共正好八个候选。每格只展示候选图标本身，不带底板、容器、边框、标签、格线或文字。

参考图1是用户已通过的HUD家族纯色色板，只负责近墨黑、铁暗色、深旧铜、暖金和淡暖高光的色彩关系。它不能提供金属笔触、像素细节、光照或图标风格的完整示范；其余绘制语言按下文文字说明继承当前已通过家族的像素化方向，不表示色板本身锁定了完整画风。它不提供按钮形状、边框、图标结构或某组件最终样子。

参考图2是旧装备奖励宝箱占位图，功能上提示右上区域两款候选都应表达“装备奖励收取物／小型装备箱”。它是低分辨率占位，只读语义，不能照搬像素或笔触；请按新项目 HUD 家族重新绘制两个轮廓不同、但都清楚读成装备小箱／匣的候选。

疾病候选依下文文字表示“持续异常状态”，不依靠武器图形建立身份。

暗源区域使用暗墨和克制紫色能量作为本次候选的文字设计提案；这不是已验证的原作暗源外形或正式色彩规则。

整组统一使用高清像素化三国战场 UI 视觉语言：清楚有力的大形体，近黑暗墨主体，少量暖铜／暖金材质点面，控制高光与边缘；不复制任何外框，不让所有图标变成统一的按钮。图标先读剪影，48px缩小仍区分；避免微细刻线和写实纹理把主体糊成亮片。所有八件均为轻量、无底的状态／资源识别图形，物体自身颜色可不透明，物体外部真透明。

四个家族的范围与候选如下。坐标使用左上原点、右/下边界不含；每家族区域宽768高512，区域安全边缘各32px，单个候选需在自身安全范围内完整留白。

左上区域 [0,0,768,512)：暗源资源身份，恰好两款。
S-A 左项：非对称收束的暗墨能量印记，外形有缺口和明确主方向，只以一条克制的暗紫／紫色裂隙作内部能量 accent，没有圆珠、金属包边、按钮底。
S-B 右项：一块倾斜、破边、厚实的深色能量残片，紫色只从裂口处露出；像独立资源符号，不像宝石、弹丸、火焰技能或交互控件。
两项都表达“暗源这种资源”，不表示数量、进度、消耗或获得规则。

右上区域 [768,0,1536,512)：装备待选奖励身份，恰好两款。
R-A 左项：低矮、宽口、带清楚上盖和少量锁扣的装备小匣；保持箱体完整和小尺寸可读，不画箱中具体装备。
R-B 右项：高窄、绑带／扣件结构不同的装备奖励收纳箱；外轮廓与R-A明显不同，但同样读作一件可拾取的小型装备奖励容器。
两项不带玩家、金币、闪光爆开、数字、标签或品级符号。箱子主题只作资源提示，不宣告当前占位图已经替换。

左下区域 [0,512,768,1024)：疾病状态标识，恰好两款。
D-A 左项：破损、偏斜的单体液滴／药滴状异常标志，包含一个克制的紫色受污染缺口；轮廓是状态图标，不是药瓶道具。
D-B 右项：一个紧凑的病变核心和少数相连孢点构成单一剪影，外形与D-A明显不同；所有点相联成一个小标识，不能散成多件粒子。
同一类两款共享紫色语义，不能用颜色单独区分。它们是疾病状态的外观备选，不说明用户必须把程序化疾病条改成图标。

右下区域 [768,512,1536,1024)：灼烧状态标识，恰好两款。
B-A 左项：一枚紧凑、短小、向上收束的灼热余烬／火舌形态，无火焰拖尾和爆燃。
B-B 右项：一片暗色焦片或烧蚀痕迹，中央有克制的红色裂热和一个小燃点；整体剪影不同于B-A。
同一类两款共享暗红／火红语义。它们只表示敌人处于灼烧状态，不是火系主动技能图标，也不表示持续伤害数值或持续时间。

四个区域的位置和每一项的左右关系都只是出片版式。六框体及既有素材的示例位置不是HUD布局需求。四区和候选之间保留宽透明沟，形体完整、彼此不接触、不越区。每格只画两个方案中对应的一个 icon；不得增加第三项、示例按钮或附加状态。

在最终PNG中不绘制象限分割线、标题、编号、字母、说明线、数值或水印；字母S-A等只由后处理本地审阅版标注。除了八个图标之外，画布其余区域全是真正透明；不要地面、阴影底、棋盘格或整屏HUD。这张图只供用户比较视觉方向，不是完成的Unity生产Sprite图集，也不决定具体状态的显示方式。
```

### 4.1.2 中文负面（历史）

```text
不要按钮、按钮底板、技能框、装备槽、头像框、闭合圆环、圆形宝珠、珠宝／宝石镶边、厚重金属托盘、文字数字、角标、进度／冷却、符文标签、品牌logo、分割线、象限格线、编号、水印、完整HUD、背景场景。不要将暗源画成紫色球体加金属圆框，不要将八个图标全部加金属外圈。不要暗源火焰飞行／绕圈动画、火球弹丸、主动技能斩击、爆炸或施放轨迹。不要将四类混合：Shadow Source不画成状态/装备按钮，装备箱不变成金币箱或某一武器，疾病不画成技能剑或药瓶，灼烧不画成火龙／火焰喷射主动技能。不要把状态图标画成数值条、层数、计时器或血条底。不要重复同一种剪影、只换颜色冒充变体；同一组件的两个候选必须能由主轮廓区分。不要交叠、粘连、跨家族区域、裁断或伸到画布边。不要白底、彩色底、绘入像素的棋盘格、彩边、背景辉光、照片写实、仙侠、科幻霓虹、厚涂渐变、玩具塑料风或无意义碎像素噪点。
```

### 4.1.3 Full English positive (historical)

```text
Create one “visual design selection atlas” for the remaining combat HUD components, based on the user's confirmed project style and the supplied lightweight references. This is a selection board, not a finished production sprite atlas. Output one horizontal 1536x1024 PNG with genuine RGBA transparency. Arrange four component families in four separate regions, with exactly two side-by-side options inside each family, eight candidates in total. Each region contains only the two candidate icons, without backing plates, containers, frames, labels, grid lines, or text.

Reference 1 is a geometry-free color swatch derived from the approved six-frame HUD family. It only supplies near-black ink, dark iron, deep aged bronze, warm gold, and pale warm highlight color relationships. It does not supply metal brushwork, texture, lighting, icon style, button geometry, borders, or final component silhouettes. Follow the written visual direction for the remaining qualities; do not assume the flat swatch locks the full art style.

Reference 2 is the old equipment-reward chest placeholder. Its only role is semantic: both candidates in the upper-right family should read as a small equipment reward container. It is a low-resolution placeholder; do not copy its pixels, drawing style, or exact silhouette. Redraw two clearly different, readable small equipment-cache silhouettes in the new HUD family.

Define the disease candidates from the written “persistent abnormal status” category below; do not rely on weapon imagery to establish their identity.

For the Shadow Source region, use dark ink with a restrained violet energy accent as a visual proposal for this board. This is not a verified original-game Shadow Source shape or a final color rule.

Use one coherent high-definition pixel-art Three Kingdoms battle-UI visual family across the board: bold readable large forms, near-black/dark-ink bodies, restrained warm bronze/gold material accents, controlled highlights and edges. Do not copy any existing frame. Do not turn every icon into a button. Silhouette comes first; every option must remain legible and distinct at 48px. Avoid micro-engraving and photoreal textures that reduce the icon to shiny noise. All eight are lightweight, frameless resource/status symbols. Their object pixels may be opaque; the area around each object is genuinely transparent.

There are exactly four family regions, using a top-left origin and exclusive right/bottom edges. Each family region is 768x512 with a 32px internal safe margin. Every option must fit completely inside its own subregion with clear transparent separation.

UPPER-LEFT REGION [0,0,768,512): Shadow Source resource identity, exactly two options.
S-A, left: one asymmetrical, compact dark-ink energy mark with a distinct opening and dominant direction. At most one restrained dark-violet/violet fissure appears inside it. No bead, metal rim, or button backing.
S-B, right: one tilted, broken-edged, substantial dark-energy shard; violet appears only through its break. Read it as a standalone resource symbol, not a jewel, projectile, flame skill, or interactive control.
Both represent “the Shadow Source resource”; neither states its amount, progress, spending, or acquisition rule.

UPPER-RIGHT REGION [768,0,1536,512): equipment-pending reward identity, exactly two options.
R-A, left: a low, wide equipment coffer with a readable lid and a few restrained clasps; keep its whole body legible at small size and do not show any specific equipment inside.
R-B, right: a taller, narrow equipment-reward case with a visibly different strap/latch arrangement; make its outer silhouette clearly different from R-A while still readable as one collectible small equipment cache.
Neither option contains a player, coin, exploding sparkle, number, label, or quality marker. The chest is only an identification proposal, not a declaration that the current placeholder has been replaced.

LOWER-LEFT REGION [0,512,768,1024): disease status identity, exactly two options.
D-A, left: one damaged, asymmetrical liquid/drop-shaped abnormal-status symbol, with one restrained violet infected notch. It reads as a status mark, not a potion item.
D-B, right: one compact disease core with a few connected spore marks forming a single silhouette, clearly different from D-A. All marks remain connected as one icon, not scattered separate particles.
Both options share the same violet semantic cue; color alone cannot distinguish them. These are visual alternatives and do not decide that the project's programmatic disease bar must be replaced by an icon.

LOWER-RIGHT REGION [768,512,1536,1024): burn status identity, exactly two options.
B-A, left: one compact, short upward-tapering ember/flame mark, with no flame trail or explosion.
B-B, right: one dark charred fragment with a restrained red hot fissure and one tiny ember; its silhouette is clearly different from B-A.
Both options share the same dark-red/ember-red semantic cue. They only identify a burning status; they are not fire abilities and do not depict damage values or duration.

Family and option placement is only an atlas layout. The six HUD frames and old assets do not define the screen layout. Keep wide transparent gutters between families and options. All shapes are complete, separate, non-touching, and inside their own region. Draw exactly one icon per named option; no third variation, sample button, or extra status.

Do not draw quadrant dividers, titles, numbering, letters, callouts, measurements, numbers, or watermark in the returned PNG; S-A and similar identifiers will be added only to a local review copy after generation. Outside the eight icons, the entire canvas is genuinely transparent. No floor, cast shadow, painted checkerboard, or complete game UI. This image is only for user comparison and does not establish a final Unity production sprite sheet or a runtime status-display decision.
```

### 4.1.4 Full English negative (historical)

```text
No button, button backing, skill frame, equipment slot, portrait frame, closed circle, spherical orb, jewelry or gemstone setting, heavy metal pedestal, text, numbers, badge, progress, cooldown, rune label, brand logo, divider, quadrant grid, numbering, watermark, complete HUD, or scenery background. Do not render Shadow Source as a violet sphere inside a gold metal ring, and do not put metal rims around all eight icons. No Shadow Source flame flight or orbit animation, fireball projectile, active-skill slash, explosion, or cast trajectory. Do not mix the four meanings: Shadow Source must not become a status/equipment button; the equipment reward must not become a coin chest or a specific weapon; disease must not become a skill sword or potion bottle; burn must not become a fire-dragon/jet skill. Do not draw status icons as gauges, stack counters, timers, or health-bar backings. Do not duplicate one silhouette and claim two variants by changing only its color; the two options of each family must have distinguishable main silhouettes. No touching, merging, cross-family overlap, clipping, or crossing canvas edges. No white or colored background, checkerboard painted into pixels, colored fringe, exterior glow, photorealism, xianxia motifs, sci-fi neon, painterly gradients, toy-plastic styling, or meaningless scattered pixel noise.
```

### 4.1.5 原始请求参数表（已执行的历史方案，不是新请求）

| 项目 | 实际执行值 |
|---|---|
| Endpoint / model | `POST https://api.muskapis.com/v1/images/edits`; `gpt-image-2.6-sunburst` |
| 输出 | `size=1536x1024`，`n=1`，返回一张 1536×1024 RGBA PNG |
| 质量／透明 | `quality=max`，`background=transparent`，`output_format=png` |
| 参考输入 | `image[]` 2 张：680-byte 纯色色板、332-byte 宝箱占位图；multipart body 共 9,373 bytes。无第一批真实风格参考 |
| `input_fidelity` | omitted |
| Prompt | 实际英文正向 + 空行 + 英文负面，全文存于同目录 `remaining_ui_selection_board_v1.prompt.en.txt`；本节中英文文本是审阅记录 |
| 请求结果 | HTTP 200；request id `20261128043017554208889c9IRGDX1`；未自动重试；结果见同目录 `request.json`、`result.json` 和原图 |
| 批准依据 | 用户 2026-11-27：“根据交接文档内容发起生图” |
| 保存目录 | `_art_process/Authoring/combat_hud_p0/remaining_ui_selection_board_v1/` |

以下记录用于追溯已执行请求；未来生图须重新准备风格参考和双语 prompt 并另行审批。

## 5. 当前功能组图工作流建议（功能和批次数量待逐批冻结）

1. **旧 V1 HUD 美术原则上不采纳，保留用户选定的单项例外**：G1、六框体、G5 v1 与四家族板整体只留审计；用户指定四家族板下排左数第三个火焰为暗源图标，该单项作为当前选款，其余旧候选不恢复。
2. **以专属概念图为当前唯一 HUD 视觉主参考**：每个功能批次都明确引用它；不得借旧 V1 图“统一风格”。
3. **按功能做完整模块组图**：主动技能槽、头像／大招、经验入口、饰品槽、待选装备、玩家生命、暗源、Boss、普通敌人与状态／Buff、暂停／防御等按 §3.2 路线审阅。每个模块中需要的底／承托、边框和固定符号共同构思；不能推断所有模块均需新资产，不能将建议数量或画幅视为已批准。
4. **再按像素预算合批**：以设备目标显示像素、画布安全区、自然比例及候选数计算可共图模块。不同尺寸或横条若挤占小件像素，可拆为关联子批；功能组不等于必须一功能调用一次。单张总图可用于概览，但不能只凭总图尺寸保证生产清晰度。
5. **旧候选板的边界**：`remaining_ui_selection_board_v1` 整板仍未通过；仅下排从左数第三个火焰被用户选作暗源图标。该选择不自动授权裁切、修补、导入或采用其他元素。
6. **审批逐批进行**：每个真实图像批次均另交参考顺序／职责、完整中英正负面词、尺寸／质量／透明参数和验收标准，得到明确批准后才调用；本方案不是调用授权。

## 6. 请求体与会话纪律

- 必读 `skill/session-image-payload-discipline.md`，事故区别另见 `memory/known-issues.md` §8。本项目 128 MB 的事故是聊天历史里图片 base64 累积引起，不等同于图像接口 multipart 上传本身。
- 不要重新读取或使用已经弃用的 V1 产出当参考；如需核实审计记录，只查清单与 SHA。新图像请求必须使用本批新批准的真实输入，不打印 base64 或完整 multipart。
- 未来获批的 `image[]` 必须由本地脚本直接读取**新批准的实际输入文件**上传，不能沿用 §2 的历史组合；不要输出 base64、完整 multipart、完整服务响应／签名URL或大图片二进制到会话。上传前实测字节、SHA、图片数量、顺序和**该批实际批准的**背景 / `output_format` 等字段是否真的进 multipart；不能把旧版 `background=transparent` 当作当前 B01 审阅板的参数。
- 单会话保守图片源≤30 MB；若逼近20 MiB，先作文字交接。聊天请求明确 413 或 `request body exceeds 128 MB`，不要在原会话重试，开不恢复图片历史的新会话；这是预防聊天崩溃。API POST 超时是另一种异常，不能因聊天没超限就盲目重发。
- 每一张新图的生成，均需展示这一批实际中英 prompt、实际上传的参考职责和参数，等待用户本轮明确批准；目前方案文档、用户选四类范围、看到色板／预览都**不是**收费生成批准。

## 7. 新对话接续指令

```text
请先阅读 `plan/combat-hud-remaining-ui-selection-atlas-handoff-20261127.md`、`plan/combat-hud-remaining-elements-generation-plan-20261127.md`、`plan/combat-hud-six-frame-atlas-generation-handoff-20261127.md`、`skill/session-image-payload-discipline.md` 和 `memory/user-preference.md`。

B01 技能图标和 B05 饰品槽方向已验收；B02 防御／暂停文档版已选择上排左暂停、下排左防御。头像／大招与经验球的左侧组件款式方向已选择，但其比较板不作为生产素材；经验球液面暂缓决定。对应记录见 `plan/combat-hud-portrait-experience-style-selection-handoff-20261128.md`。**暗源图标取四类组图下排从左数第三个火焰，虽原标灼烧候选，现以用户指定的暗源用途为准**，未裁切或部署。生命值等条拟按轻装饰风重新生成完整模块，提示词和参数须先审阅批准。

当前不自动生成、改图、裁切／抠图或导入 Unity。任何新一轮生图仍须先呈交完整提示词、参考职责和参数并获明确批准。
```
