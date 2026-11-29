---
id: kd_66ca2221-b17e-4755-b4ad-e906ff363838
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 局内属性升级：分类落地规划（仅分类，不做数值）

> **状态**：**分类元数据、无单卡上限、按种类累计已落地（2026-11-26）**，见 §9 / §11；**数值、品质变体、池权重、全局次数与 fallback 未做**。
>
> **2026-11-26 内容重定**：属性入池内容改为 6 条（攻击力 / 攻速 / 生命上限 / 破防阈值 / 防御 / 幸运），已落地池与结构，见 §12 / §12.7；旧 14 条中其余条目不放入池（资产保留）。数值仍未填。
>
> **用户口径（2026-11-26）**：先做升级内容的**分类落地**；数值等升级内容确定后再落。属性卡不显示名称；3 档品质且同次不出同类型的不同品质。
>
> **⚠ 2026-11-26 澄清：上限是「一局内总升级次数」，不是单卡上限**；达到后后续升级转金币 / 道具 / 回复当前资源。见 §10。单卡 `maxLevel` / `defaultLevelCap` 是另一套东西。
>
> **上游真源**：
> - `design/gameplay-progression-loop.md` §3.3（属性来自经验、可叠、有软上限、品质全局概率）
> - `design/in-run-build-design.md` §4.2（属性卡草案：攻击 / 生存 / 辅助、张数上限、+3~8% 尺度）
> - `plan/build-progression-design-task-20261121.md`（16 张属性实读、品质/软锁缺口、Q1–Q8）
> - `plan/shadow-equipment-accessory-attribute-content-handoff.md` §3.3（14 行属性池、品质权重占位、拔苗助长冲突）
> - `Assets/Scripts/Data/UpgradeDefinition.cs` / `UpgradeStatIds.cs` / `AttributePoolConfig.asset`

## 1. 当前实读（2026-11-26，AttributePoolConfig 14 行）

| # | 属性 | upgradeId | statId | effectType | 品质 | maxLv | 软锁 | 首行数值（仅记录，不代表正式值） |
|---|---|---|---|---|---|---|---|---|
| 1 | 专注 | `cooldown_reduction` | `cooldown_reduction` | `cooldown_reduction` | 普通 | 5 | 0 | 8% |
| 2 | 智慧 | `exp_boost` | `exp_bonus` | `exp_multiplier` | 普通 | 5 | 0 | 8% |
| 3 | 铁壁 | `charge_damage_reduction` | `charge_damage_reduction` | `charge_damage_reduction` | 普通 | 5 | 0 | 15% |
| 4 | 神力 | `damage_plus` | `damage_percent` | `damage_multiplier` | 普通 | 10 | 0 | 5% |
| 5 | 捡漏 | `item_drop_rate` | `item_drop_rate` | `item_drop_rate` | 普通 | 10 | 0 | 10% |
| 6 | 固本 | `max_health` | `max_health` | `max_health` | 普通 | 10 | 0 | +20 |
| 7 | 锐意 | `attack_power` | `attack_power` | `attack_power` | 普通 | 10 | 0 | +1 |
| 8 | 铁甲 | `damage_reduction` | `damage_reduction` | `damage_reduction` | 普通 | 10 | 0 | 2% |
| 9 | 疾风 | `attack_speed` | `attack_speed` | `attack_speed` | 普通 | 5 | 0 | 10% |
| 10 | 拔苗助长 | `attack_range_boost` | `attack_range` | `attack_range_boost` | 普通 | 2 | 0 | +1 格 / 伤害 -30% |
| 11 | 谋略 | `item_damage_bonus` | `item_damage_bonus` | `item_damage_bonus` | 普通 | 10 | 0 | 15% |
| 12 | 磐石 | `guard_break_threshold` | `guard_break_threshold` | `guard_break_threshold` | 普通 | 10 | 0 | +20 |
| 13 | 破绽 | `crit_rate` | `crit_rate` | `crit_rate` | 普通 | 10 | 0 | 1% |
| 14 | 重击 | `crit_damage` | `crit_damage` | `crit_damage` | 普通 | 10 | 0 | 5% |

品质权重：普通 1 / 精良 0 / 传说 0（占位）。全部 `defaultLevelCap = 0`（无软锁）。

