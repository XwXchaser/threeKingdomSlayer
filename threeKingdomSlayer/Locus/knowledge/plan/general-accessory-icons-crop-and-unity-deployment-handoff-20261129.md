---
id: kd_9207db0e-3c7b-4fd0-97a8-75dd41240a80
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 泛用饰品图标｜已验收三组图裁切与 Unity 部署交接

> **状态（2026-11-29 更新）：已由后续会话执行完毕——12 张 PNG 已裁切、导入 Unity、12 处 `icon` 已接线并通过回读验证。执行证据见 §7。** 原方案（§2–§5）保留为本次执行的口径与复核依据。
>
> 这是饰品内容图的独立交接，**不属于 BattleHUD 生成、HUD 槽体或布局任务，不得并入任何 BattleHUD 生成文档**。首批试做图 `_art_process/Authoring/accessory_icons_b1/` 已被否决；它不计入这 12 件，不可用作裁切输入或部署素材。

## 1. 数量结论与当前状态

当前饰品定义为 12 件，已通过并保留原始组图的也是 3 张 × 4 件 = 12 件；**没有尚未生成的饰品图标组**。对应原图都已找到并检查为 1536×1024 RGBA PNG。PNG 的 Color Type 为 6；Alpha 最大值 254 是已有输出记录，不需也不应强制改为 255。

Unity live Editor 只读检查结果：`Assets/ScriptableObjects/Equipment/Accessories/` 下这 12 个 `AccessoryDefinition.icon` 当前**全为 None**。因此图像美术验收已完成，但资产裁切、Unity Sprite 导入和 12 处 Icon 引用接线仍待部署。

| 组 | 已验收内容（来源格位顺序：左上、右上、左下、右下） | 原始 PNG | SHA-256 |
|---|---|---|---|
| 首批正式四件 | 熏炉、木人偶、记功木牍、披风 | `_art_process/Authoring/accessory_icons_four_grid/accessory_icons_four_grid_v1.raw.png` | `08aab1335168d1d93e73cb8840ff27eb19ad9455ac16cbfb4cb7ca15dabe2a7f` |
| 组图 A | 滴漏／水钟、嵌伤甲片、炼狱导管、精密手镯 | `_art_process/Authoring/accessory_icons_group_a/accessory_icons_group_a_v1.raw.png` | `d32f2c3eaa02887fc31dd335d1ae59c6096b8529370be5619bcc174a3810a255` |
| 组图 B | 霸王手镯、单刃挂件、胸肩护甲、皮革护腕 | `_art_process/Authoring/accessory_icons_group_b/accessory_icons_group_b_v1.raw.png` | `92ed606b1d11f3be8b623c1988e1410be7b615845a7c5a1d5221b3b841fa4e57` |

每个来源目录都还保留 prompt、request、redacted response、result 与深／浅底预览；这些是审计材料。**只从表中的 `.raw.png` 裁切**；不要用 preview（预览合成底）、旧 B1 被否决图、HUD 概念图或 B05 槽体图。

## 2. 12 件资产映射与输出文件名

建议在 `Assets/Sprites/Accessories/Icons/` 下为每件输出独立 PNG，文件名沿用资产文件 stem，避免手工翻译或歧义：

