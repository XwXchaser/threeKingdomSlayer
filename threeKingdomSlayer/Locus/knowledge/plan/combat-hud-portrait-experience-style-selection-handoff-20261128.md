---
id: kd_8335741d-931e-48ff-a987-6ffef6eb90ec
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 头像框与经验球组件款式选择交接

> 状态：**左右组件款式方向已选择；不代表两张整图作为整体组合验收或生产素材。** 用户确认头像／大招组件采用头像比较图左侧款式，经验球采用经验球比较图左侧款式；经验球液体／液面效果暂不定。两张比较图均不裁切、不抠图、不直接导入 Unity。
>
> 本文同时保留一张错误组合返回图及原提示词作为失败审计；该错误图不改变上述两个组件款式选择，也不可作为新组合方案参考。

## 1. 当前款式选择

| 功能组件 | 左侧款式来源 | 已确认范围 | 未确认／后续事项 |
|---|---|---|---|
| 头像／大招组件 | `C:/Users/Administrator/Pictures/gptGen/combat_hud_ultimate_portrait_button_v1.png` | 仅选择该比较板左侧头像框造型作为头像／大招组件的视觉方向。 | 整张比较板不通过为头像框＋经验球的整体组合；其中红色充能弧与头像的最终组合方式不得从失败图推断。 |
| 经验球组件 | `C:/Users/Administrator/Pictures/gptGen/combat_hud_b04_experience_orb_liquid_v2.png` | 仅选择该比较板左侧球体外壳、承托和角标关系作为经验球组件的视觉方向。 | **球内液体／液面表现暂不定，后续再讨论。** 不沿该图冻结填充造型或固定进度状态。 |

两张输入均为 `1024×1024`、8-bit RGB 的不透明比较板，不是独立透明 Sprite。当前战斗 HUD 的整体布局与画风仍以 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png` 为唯一权威；选择局部组件方向不等于将比较板提升为新风格参考。

## 2. 错误组合返回物（不验收，留作失败审计）

### 2.1 用户反馈与返回物事实

- 返回物：`C:/Users/Administrator/Pictures/gptGen/combat_hud_ultimate_portrait_button_v1.png`，1024×1024、8-bit RGB、1,097,572 bytes，SHA-256 `6902ad5c1ec49144a39747ba302e000c7c64b66836a9a18e12f9ec58ee88bf64`。
- 用户反馈这张**整体组合图完全不符合需求**：内容被拆开，根本看不出头像框和经验球。回读图像可见它是两枚空头像框加红色侧弧，而非用户要的头像框与经验球整体组合。该失败结论针对整张组合方案，不覆盖用户随后明确选择的左侧头像框组件款式方向。
- 只保留失败记录；不据此重试、改图、裁切、抠图或导入。错误提示词在本文件 §2.3–§2.6，禁止复用。

### 2.1.1 当时误设的目标（仅审计）

每个候选都是一枚**头像底框与大招充能一体化的完整按钮**，不是头像底框一件加充能轨道一件。头像内容区留空，供以后放置可替换头像；不得出现真实或虚构人物、脸、头盔、剪影、肖像照片／插画或人物占位。

在头像内容区右侧、沿按钮边缘设置一段弯曲窄充能轨道。暗色底轨和红色充能图形属于同一段轨道；红色从轨道底部向上显露。轨道应从按钮外框／承托结构自然延续或嵌合，形状、边缘和材质连续，读作同一控件的功能区，不是独立附件。审阅状态显示部分充能：轨道下段为红色、上段仍为暗色；不显示数值或百分比。

审阅板左右各一枚完整按钮，共两种造型；两款在整体轮廓或承托结构上有可辨差异，但都保持相同的一体化侧轨充能关系，并属于同一套 HUD。正视、大小接近、完整留在画布内，彼此留有间隔。不得展示单独底框、单独轨道、图层拆分或拆解图。

### 2.2 错误方案的旧输入、提示词目标与参数（仅审计）

- 唯一图像参考：`_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`。职责是提供战斗 HUD 整体画风、材质语言，以及头像大招按钮在 HUD 中的功能位置和视觉层级；不照搬参考图中的人物、具体头像框或装饰，也不复制整屏战场。
- 已核实的运行时形态：`Assets/Prefabs/UI/HeroHUD_Zhangfei.prefab` 中 `UltPortraitButton` 有 `UltBase`、`UltFill` 与 `Head` 图层；`UltimateButtonUI` 将 `UltFill` 配置为 `Image.Type.Filled`、`Vertical`、`Bottom`，按 `UltimateSystem.EnergyPercent` 更新。现有底轨与红色充能图位于头像窗外侧的窄弯轨道上，红色自下向上显露。本次仅将这一功能关系作为设计约束，不生成就绪动画或运行时图层。
- 旧提示词提案：单图编辑，`POST /v1/images/edits`；此参数记录只供追溯，不可据此生成。
- 旧参数记录：`gpt-image-2.6-sunburst`、`quality=max`、不发送 `input_fidelity`、`1024×1024`、`n=1`、PNG、不透明审阅板；仅为已否决方案的记录，不是现行调用参数。
- 已生成但被否决的返回物：`C:/Users/Administrator/Pictures/gptGen/combat_hud_ultimate_portrait_button_v1.png`，1024×1024、8-bit RGB、1,097,572 bytes。用户反馈该图完全不符合需求，内容被拆开且看不出头像框和经验球；回读图片所见是两款空头像框及右侧红色弧轨。**不验收、不自动重试。**

### 2.3 错误方案原始中文正向提示词（仅审计，不复用）

```text
请使用唯一附带的战斗 HUD 概念图，制作一张“大招头像按钮”的造型比较图。这是一张供选择设计方向的审阅图，不是生产素材图集。