> ⚠ 表中的 `maxLv` 是**当前资产的数据行数 / 单卡上限**，**不是**用户说的「一局内总升级次数上限」（见 §10）。不要把它当设计口径。

## 2. 分类方案（建议）

### 2.1 主分类（4 类，建议）

| 分类 | 定义 | 当前条目 |
|---|---|---|
| **攻击** | 直接提高输出：伤害 / 攻击力 / 攻速 / 暴击 / 射程 | 神力、锐意、疾风、破绽、重击、拔苗助长 |
| **生存** | 提高容错：生命 / 减伤 / 破防 / 蓄力减伤 | 固本、铁甲、磐石、铁壁 |
| **节奏** | 加快成长与释放节奏：冷却 / 经验 | 专注、智慧 |
| **辅助** | 经济与特定系统：掉落 / 道具 / 后续移速、暗源等 | 捡漏、谋略 |

备选：合并成旧的 **攻击 / 生存 / 辅助** 三类（专注、智慧归辅助）。四类的好处是「节奏」能单独成为 Build 轴，也和「冷却护符 / 升级护符」的定位一致。

### 2.2 可选二级标签（先不做，只记录）

- **作用域**：武器 / 全局 / 影之武装 / 道具
- **条件**：常驻 / 满血 / 低血 / 蓄力 / 击杀窗口
- **体系**：V1 道具 / 暴击 / 破防 / 暗源
- **Build 方向**：操作型 / 武装型 / 搭配型（`design/gameplay-progression-loop.md` §4）

这些标签以后用于 UI 筛选或池规则；第一步只落主分类。

## 3. 「仅分类」的落地形状

### 3.1 数据

1. 新增 `AttributeCategory` 枚举（Data 层）：`Unspecified / Offense / Defense / Tempo / Utility`。
2. `UpgradeDefinition` 加字段 `public AttributeCategory attributeCategory = AttributeCategory.Unspecified;`。
   - 只对 `statId` 非空的属性有意义；装备 / 道具保持 `Unspecified`。
   - 不改 `category`（形态）；分类与形态是两个维度，避免重演 2026-11-19 的旧坑。
3. 用 Unity API 给 14 个属性资产打分类（只改这一个字段，GUID / 数值 / 品质 / 上限不动）。
4. `UpgradeDefinitionEditor` 增加分类下拉；`CombatDataTableWindow` 的属性表增加分类列 / 筛选。

### 3.2 运行时

- **不改** `AttributeChoiceDrawer` 的抽取规则、权重、品质概率。
- **不改** `AttributePoolConfig` 的条目、权重、品质权重。
- **不改** `UpgradeEffectManager` 的数值累积。
- 分类只作为**元数据**供编辑器、UI、后续池规则读取；没有分类时一切照旧。

### 3.3 验收（分类阶段）

- 14 条属性全部有主分类；数据总表能按分类查看。
- `git diff` 只出现 `attributeCategory` 字段与编辑器展示，不出现 `numericLevels` / `weight` / `quality` 变化。
- Play Mode 行为与改前一致。

## 4. 数值落地前必须先定的内容

> 以下都是「内容决定」，不是数值调优；不定这些，填数字会反复返工。

| # | 决策 | 现状 / 冲突 | 建议 |
|---|---|---|---|
| D1 | 分类用 3 类还是 4 类 | 旧草案 3 类；「节奏」是否独立 | 4 类；若 UI 太碎再合并 |
| D2 | 14 条里保留 / 改造 / 移除 | 捡漏、谋略是 V1 道具属性；V2 道具不是主来源 | 先标「待定」，不删资产；V2 若不给道具就移除或改成通用收益 |
| D3 | 拔苗助长是否保留 | 范围 +1 格、伤害 -30%，与「属性只做纯增益」冲突 | 三选一：去掉惩罚 / 改成纯射程 / 移出属性池 |
| D4 | 铁壁、磐石是否保留 | 蓄力减伤、破防阈值偏防御/蓄力流 | 保留为生存/蓄力向；不急着删 |
| D5 | 是否新增属性 | 旧草案有移速、暗源获取、削韧、连击阈值、击杀窗口、吸血；其中移速/暗源/削韧/连击系统已有，吸血没有 | 先列候选，不填数值 |
| D6 | 品质模型 | **用户 2026-11-26 已定：3 档品质，同次不出同类型的不同品质**；现存全普通、精良/传说权重 0 | 变体模型（一种类×3 品质资产）已由 `AttributeChoiceDrawer` 支持；还需定「同种类累积语义」（见 §8.6） |
| D7 | 全局升级次数上限 | **用户 2026-11-26 澄清：上限是一局内能选到的升级次数，不是单卡上限**；达到后转金币 / 道具 / 回复。当前代码没有全局计数器 | 见 §10；单卡 `maxLevel` / `defaultLevelCap` 是另一套软锁，需决定是否保留 |
| D8 | 初始入池 / 解锁 | 现 14 条全部在池、无软锁 | 先定初始池与解锁曲线（可参考 Q2 的「天赋 + 圈数」） |
| D9 | 分类是否影响抽取 | 现抽取不看分类 | 先只做展示；若要做「每类保底 / 每类权重」再单独定规则 |

