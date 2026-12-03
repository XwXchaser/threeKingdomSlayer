---
id: kd_10fad963-be6d-4cf0-9a1b-cd3e8ea0c2a5
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 战斗 HUD 参考比例校正与头像侧条生成方案（2026-12-02）

> **实施状态｜2026-12-02**：用户选择“轮廓热区”。底部布局代码已完整编译；6 个场景外框与头像／两武装的热区已接线并保存至 `Assets/Scenes/Battle.scene`，保存前将原 dirty 内存现场另存为 `Library/Locus/tmp/hud_reference_remeasure_20261202/Battle_user_live_before_play.unity`。经独立 Preview Scene 从磁盘重新读取并确认 3 个热区组件与 6 个外壳；Play Mode 以临时显示战斗 HUD 进行射线、空槽、装备和冷却检查。**用户实机体验和不同分辨率／安全区未验收。** 头像侧条仍仅为待审方案，未发起生图或改头像框。

## 1. 参考与比例定位

- 用户确认的 HUD 布局／画风权威为 `_art_process/Authoring/combat_hud_concept_v1/combat_hud_concept_v1.png`，1024×1536 RGB，SHA-256 `d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0`。
- 实际观察：左下头像上方为经验球，右上两枚武装按钮形成斜列；右侧为饰品排、其下为血条；防御在上方中间。参考图是 **2:3**，游戏常见为 **9:16 / 1:2**，不能在同时保持圆形与整屏画幅时让所有点无损逐像素匹配。
- 本次暂按“**参考图宽度等比例 → 游戏安全区宽度；底部 HUD 自安全区底部锚定；多出的高度留给战场**”执行。此方法保持槽体圆形和组内相对比例：`xDesign = xReference * 960/1024`，`yDesign = (1536-yReference) * 960/1024`。暂停/Boss 顶部不属于本次反馈，不改。
- 旧布局将 y 距底先按 1920/1536=1.25 转成设计单位，然后运行时按 `safeWidth/960` 再缩放；在 1080×1920 基准下，视觉组的距底高度约为本次宽度同比映射的 1.33 倍。
- 未凭相似图片替换参考、未在对话反复上传原图；临时核对图在 `Library/Locus/tmp/hud_reference_remeasure_20261202/`，不属于最终素材。

## 2. 本轮修改及范围

修改 `Assets/Scripts/UI/CombatHudResponsiveLayout.cs` 的底部设计坐标，保持同一响应式驱动、现有 `_externalSlotLayout` 和引用；各对象尺寸均保持等比，不改 QTE 对象或战斗数值。暂定目标：

| 对象 | 参考图中心（1024×1536，左上原点） | 设计中心（距安全区左下，960 设计宽） | 设计 Rect 尺寸 | 说明 |
|---|---:|---:|---:|---|
| 武装 1 | 约 (256,1140) | (240,371.25) | 121² | 参考圆轮廓直径约 118px；新素材 Alpha>8 主体宽约 91.2% 画布 |
| 武装 2 | 约 (338,1243) | (316.88,274.69) | 130² | 参考直径约 128px；四周装饰和圆环有不确定性 |
| 饰品 1/2/3/4 | 约 (498/627/751/883,1282) | (466.9/587.8/704.1/827.8,238.13) | 107² | 参考框约 108px；4 个位置并不意味着初始开放 4 槽 |
| 头像／大招 | 约 (170,1362) | (159.4,163.1) | 210² | 现用旧头像 Sprite，尺寸仍以旧视觉占位；新头像框未验收／未部署 |
| 经验球 | 约 (98,1196) | (91.9,318.75) | 100² | 外环已验收但尚未部署；液体未定 |
| 防御 | 约 (512,1032) | (480,472.5) | 150² | 参考约 160px 圆，当前防御 Sprite 主体约占 94% |
| 血条 | 沿用现有横向参数 | (608,135.75) | 647×59 | 仅随底部组合降低，素材与数值行为未改 |

上述位置部分来自旧可靠脚本拟合，部分由当前参考局部图人工量取，均为待验收近似值。最终以用户的视觉判断为准；**不能把参考图的示例技能、饰品内容、数字、品质色当成实际功能数据**。

为减少新外壳透明留白与旧 Frame 固定 +4 的误差，场景实例 `ItemSlot_0..1` 和 `PassiveSkills/Slot_0..3` 的 `ButtonFrame.sizeDelta` 从 `(4,4)` 设为 `(0,0)`；`ApprovedSlotShell` 与按它开口制作的技术遮罩、按钮面保持同画布一致。图标锚点保持已有布局，原四个 `ButtonFrame` 以外的未解锁主动槽位置／美术不擅自重配。