画面左右各展示一枚完整的大招头像按钮，共两种设计方案。每枚按钮都应正面朝向观察者，大小相近，完整留在画布内；两枚按钮之间留出清楚间隔。

参考图只用于提供当前战斗 HUD 的整体画风、材质语言，以及头像大招按钮在界面中的功能位置和视觉层级。参考其墨色笔触、厚重克制的金属边缘、暖色金属点缀和高清像素化三国战场 UI 气质。重新设计按钮造型，不描摹参考图中的人物、具体头像框或装饰，也不重画整屏战场。

每枚候选都是一枚完整的一体化按钮：头像底框、承托结构和大招充能轨道共同构成一个控件，不能拆成两个对象或展示零件图。

按钮中心是留给玩家头像的内容区，保持空白，不画任何人物、脸、头盔、剪影或人物占位。内容区应有足够清楚的空间，供未来放置可替换的头像；但按钮不能因此变成没有充能功能的普通空框。

在头像内容区右侧，沿按钮边缘设计一段弯曲的窄充能轨道。轨道从按钮外框或承托结构自然延续或嵌合，边缘、材质与结构连续，使它看起来就是按钮的一部分，而不是贴在旁边的独立附件。

轨道具有暗色底轨和红色大招充能。请在两枚完整按钮上都展示部分充能状态：红色从轨道底部向上显露，轨道上段仍为暗色。不要标注具体数值或百分比。充能轨道只是一段侧弧，不是环绕头像的完整充能圆环，也不覆盖头像内容区。

两款按钮在整体外轮廓或承托结构上有明显差别，不只是换色或增减细小纹样；两款都属于同一套 HUD，并保持相同的大招充能功能。控制装饰密度，让按钮轮廓、头像区和充能状态在手机屏幕尺寸下仍然清楚。

使用干净、均匀的中性暗色审阅板背景，该背景不是按钮的一部分。采用 1024×1024 方形版面，左右各一枚完整按钮，留足边距，不接触、不裁切。不要标题、标签、文字、数字、格线、水印或其他 HUD 控件。
```

### 2.4 错误方案原始中文负面约束（仅审计，不复用）

```text
不要画人物、角色头像、脸、头盔、剪影、武将肖像、照片或任何人物占位。

不要把按钮拆成头像框和充能轨道两个独立对象，不要画零件图或拆解图。不要省略大招充能，不要将轨道弱化成纯装饰线或画成与按钮分离的附件。

不要把充能画成环绕头像的完整圆环、径向扫弧、覆盖头像区的整片填充、液面或外置长条。不要显示具体充能数值、百分比、文字、就绪火焰、脉冲或动画分镜。

不要增加第三款、其他 HUD 控件、标题、标签、编号、水印或说明文字。两款不要只通过换色或微小纹样区分。