## 5. 建议顺序

| 阶段 | 内容 | 产出 |
|---|---|---|
| **A（本次）** | 主分类枚举 + 字段 + 14 条打标 + 总表列 | 分类元数据可用，无数值变化 |
| **B** | 定 D1–D9（内容清单、品质/等级模型、初始池） | 内容表定稿 |
| **C** | 按内容表填数值、品质权重、软锁、池权重 | 正式数值落地 |
| **D** | UI 分类展示 / 筛选（与 UI 线协调） | 玩家可见分类 |

## 6. 边界

- 本阶段不改任何 `numericLevels`、`qualityWeights`、`weight`、`maxLevel`、`defaultLevelCap`。
- 不删属性资产、不改 GUID。
- 不新增属性卡（等 D2/D5 决定）。
- 不改经验曲线、升级节奏、抽取概率。
- 分类字段不参与运行时数值计算。

## 7. 附：旧草案与现状的差异

- 旧任务书 `build-progression-design-task-20261121.md` 记录 **16 张**属性（含 3 张射程卡：`attack_range_boost / stab_range_boost / sweep_range_boost`），现池只有 **14 行**，三张射程合并为 `attack_range_boost`。
- 旧草案的「张数上限」未实现；现系统用等级（`maxLevel`）而非卡片副本。
- 旧草案的「暴击 / 吸血 / 移动速度系统不存在」已过时：暴击已实装（`ApplyCrit`），移动速度接口存在（`GetMoveSpeedMultiplier`），吸血仍不存在。

## 8. 2026-11-26 追加：3 档品质、无名称、数据结构

### 8.1 用户决定

1. **属性卡不显示名称** —— 直接显示效果，不再用“专注 / 神力”这类名字做标题。
2. **3 档品质**；同一次三选一不会同时出现同一类型的不同品质（例：不会同时出传说生命上限与精良生命上限）。
3. **具体入池内容待定**；可以先列内容或先优化数据结构。

### 8.2 现有系统已支持的部分

- `AttributeChoiceDrawer` 已按 `KindId` **同次去重**，注释明确「普通生命上限与传说生命上限不同时出现」。
- 品质概率是 `AttributePoolConfig.qualityWeights` **全局统一**；抽取时先摇品质，再在该品质内按权重选。
- 同款同品质（`KindId|quality`）在池里重复会报配置错误。
- ⇒ **3 档品质 + 同类型去重不需要新抽池代码**；缺的是**变体资产与内容表**。

### 8.3 建议的资产结构（变体模型）

每个「属性种类 × 品质」一个资产：

| 字段 | 值 |
|---|---|
| `kindId` | 种类 id（如 `max_health`） |
| `upgradeId` | `max_health` / `max_health_fine` / `max_health_legendary` |
| `quality` | Common / Fine / Legendary |
| `displayName` | 留空（编辑器可用 upgradeId 识别；不显示给玩家） |
| `descriptionTemplate` | 只写效果（如「生命上限 +{0}」） |
| `numericLevels` / `maxLevel` / `defaultLevelCap` | 每个变体独立；数值待定 |
| `statId` | 同一 type 共用同一个 statId |

`AttributePoolConfig` 每个变体一行，权重待定。注意：`qualityWeights` 里**每个正权重品质至少要有一个可用候选**，否则抽取器会报「该品质没有可用候选」。