## 3. 交互与持久化验证

- 用户明确选择**轮廓热区**：保留参考比例和视觉位置，排除外形外的透明矩形角，但头像／武装的主体内部区域保持可点击。
- 新增 `Assets/Scripts/UI/HudSilhouetteRaycastFilter.cs`，组件内保存可从 Inspector 追踪的轮廓 Sprite、目标 Rect 和烘焙的位图行；不要求运行时纹理 Read/Write、不用 `Resources.Load` 或对象名查找。对应热区 Sprite：`Assets/Sprites/UI/Combat/hud_hitshape_portrait_v1.png`、`Assets/Sprites/UI/Combat/hud_hitshape_skill_v1.png`；分别取当前旧头像主体与已验收技能外框的最大连通主体，填充中间开口，再按 4×4 / 8×8 原像素保守并集压缩到 100² / 128²。**不是把头像帧本身重绘或覆盖。**
- 过滤器挂在头像根和两个武装槽根，覆盖运行时会启用的子图标射线。编辑态通过 `GraphicRaycaster` 实测三个按钮中心和各自四个中边点可命中、四角被排除，各 9/9；旧矩形重叠点 `(290,267)` 与 `(310,360)` 均不再命中相关按钮。对涉及区域以 2 屏幕像素步长采样，三个热区的多重命中为 0；**不能把该采样误写成全分辨率、所有设备或用户触控实测**。
- Play Mode 下临时显示 HUD 而不推进路线/修改存档，验证空槽禁用、装备后 `EventSystem.RaycastAll` 命中 `Icon` / `ButtonFrame`、冷却和技能列表刷新保持原表现；临时测试数据、HUD 可见状态已还原。未实际施放技能、未测 QTE 或真实触屏。
- 场景本来 dirty；先 `SaveScene(..., saveAsCopy:true)` 留完整当前内存副本，再保存原场景并在独立 Preview Scene 回读。期间保留已有并行无尽装备池引用和场景数据；已回到 Edit Mode。后续开发仍需核对最新 scene dirty 状态。
- 参考图宽度归一化、底部锚定的 1080×1920 模拟对比图：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\Library\Locus\tmp\hud_reference_remeasure_20261202\revised_same_width_bottom_compare.png`；这是临时显示 HUD 的模拟，不是正式战斗截图，不代表用户验收。未测其他分辨率、安全区或真机。

## 4. 下一项 UI：头像／大招右侧充能层与底轨

### 4.1 现状及原则

- 用户纠正：**头像中央必须留给人物头像；大招充能为头像右侧的红色弧形条**。旧 `portrait_fill_v1_derived` 从头像开口派生，错误，不可部署。
- 当前外框候选：`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\portrait_frame\combat_hud_portrait_frame_v1.png`，1024² RGBA，SHA-256 `1ac4afb8498099668f9b2d1d3f80faa333adf299f5f1e7f3e5e8107885ce45b8`。此件**尚未目视验收**，且红色部分已画入右侧底轨；不能直接当动态底轨。
- 建议先生成 **1 张完整静态框/空底轨候选**：以此现有候选为唯一图像参考，移除右侧烘焙红色，补齐同形的暗色空槽，中央头像区域依旧透明。外框与暗底轨为一个静态件；这样在 0% 时也不会残留固定红色。
- 之后再决定右侧红色填充图层的制作（本地派生或单独生成），并用该新底轨/外框作对位。用户先验收静态件后才准备第二次请求；由于模型无法保证图层像素级对位，最终还需检查 0% / 50% / 100% 的叠合及裁剪。
- 现有工程 `UltFill` 是竖直自下往上填充；此方案不改变现有大招逻辑、头像图、经验球或 UI，实际接入需另行确认。**本次只生成静态空轨与外框，不画填充红色、不画头像。**

### 4.2 唯一参考及职责

`H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\portrait_frame\combat_hud_portrait_frame_v1.png`

- 1024×1024 PNG RGBA，SHA-256 `1ac4afb8498099668f9b2d1d3f80faa333adf299f5f1e7f3e5e8107885ce45b8`。
- 职责：锁定这张头像框候选的轮廓、大小、位置、材质与右侧轨道的路径；仅对右侧红色充能部位做删除与暗底补全。其本身尚未验收，用户可审这次结果；不因此将旧错误派生填充或任何头像/经验球整体组合视为通过。
- 当前 HUD 整屏概念图仍是画风与布局权威，但本次不额外上传它；不上传旧玩家头像或其他 HUD 项目。每次 API 调用仅上传该参考一次，不把图像读入对话。

### 4.3 中文正向

```text
使用图1作为唯一图像参考，制作一件头像按钮的静态外框和空充能底轨透明素材。这是对现有外框的局部编辑，不是重新设计：尽可能保持图1的画布、外框轮廓、大小、位置、朝向、金属边缘、装饰、配色以及右侧弧形轨道的走向和连接关系。