| 源组／格位 | 饰品 | AccessoryDefinition | 建议输出 Sprite |
|---|---|---|---|
| 四件组 左上 | 持续伤害护符／青铜熏炉 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_DotCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_DotCharm.png` |
| 四件组 右上 | 防身护符／木人偶 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_ReviveCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_ReviveCharm.png` |
| 四件组 左下 | 升级护符／记功木牍 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_ExpCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_ExpCharm.png` |
| 四件组 右下 | 无伤护符／朱红披风 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_FullHealthCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_FullHealthCharm.png` |
| A 左上 | 冷却护符／滴漏 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_CooldownCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_CooldownCharm.png` |
| A 右上 | 嵌伤护符／凿伤冷铁甲片 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_ShredCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_ShredCharm.png` |
| A 左下 | 炼狱导管 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_InfernalConduit.asset` | `Assets/Sprites/Accessories/Icons/Accessory_InfernalConduit.png` |
| A 右下 | 精密手镯 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_PrecisionBracelet.asset` | `Assets/Sprites/Accessories/Icons/Accessory_PrecisionBracelet.png` |
| B 左上 | 霸王手镯 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_LifeToAttackBracelet.asset` | `Assets/Sprites/Accessories/Icons/Accessory_LifeToAttackBracelet.png` |
| B 右上 | 攻击护符／单刃挂件 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_AttackCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_AttackCharm.png` |
| B 左下 | 力士护符／墨绿护心甲 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_MaxHealthCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_MaxHealthCharm.png` |
| B 右下 | 狂战士护符／绑带战腕 | `Assets/ScriptableObjects/Equipment/Accessories/Accessory_BerserkCharm.asset` | `Assets/Sprites/Accessories/Icons/Accessory_BerserkCharm.png` |

新输出目录目前只是建议路径；执行 AI 应先检查实际存在状态，并在 Unity 中创建／导入目录与文件，让 Unity 生成 `.meta`，不要用普通文件操作伪造 GUID 或改写资产 YAML。

## 3. 实测 Alpha 框与建议裁切范围

### 3.1 坐标定义

下表“Alpha 前景框”以源图像 Alpha `> 8` 计算；“原图裁切框”使用 PNG / PIL 习惯：原点在左上，半开区间 `(left, top, right, bottom)`，右、下边界不包含在输出。普通边界预留约 16 px 透明安全边；靠近已测透明分隔带或画布边时，以分隔带为硬边界，宁可减少一侧透明余量，也不能吞入相邻格。

Alpha `> 8` 只用于检测主体可见边界和确认框是否截全，不作为像素抠图阈值。所有裁切必须原样保留框内 RGBA，包括 Alpha 1–8 的弱边缘；不得把 Alpha 二值化或清除框内半透明像素。

“Unity Sprite Rect”使用底左原点 `(x, y, width, height)`，可用于切片／验证参照；它等价于同一源图裁切的 Unity Rect 转换，不表示切片已执行。裁切后需核对实际预览；如果候选框误含邻格、裁掉必要像素，先停止并修订方案，不机械照表切入错误内容。

### 3.2 首批正式四件组图

源图：`_art_process/Authoring/accessory_icons_four_grid/accessory_icons_four_grid_v1.raw.png`，实测 Alpha `> 8` 前景框：TL `(206,30)–(597,500)`；TR `(1007,25)–(1262,508)`；BL `(146,563)–(633,992)`；BR `(844,542)–(1411,1001)`。全宽弱 Alpha／透明分隔带为 `y=509–541`：上排裁切止于 `bottom=542` 以保留带内原始 RGBA 边缘；下排裁切从各自安全框开始。逐格检查，不按 768×512 中线硬切。

| 格位／资产 | 原图裁切框 `(L,T,R,B)` | 输出尺寸 | Unity Rect `(x,y,w,h)` |
|---|---:|---:|---:|
| TL `Accessory_DotCharm` | `(190,14,614,542)` | 424×528 | `(190,482,424,528)` |
| TR `Accessory_ReviveCharm` | `(991,9,1279,542)` | 288×533 | `(991,482,288,533)` |
| BL `Accessory_ExpCharm` | `(130,547,650,1009)` | 520×462 | `(130,15,520,462)` |
| BR `Accessory_FullHealthCharm` | `(828,526,1428,1018)` | 600×492 | `(828,6,600,492)` |

### 3.3 组图 A

源图：`_art_process/Authoring/accessory_icons_group_a/accessory_icons_group_a_v1.raw.png`。A 组经实测的整幅完全透明分隔带：水平 `y=542–637`（含），垂直 `x=716–809`（含）。上排裁切框下界不得越过 `y=542`；下排从 `y=638` 开始。左列右缘限定在 `x=716`，右列左缘限定在 `x=810`。这样保留全部 `alpha>8` 前景，同时不把邻格或格间分隔带带入输出。

| 格位／资产 | 原图裁切框 `(L,T,R,B)` | 输出尺寸 | Unity Rect `(x,y,w,h)` |
|---|---:|---:|---:|
| TL `Accessory_CooldownCharm` | `(216,9,606,542)` | 390×533 | `(216,482,390,533)` |
| TR `Accessory_ShredCharm` | `(889,49,1379,538)` | 490×489 | `(889,486,490,489)` |
| BL `Accessory_InfernalConduit` | `(42,622,716,960)` | 674×338 | `(42,64,674,338)` |
| BR `Accessory_PrecisionBracelet` | `(810,650,1459,942)` | 649×292 | `(810,82,649,292)` |

### 3.4 组图 B

源图：`_art_process/Authoring/accessory_icons_group_b/accessory_icons_group_b_v1.raw.png`。实测全幅完全透明水平带为 `y=492–525`；没有贯穿全高的完全透明中央列，因为底部护甲的少数高 Alpha 像素延伸到 `x=783`，所以不要以 `x=768` 为唯一裁边。

| 格位／资产 | 原图裁切框 `(L,T,R,B)` | 输出尺寸 | Unity Rect `(x,y,w,h)` |
|---|---:|---:|---:|
| TL `Accessory_LifeToAttackBracelet` | `(138,46,703,465)` | 565×419 | `(138,559,565,419)` |
| TR `Accessory_AttackCharm` | `(900,39,1392,508)` | 492×469 | `(900,516,492,469)` |
| BL `Accessory_MaxHealthCharm` | `(44,527,800,985)` | 756×458 | `(44,39,756,458)` |
| BR `Accessory_BerserkCharm` | `(900,510,1392,1006)` | 492×496 | `(900,18,492,496)` |

组图 B 的护心甲 Alpha 前景向中缝超过 768 至 783；BL 框因此延伸到 `x=800`，但仍在右下护腕主体 `x≈916+` 之前停止。可见的小型速度刻线／金属细节属于图标内容，应和主体一并保留。另有少量极低 Alpha 孤立像素；裁切依据 `alpha>8` 的视觉主体边界，不代表可把裁切框外的 Alpha 清零，也不代表对框内做 alpha 阈值处理。

## 4. 裁切处理要求

1. **原图不动**：三张 `.raw.png` 只读保留，绝不覆盖、重编码或移除审计副本。预览 PNG 是合成底，不可作为裁切源。旧 B1 被否决返图禁止读取为输入、裁切或再加工。
2. **纯像素拷贝**：依据指定像素矩形从原始 PNG 直接裁切，保持原始 RGBA / 8-bit / sRGB 像素值和 Alpha；不缩放、不重采样、不抠图、不调色、不锐化、不统一加描边、不强制把 Alpha 1–254 改成 255。
3. **边距**：按上表框保留透明安全边；不同对象原始长宽比不同，不要为了“方图”拉伸变形。若目标 HUD Image 需要统一方形承载，可在四周补**透明像素**居中形成方画布，不缩放原主体；本次建议先保留表中原长宽比，并在 UI 中 Preserve Aspect，具体容器适配另行确认。
4. **连通组件检查**：保留主体细节及烟、挂点、金属扣、布边、已画入图像的短动势线。对边界附近 Alpha 孤点先与深／浅底预览对照；确认是无意噪点才可作为单独修图建议报告，不擅自删除。裁切框外的低 Alpha 像素不得用全图 Alpha Threshold 处理。
5. **数量校验**：共输出 12 个独立 PNG，每件恰一份，无重复、无遗漏；输出名必须与表格中的资产 stem 一一对应。
6. **建议输出目录**：`Assets/Sprites/Accessories/Icons/`。这是隔离饰品内容图的新增位置建议；不得把新图放入或替换 `Assets/Sprites/31Reward/icon/` 中已有主动技能图标。

## 5. Unity Sprite 导入与 Icon 引用部署

### 5.1 导入设置建议

只对新裁切 PNG 设置 importer；不更改三张源图的 Importer 或源文件。可参考现有 `Assets/Sprites/31Reward/icon/icon_31_power.png` 和 `icon_31_exp.png` 的已读设置：Sprite (2D and UI)、Single、Pixels Per Unit 16、Alpha Is Transparency、Point filter、Uncompressed、无 Mip Map、sRGB、Clamp。它们原图是 64×64；新图尺寸更大，**不要照抄其 Max Size 64**，设为能保留所有裁切像素的至少 1024（建议 2048）。新图的实际显示长宽比应由 UI Image Preserve Aspect 承载，不能靠缩放纹理修改比例。

若导入 API／当前 Unity 版本不能写入某字段，应在 Inspector 回读确认并记录差异，不直接改 `.meta` 文本来伪造导入设置。

### 5.2 资产接线映射

对第 2 节全部 12 个 `AccessoryDefinition`，将序列化字段 `icon` 指向同名 PNG 导入的唯一 Sprite。不要按显示名猜资产；严格使用表内路径。只改这些目标的 `icon` 引用，不改 description、等级、数值、效果、rarity、quality、池资产、代码、Prefab 或场景。

### 5.3 必做回读验证

- [ ] Unity Importer 回读确认每份输出是 Sprite / Single、Alpha 开启、Point、无压缩、无 Mipmap、sRGB、Clamp，尺寸没有被 maxSize 缩小。
- [ ] 用 Unity API 对每个 `AccessoryDefinition` 回读：`icon != null`，`AssetDatabase.GetAssetPath(icon)` 等于表中对应 PNG 路径；一对一、无重复、无错配。
- [ ] 检查 Sprite rect 尺寸及缩略预览，确认 12 枚分别身份正确、全主体存在、透明边安全、无邻格残片；至少在浅底与深底观察边缘。
- [ ] 复核资产值保存后再次从 AssetDatabase 加载仍保留同一 Sprite 引用；不把“磁盘 PNG 存在”当成接线完成。
- [ ] 不因裁切／部署计划自动进入 Play Mode 或运行游戏；若需要实机视觉验收，由用户另行要求。
- [ ] 不删除任何原始组图、prompt/request/response/result 或预览文件，不提交 Git，除非有单独授权。

## 6. 明确限制与交接状态

- A 组坐标已按 `alpha>8` 主体框与透明分隔带复核：上排所有可见前景均保留到 y=541；下排从 y=638 起；左列不越过 x=715，右列不早于 x=810。旧版本表格曾错误把上排下界设成 y=512，并让下排混入水平分隔空白；本表为修正版。
- Unity live Editor 只读检查确认 `Assets/ScriptableObjects/Equipment/Accessories/` 下 12 个 `AccessoryDefinition.icon` 全为 None；12 处引用仍待部署。（
  2026-11-29 执行前的历史状态：现 12 处已全部接线，见 §7。）
- 本交接方案用于用户另派 AI；本次已按其口径执行完毕，见 §7。

## 7. 执行记录（2026-11-29）

**执行结果：裁切 12/12、导入 12/12、`icon` 接线 12/12 全部完成。**

- **裁切**：严格按 §3 的 12 个矩形从三张 `.raw.png` 直裁，输出到 `Assets/Sprites/Accessories/Icons/`，文件名用资产 stem。逐张重新打开与源图裁切结果比对，12/12 像素完全一致（RGBA 逐值相等）；Alpha 最大值 254 未改动，`alpha 1–8` 弱边缘保留（每张 6584–15365 像素）。
- **坐标前置复核**：12 个框内 `alpha>8` 前景全部完整落入、普通方向余量均 16 px；4 处 0 余量硬边（四件组 TL/TR 底边、A 组 TL 底边、A 组 BL 右边、A 组 BR 左边）实测压在透明分隔带上——四件组 `y509–541` 最大 Alpha 4、A 组 `y542–637` 最大 5、A 组 `x716–809` 最大 5、B 组 `y492–525` 最大 6，均无 `alpha>8` 像素，故不吞邻格也不切主体。
- **导入设置回读**：12 张全为 Sprite / Single / PPU 16 / Point / Uncompressed / 无 Mipmap / sRGB / Clamp / Alpha Is Transparency / Max Size 2048；Sprite Rect 均等于原图尺寸（无 maxSize 缩小）。
- **接线回读**：12 个 `AccessoryDefinition.icon` 全部非空，`AssetDatabase.GetAssetPath` 与 §2 表内 PNG 路径逐一相等，12 条路径互不重复；`AssetDatabase.Refresh` 后重新加载仍保持同一引用。磁盘 YAML 为 12 个互不相同的 `fileID: 21300000, type: 3` + 独立 GUID。
- **结构检查**：主体连通域占比 95.9%–100%，仅存在 1–3 px 孤立低 Alpha 碎点（与 §3.4 记载一致，未删除）；除上述 3 条文档化硬边外，无任何 `alpha>8` 像素触及裁切框外边界。
- **未改动**：三张源图 SHA-256 与 §1 表一致（未重编码）；12 个饰品资产的其它字段（displayName、accessoryLevels、phantomLevels、timedAoeLevels 等）抽查未变；未改代码、Prefab、场景、池资产；未进 Play Mode；未提交 Git。
- **视觉验收待用户执行**：浅／深底对照图已生成于 `Library/Locus/tmp/accessory_icons_contact_light.png` 与 `..._dark.png`（12 枚按来源格位排列并标注 stem 与尺寸），供逐枚确认身份与透明边。