三个品质变体共用同一个 `kindId`，**累计到同一条属性记录**；不按品质分别计数（用户 2026-11-26 口径）。

### 8.4 内容候选表（14 类 × 3 品质，数值全部待定）

| 种类 | kindId / 基础 upgradeId | 精良 | 传说 | 分类 | 备注 |
|---|---|---|---|---|---|
| 生命上限 | `max_health` | `max_health_fine` | `max_health_legendary` | 生存 | |
| 攻击力 | `attack_power` | `attack_power_fine` | `attack_power_legendary` | 攻击 | 锐意改为攻击力定值 |
| 伤害% | `damage_plus` | `damage_plus_fine` | `damage_plus_legendary` | 攻击 | |
| 攻击速度 | `attack_speed` | `attack_speed_fine` | `attack_speed_legendary` | 攻击 | |
| 暴击率 | `crit_rate` | `crit_rate_fine` | `crit_rate_legendary` | 攻击 | |
| 暴击伤害 | `crit_damage` | `crit_damage_fine` | `crit_damage_legendary` | 攻击 | |
| 射程 | `attack_range_boost` | `attack_range_boost_fine` | `attack_range_boost_legendary` | 攻击 | 带 -30% 伤害惩罚，待定 |
| 减伤 | `damage_reduction` | `damage_reduction_fine` | `damage_reduction_legendary` | 生存 | |
| 破防阈值 | `guard_break_threshold` | `guard_break_threshold_fine` | `guard_break_threshold_legendary` | 生存 | |
| 蓄力减伤 | `charge_damage_reduction` | `charge_damage_reduction_fine` | `charge_damage_reduction_legendary` | 生存 | |
| 冷却缩减 | `cooldown_reduction` | `cooldown_reduction_fine` | `cooldown_reduction_legendary` | 节奏 | |
| 经验 | `exp_boost` | `exp_boost_fine` | `exp_boost_legendary` | 节奏 | |
| 道具掉落 | `item_drop_rate` | `item_drop_rate_fine` | `item_drop_rate_legendary` | 辅助 | V1 道具相关，去留待定 |
| 道具伤害 | `item_damage_bonus` | `item_damage_bonus_fine` | `item_damage_bonus_legendary` | 辅助 | V1 道具相关，去留待定 |

> 表内只是「结构 + 内容占位」，**没有任何正式数值**；具体哪些类型进池、哪些品质先做，等 D2/D5/D8 拍板。

### 8.5 无名称的展示

- `UpgradeCard` 对属性隐藏 `nameText`，效果由 `descriptionText` 显示；格式器对属性只输出效果文本。
- `displayName` 仍可留在资产上供编辑器 / 日志识别，但不进玩家界面。
- 品质标签（普通 / 精良 / 传说）继续显示。

### 8.6 仍需拍板

1. **同种类累积语义（用户 2026-11-26 口径：一种属性只记一条）**：同一 `kindId` 的不同品质 **不按品质分别计数**；一种属性只有一条累计记录，品质只决定这一次加多少。当前代码按 `upgradeId` 计数，需要改成按 `kindId` 计数并记录累计值（实现待做）。
2. **3 档品质的数值关系**：每级更高 / 等级行更少 / 多一条机制？
3. **14 类是否全部保留**（捡漏、谋略、拔苗助长、铁壁、磐石）。
4. **全局升级次数上限**的次数与 fallback 规则（见 §10）。
5. **单卡 `maxLevel` / `defaultLevelCap` 是否保留**为局外软锁，还是彻底取消（只留全局次数上限）。
6. **无名称后的卡片版式**（与 UI 线协调）。

## 9. 分类元数据落地记录（2026-11-26，未验收）

### 9.1 已做

| 文件 | 改动 |
|---|---|
| `Assets/Scripts/Data/AttributeCategory.cs` | 新枚举：`Unspecified / Offense / Defense / Tempo / Utility` |
| `Assets/Scripts/Data/UpgradeDefinition.cs` | 新字段 `attributeCategory`（默认 Unspecified） |
| `Assets/Scripts/Editor/UpgradeDefinitionEditor.cs` | Inspector 增加「属性分类」下拉 |
| `Assets/Scripts/Editor/CombatDataTableWindow.Upgrades.cs` | 升级总表增加「属性分类」列（仅属性可编辑，其它显示 -） |
| `Assets/Scripts/UI/UpgradeCard.cs` | 属性卡隐藏 `NameText`，只显示效果；非属性卡不变 |
| `AttributePoolConfig` 14 条属性 | 打上分类：攻击 6 / 生存 4 / 节奏 2 / 辅助 2 |