只移除右侧弧形轨道内已经画出的红色充能部分，并将这段恢复成与同一轨道未充能部分连续的暗色底轨。轨道的起点、终点、宽度和整体形状与图1保持一致；整条轨道应表现为空轨，不含任何固定进度。不要移除轨道本身，不要改变外框。

中央区域是真正透明的头像开口，保留给未来单独放置人物头像，不画人物、填充底色或任何图形。输出完整的一件静态外框与空底轨，组件以外也保持真实透明；不要绘制经验球、第二个槽、文字或数字。
```

### 4.4 中文负向

```text
右侧红色充能、固定进度、红色残影、中央头像、人物、头像开口的填充色块、液面、经验球、第二条轨道、缺失或断开的轨道、改变画布位置、改变框体轮廓和装饰、额外组件、多个方案、文字、数字、百分比、倾斜透视、裁切、地面投影、外发光、彩色背景、棋盘格、水印、模糊、噪点、塑料质感。
```

### 4.5 English positive

```text
Use image 1 as the sole image reference to create a transparent static portrait-button frame with an empty ultimate-charge track. This is a local edit of the existing frame, not a redesign: preserve image 1's canvas, frame silhouette, size, position, orientation, metal edging, ornaments, palette, and the path and connections of the curved track on the right as closely as practical.

Remove only the red charge already painted inside the right-side curved track, and reconstruct that segment as a continuous dark empty track matching the existing unfilled part of the same track. Keep its start, end, width, and overall shape consistent with image 1. The entire track must appear empty, with no fixed progress. Do not remove the track itself or change the frame.

The central region is a genuinely transparent portrait opening for a separately added character portrait: draw no person, backing fill, or symbol there. Output one complete static frame with its empty track, genuinely transparent outside the assembly as well. Do not draw an experience orb, a second slot, text, or numbers.
```

### 4.6 English negative

```text
red charge on the right track, fixed progress, red residue, portrait in the center, person, fill block in the portrait opening, liquid surface, experience orb, second track, missing or broken track, changed canvas placement, changed frame silhouette or ornaments, extra components, multiple alternatives, text, numbers, percentage, tilted perspective, cropped subject, ground shadow, outer glow, colored background, checkerboard, watermark, blur, noise, plastic material.
```

### 4.7 请求参数与审批边界

| 项目 | 提案 |
|---|---|
| 请求 | `POST https://api.muskapis.com/v1/images/edits`，`gpt-image-2.6-sunburst` |
| 输入 | §4.2 的头像外框候选 1 张；提交前核对 SHA-256 |
| 输出 | `1024x1024`，`quality=max`，`background=transparent`，`output_format=png`，`n=1`；不发送 `input_fidelity` |
| 次数 | 一次；失败不自动重试、不变更提示词或参考图 |
| 目录（拟） | 候选 `H:\Project\threeKingdomSlayer\threeKingdomSlayer\_art_process\Authoring\combat_hud_transparent_v1\portrait_empty_track_v1\`；审计 `C:\Users\Administrator\Pictures\gptGen\combat_hud_transparent_v1\portrait_empty_track_v1\`；先检查不存在、不得覆盖 |
| 技术验收 | PNG / Alpha / 四角及头像开口透明；不应有红色残留；右侧轨道连续；比较外框主体位置、尺度与原参考（图生图不保证逐像素不变）；用户目视决定是否通过 |
| 范围 | 本批准仅指 1 张候选；红色动态填充、内底、Unity 导入／接线与实际战斗验收均不自动执行 |

## 5. 待用户决定

1. 轮廓热区已按用户选择接入；请用户在真实战斗、常用手机比例上验收视觉尺寸与触控体验。
2. 审阅 §4 的完整中英文词、单张参考和参数；仅在明确批准后提交一次生成。