避免过密微刻线、过亮金属、霓虹、科幻或仙侠装饰、软塑料、摄影写实、噪点纹理和影响小尺寸辨识的繁杂细节。不要倾斜透视、手机模型、游戏截图或棋盘格背景。
```

### 2.5 错误方案原始英文正向提示词（仅审计，不复用）

```text
Using the single attached combat HUD concept image, create a design-comparison board for an Ultimate Portrait Button. This is a review sheet for choosing a design direction, not a production sprite atlas.

Show exactly two complete Ultimate portrait buttons, one on the left and one on the right. Both should face the viewer straight on, be similarly scaled, remain fully inside the canvas, and be clearly separated.

Use the reference only for the overall combat HUD art direction and material language, and for the approximate functional placement and visual hierarchy of the portrait/Ultimate button. Refer to its dark ink-brush treatment, restrained weighty metal edges, warm metallic accents, and high-detail pixel-art Three Kingdoms battlefield UI atmosphere. Redesign the button; do not trace the reference character, exact portrait-frame shape, or ornament, and do not redraw the full battlefield.

Each option must be one complete, integrated button. The portrait frame, supporting structure, and Ultimate-charge rail belong to the same control. Do not separate them into individual objects or show an exploded construction view.

Leave the central portrait-content area empty for a replaceable player portrait. Do not draw a person, face, helmet, silhouette, or any character placeholder. Keep the portrait area clearly usable for future content, but do not turn the button into an ordinary empty frame without a visible charge function.

Place one narrow curved charge rail along the right side of the portrait-content area, following the button edge. The rail should naturally continue from or interlock with the outer frame/support, with continuous edges, materials, and structure. It must read as a built-in part of the same button, not as a detached attachment.

The rail has a dark base track and red Ultimate charge. Show a partial-charge state on both complete buttons: red is revealed upward from the bottom of the rail, while the upper portion remains dark. Do not show a specific value or percentage. The charge rail is one curved side segment, not a full charging ring around the portrait and not a fill covering the portrait area.

Make the two button designs visibly different in overall silhouette or supporting structure, not merely in color or tiny ornament. Both should belong to the same HUD family and retain the same charge function. Keep ornament controlled so the button silhouette, portrait area, and charge state remain readable at mobile-screen size.

Place both buttons on a clean, uniform neutral-dark review-board background that is not part of the buttons. Use a 1024x1024 square composition, one complete button per side, with generous margins; no touching or cropping. No title, labels, text, numbers, grid lines, watermark, or other HUD controls.
```

### 2.6 错误方案原始英文负面约束（仅审计，不复用）

```text
Do not draw people, character portraits, faces, helmets, silhouettes, warrior portraits, photographs, or any character placeholder.

Do not split a button into separate portrait-frame and charge-rail objects. Do not show parts sheets or exploded views. Do not omit the Ultimate charge, reduce the rail to a decorative line, or make it look like an attachment detached from the button.

Do not replace the charge rail with a complete ring around the portrait, a radial sweep, a fill covering the portrait area, liquid, or a detached external bar. Do not show a specific charge value, percentage, text, ready flames, pulses, or animation frames.

Do not add a third option, other HUD controls, titles, labels, numbers, watermarks, or explanatory text. The two options must not differ only in color or tiny ornament.

Avoid dense micro-engraving, excessive metal highlights, neon, sci-fi or xianxia ornament, soft plastic, photorealism, noisy textures, and detail that harms readability at small sizes. No tilted perspective, phone mockup, gameplay screenshot, or checkerboard background.
```

### 2.7 失败原因与当前边界

1. 错误方案把头像内容区规定为空，并将目标锁定为空头像框＋红色大招充能弧；生成物没有表现头像框与经验球的整体组合，用户明确不接受。
2. 该失败不撤销用户对两张不同比较图中**左侧组件款式**的明确选择：头像／大招组件取错误组合图左侧款式作局部造型方向；经验球组件取 `combat_hud_b04_experience_orb_liquid_v2.png` 左侧外壳／承托／角标方向。经验球液面未定。
3. 两款式选择不是整图组合通过、生产 Sprite 验收或 Unity 部署授权。不得从失败组合图推断正确拼接、充能与经验液面的关系。
4. 后续围绕已选头像框组件款式与已选经验球外壳／承托款式分别讨论；经验球液面另行决定。未获新一轮明确授权前，不再生图、改图、裁切／抠图或修改 Unity。