14 条映射：

- 攻击：神力、锐意、疾风、破绽、重击、拔苗助长
- 生存：固本、铁甲、磐石、铁壁
- 节奏：专注、智慧
- 辅助：捡漏、谋略

### 9.2 验证

- 打分类前后逐条对比 `quality / maxLevel / defaultLevelCap / numericLevels` 签名：**0 处变化**。
- 编译 0 error，Console 0 error。
- 只改了一个新字段 + 编辑器/卡片展示；抽取、数值累积、池权重未动。

### 9.3 未做（等拍板）

1. **3 档品质变体资产**：14 类 × 3 = 42 个变体的内容清单已在 §8.4；尚未创建（内容待定）。
2. **同种类累积语义**：已按“一种属性一条记录”落地（见 §11）。
3. **无名称卡片的版式**：代码只隐藏 NameText；实际留白/间距需 UI 线在真实弹窗里看。
4. **分类是否影响抽取**：未做；当前抽取逻辑不看分类。

## 10. 全局局内升级次数上限（2026-11-26 用户澄清）

### 10.1 口径

- 上限是**玩家一局内能选到的属性升级次数**，**不是每张卡 / 每个选项的上限**。
- **只算属性升级**；装备三选一跟它无关，不计入。
- **按获得次数算**：每获得一次属性 +1；切换候选不算。
- 达到上限后，后续升级不再给属性三选一，改为**固定三张选项卡**（内容为金币 / 道具 / 回复当前资源，具体后续定）。
- 这与现有 `defaultLevelCap` / `RegisterLevelCapProvider`（单条升级的局外软锁）是**两套东西**，不能混用。

### 10.2 现状（代码 / 文档）

| 项 | 现状 |
|---|---|
| 全局次数计数器 | **没有**：`UpgradeChoiceManager.GrantChoices` 直接 `_pendingLevelUps++` |
| 实际次数来源 | 经验曲线（`ExpCurve_30min` 30 级）决定能升几次；没有“上限 + 后置奖励”规则 |
| 单卡上限 | `UpgradeDefinition.maxLevel` + `defaultLevelCap`；`AttributeChoiceDrawer` 在 `level >= max` 时过滤 |
| 旧设计兼容 | `design/in-run-build-archetypes.md` 有“技能全满后升级候选转回复 20 生命”的兜底，但那是内容耗尽，不是固定次数上限 |

### 10.3 实现形状（内容定后再做）

1. **计数器**：在 `PlayerState` 或 `UpgradeChoiceManager` 记录本局**已获得的属性升级次数**；只算属性，装备不计入；切换候选不计数。
2. **判定点**：`GrantChoices` / 升级触发时，若 `已选次数 >= 上限`，不发属性三选一，改发 fallback。
3. **fallback**：固定三张选项卡（金币 / 道具 / 回复当前资源，具体内容与数值后续定）；不占属性池、不消耗属性候选。
4. **UI**：达到上限后升级球 / 待选次数不再增加；fallback 的提示形式由 UI 线定。
5. **存档**：计数器要进本局快照（普通路线检查点）；无尽模式局内进度不存，不需要跨局。
6. **与单卡上限的关系**：已按用户口径**取消属性的单卡上限**（`GetEffectiveMaxLevel` 对属性返回 `int.MaxValue`）；`maxLevel` 只作为数据行数参考，不再过滤。

### 10.4 待定

1. 上限次数（数值后定）；计数口径已定：**按获得次数**，切换候选不算，属性没有跳过。
2. fallback 三类奖励怎么选：固定顺序 / 权重 / 按缺口？各自的数值待定。
3. 装备三选一是否也受这个上限（用户说“升级次数”，倾向只算属性）。
4. ~~单卡 `maxLevel` / `defaultLevelCap` 是否保留~~：**已取消属性的单卡上限**（2026-11-26）；`maxLevel` 仅作为数据行数参考。
5. 达到上限后的 UI 表现（升级球、待选次数、fallback 提示）。
6. 与经验曲线的关系：30 级用完后本来就不再升级；全局上限是低于 30 级、还是与经验曲线解耦（每级都给，直到次数满）？

## 11. 结构落地：无单卡上限 + 按种类累计（2026-11-26，未验收）

### 11.1 已改

| 文件 | 改动 |
|---|---|
| `UpgradeEffectManager.GetEffectiveMaxLevel` | 属性直接返回 `int.MaxValue`，不再受 `maxLevel / defaultLevelCap / 行数` 夹取 |
| `UpgradeDefinition.GetNumericConfigClamped` | 属性超过行数时**重复最后一行**，不退回旧字段（避免无上限后越界变 0） |
| `UpgradeEffectManager.ApplyUpgrade` | 属性按 `KindId` 记等级；一个种类一条记录；品质变体共用 |
| `UpgradeEffectManager.GetUpgradeLevel(UpgradeDefinition)` | 属性按 kind 取等级；旧 `GetUpgradeLevel(string)` 保留并支持变体映射 |
| `UpgradeEffectManager.SyncToPlayerState` | 属性按 `KindId` 找同一条 `acquiredUpgrades`，记录最新变体与等级 |
| `UpgradeChoiceManager.GetCurrentLevel` / `UpgradeCard.GetCurrentLevel` | 改用 `GetUpgradeLevel(def)` |
| `DefaultUpgradeDescriptionFormatter` | 属性的逐级/累计预览用 clamped 行，超行重复最后一行 |

### 11.2 Play Mode 自测

- 生命上限连续选 12 次：`level=12`、`MaxHealth 100→340`、`cap=int.MaxValue`、`acquiredUpgrades` 只有 1 条（kind=max_health, level=12）。
- 攻速连续选 7 次：`level=7`、加成 106%（前 5 行 10/12/14/16/18，第 6/7 次重复 18），`acquiredUpgrades` 只有 1 条。
- 编译 0 error，Console 0 error。

### 11.3 未做

1. **全局局内升级次数上限 + 固定三张 fallback**（金币 / 回复 / 大招回复）：未实现，见 §10。
2. **3 档品质变体资产**：未创建（内容待定）。
3. **混合品质的存档历史**：当前一条 kind 记录只存“最新变体 + 总次数”；读档按最新变体重放。若以后同种类混拿不同品质，累计值会有偏差；需要在做品质变体时一并定“存累计值/每次品质序列”。
4. **无名称卡片版式**：代码只隐藏 NameText，实际留白待 UI 线看。

## 12. 2026-11-26 内容重定：属性池 6 条

### 12.1 纠正

- **没有“伤害提升”属性卡**，只有**攻击力提升**，避免歧义。
- 现有 `damage_plus`（神力，`damage_multiplier` / `damage_percent`）不再作为属性入池；攻击力统一走 `attack_power`（定值）。

### 12.2 入池内容（用户 2026-11-26 提议，数值待定）

| 卡面 | 现有资产 | statId / effectType | 单位 | 分类 |
|---|---|---|---|---|
| 攻击力 +{0} | `attack_power` | `attack_power` | 定值 | 攻击 |
| 攻速 +{0}% | `attack_speed` | `attack_speed` | 百分比 | 攻击 |
| 生命上限 +{0} | `max_health` | `max_health` | 定值 | 生存 |
| 防御性能（破防阈值）+{0} | `guard_break_threshold` | `guard_break_threshold` | 定值 | 生存 |
| 防御 +{0} | `damage_reduction` | `damage_reduction` | 百分比 / 定值待定 | 生存 |
| 幸运 +{0}% | **新建** | `luck`（新建） | 百分比 | 辅助 |

旧 14 条中的 9 条**不放入属性池**（资产保留，不删）：`damage_plus`、`cooldown_reduction`、`exp_boost`、`charge_damage_reduction`、`attack_range_boost`、`crit_rate`、`crit_damage`、`item_drop_rate`、`item_damage_bonus`。

### 12.3 防御：百分比还是定值？

**现状代码**：`PlayerState.TakeDamage` 里把常驻减伤与限时减伤相加，`Clamp01` 后 `final = original × (1 - reduction)`；常驻减伤就是 `damage_reduction`（铁甲，当前每级 2%）。`TakeDamageUnblockable`（毒等）不走这条。

| | 百分比减伤 | 定值减伤 |
|---|---|---|
| 公式 | `伤害 × (1 - 防御%)` | `max(1, 伤害 - 防御值)` |
| 随敌人伤害成长 | 自动适配（杂兵/Boss 都按比例） | 后期敌人伤害变高后定值迅速贬值 |
| 多段/快速敌人 | 每段按比例减，不会归零 | 每段减固定值，容易把多段小伤害抹成 0 或 1 |
| 与现有系统 | **已实装**，与防御/限时减伤同一公式 | 要新公式 + 新 effectType + 存档/UI |
| 风险 | 需要封顶（否则可到 100% 无敌） | 前期太强、后期太弱；与格挡/护盾叠加难调 |
| 卡面可读性 | “防御 +{0}%”直观 | “防御 +{0}”需要玩家理解减伤公式 |

**建议：用百分比减伤**，复用现有 `damage_reduction`，卡面写“防御 +{0}%”（或“减伤 +{0}%”），后续加一个总减伤封顶（数值待定）。定值减伤只适合作为另一条独立属性（如“固定护甲”）以后再加，不建议把“防御”做成定值。

### 12.4 幸运：影响 3 选 1 的品质

**定义**：`幸运 +{0}%`，提高**属性升级三选一**与**装备宝箱三选一**出现更高品质/稀有内容的概率。

**属性侧**：`AttributeChoiceDrawer` 已有全局 `qualityWeights`（普通/精良/传说）；幸运可以在摇品质前修正这些权重（例如提高精良/传说权重）。

**装备侧**：`EquipmentChoiceDrawer` 先按圈数阶段摇**池内档位**，再在档内按变体权重选；玩家可见品质（普通/精良/传说）与档位独立。幸运有两种落点：

- **L1 影响档位**：提高高 tier 的权重（更早拿到“贵”的装备）。
- **L2 影响档内品质**：按变体的 `quality` 调整档内权重（同档里更偏向精良/传说）。
- **L1+L2 都做**：最直观但需要两套权重规则和封顶。

建议先做 **L2（档内品质）**，因为它直接对应“更高稀有”；L1 可作为后续扩展。两边的权重修正应走同一个 `LuckWeight` 工具，避免属性/装备两套公式。

### 12.5 数据与分类（已落地）

- 新增 `UpgradeStatIds.Luck = "luck"`；`UpgradeEffectManager` 增加 `_luck` 与 `GetLuck()`；`IUpgradeStatSink.AddLuck`。
- 新建 `luck` 属性资产（`category=Numeric`、`statId=luck`、`attributeCategory=Utility`）：`Assets/ScriptableObjects/Upgrades/Definitions/Luck.asset`。
- 现有 6 条分类：攻击力/攻速 → `Offense`；生命上限/破防阈值/防御 → `Defense`；幸运 → `Utility`。`Tempo` 暂时空置。
- 旧的 9 条不删资产，只是不进属性池；分类字段保留。

### 12.6 已定 / 待定

**已定（2026-11-26 用户同意）**：

1. **6 条就是完整属性池**；旧 9 条出池，资产保留。
2. **防御 = 百分比减伤**，复用 `damage_reduction`；卡面“防御 +{0}%”。
3. **幸运先做 L2**：档内品质权重，属性与装备都吃。
4. 品质**每张卡各自摇**（当前实现；如果以后要整组只摇一次再调）。

**待定**：

1. 六条每级数值、品质变体、池权重。
2. 防御总减伤封顶。
3. 幸运的权重系数与封顶。
4. 全局次数上限与 fallback 数值。

### 12.7 落地记录（2026-11-26，未验收）

**已改**：

| 文件 / 资产 | 改动 |
|---|---|
| `AttributePoolConfig.asset` | 14 行 → **6 行**（旧 9 条出池，资产保留） |
| `AttackPower / AttackSpeed / MaxHealth / GuardBreakThreshold / DamageReduction` | 卡面文字改为：攻击力 +{1} / 攻速 +{0}% / 生命上限 +{1} / 防御性能（破防阈值）+{1} / 防御 +{0}% |
| `Luck.asset`（新建） | `statId=luck`、`effectType=luck`、`attributeCategory=Utility`；`numericLevels` 为空 → 卡面暂“幸运 +0%” |
| `UpgradeStatIds` / `IUpgradeStatSink` / `UpgradeEffectManager` / `DefaultUpgradeNumericApplier` / `DefaultUpgradeDescriptionFormatter` | 幸运统计、回复、应用、卡文全链路 |
| `AttributePoolConfig` / `EquipmentPoolConfig` | 新增 `luckFineWeightPerPoint` / `luckLegendaryWeightPerPoint`（默认 0 = 暂不生效） |
| `AttributeChoiceDrawer` | 摇品质前按幸运抬精良/传说权重 |
| `EquipmentChoiceDrawer` | 档内变体选择按幸运抬精良/传说权重（L2） |

**验证**：

- 属性池实读 6 行；卡文：生命上限 +20 / 攻击力 +1 / 防御 +2% / 攻速 +10% / 防御性能（破防阈值）+20 / 幸运 +0%。
- 幸运 L2 模拟（100 次 × 3 张，临时把池系数设为 1、幸运 1.0，测完恢复 0）：普通 154→102、精良 113→165；传说 33→33（样本内未明显变化，需正式数值后复测）。
- 编译 0 error，Console 0 error；未改任何 `numericLevels` 数值。

**未做**：

1. 幸运数值（卡面现在 +0%，不生效）。
2. 3 档品质变体资产（属性 Fine/Legendary 权重仍 0）。
3. 全局次数上限 + 三张 fallback。
4. 防御总封顶。
5. 混合品质存档（一条 kind 记录目前只存最新变体 + 次数）。

### 12.8 属性 × 饰品叠加自测（2026-11-26，工程自测）

**方法**：Play Mode 下 `PlayerState.ResetPlayer` 开局，用 `ApplyUpgrade` 加属性、`AccessoryLoadout.TryEquip` 加饰品，直接读最终数值；不涉及正式数值验收。

| 场景 | 实测 | 结论 |
|---|---|---|
| 六条属性各加若干次 | 攻击力 105 / 攻速 1.360 / 生命 160 / 破防 40 / 防御 6% / 幸运 0（占位）；`acquiredUpgrades` 6 条（一种一条） | 六条都能正确登记，不互相覆盖 |
| 攻击力 ×5 + 攻击护符 +8% | attack 105→113.40，weapon30 31.50→34.02 | 定值攻击力与“攻击力%”按 `(100+定值)×(1+%)` 正确叠乘 |
| 生命上限 ×3 + 力士 +10% | max 160→176，hp 176 | 定值生命与百分比上限正确叠乘，当前血量补增量 |
| 攻速 ×3 + 狂战士（50% 血） | AS 1.360→1.410，attack 110 | 攻速同池相加；狂战士攻击力% 正确叠乘 |
| 生命上限 ×3 + 力士 + 霸王 | max 176，flat 7，attack 107，weapon 32.10 | 霸王实时读取含力士的上限；向下取整正确 |
| 攻击力 ×5 + 攻击护符 + 无伤（满血） | attack 126.00，weapon30 37.80 | 三个攻击力来源按 `105×(1+0.08+0.12)` 同池相加 |
| 攻击力 ×5 + 狂战士（50% 血） | attack 115.50 | 定值 105 与条件 +10% 正确叠乘 |
| 拆力士（霸王仍在） | max 176→160，hp 176→160，flat 7→6，attack 107→106 | 上限/血量/转化都随拆装正确回退，属性本身保留 |
| 再拆霸王 | flat 0，attack 100，槽位 0 | 回退干净 |
| 防御 ×3 后受 100 伤害 | 最终扣除 94（100×0.94），剩余 6/100 | 防御百分比进入真实受击公式 |
| 属性抽取器随机 10 次 × 3 张 | 6/6 种都出现；同次无重复 ID | 6 条池可用、同次按 kind 去重 |

**未覆盖**：

- 幸运卡目前 +0%，无法验证“幸运 × 品质变体”的实际叠加；属性 Fine/Legendary 变体也还没建。
- 防御没有对应饰品，未测“防御 + 饰品”叠加；目前它只和限时减伤同池。
- 破防阈值、幸运没有饰品对应项，只验证了数值登记。
- 全局次数上限 / 三张 fallback 未实现，未测。
