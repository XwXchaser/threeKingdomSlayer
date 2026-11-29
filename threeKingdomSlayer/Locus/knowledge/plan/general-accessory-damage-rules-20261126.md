---
id: kd_c4a159f3-c638-4c20-b9dd-43f04f0630f3
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 泛用饰品机制：伤害分域与本轮口径

> **状态**：**未验收**。12 件饰品的机制、资产与入池已实现（§11–§14），工程内 Play Mode 自测通过（§15），但**用户尚未在游戏中验收**；正式数值、UI 文案与平衡仍未定。
>
> **验收状态：未验收（2026-11-26）**：文中“已落地 / 实测 / 验证”均为**工程内自测**与代码核对，不代表用户验收。真实验收以用户开游戏逐项体验为准。
>
> **依据**：HEAD `f6a0b6bf`；规则部分为只读核对，§11–§15 为后续实现与 Play Mode 工程自测（非用户验收）。文中引用的招式数值均为资产实读，若与旧设计文档冲突以资产为准。
>
> **上游**：`plan/general-accessory-mechanics-handoff-20261126.md` 记录 12 件饰品的需求与待定项；本文把本轮与用户确认的口径固定下来，并新增「攻击力 / 伤害%」分域规则。两者冲突时以本文的本轮决定为准。

## 1. 本轮已定

| # | 条目 | 决定 |
|---|---|---|
| 1 | 纯数值饰品 | 允许，无条件效果也允许；功能与属性重复属于策划层面，不作为工程排除条件 |
| 2 | 攻击力作用域 | **只有玩家武器伤害吃攻击力**；被动、道具、大招都不吃 |
| 3 | 伤害%作用域 | `神力` / 连击 Buff 的伤害%保持全局（武器、被动、道具都吃），维持现状 |
| 4 | 攻击力模型 | 采用 **B：攻击力是武器总倍率**，基准 100；不做"每段加定值" |
| 5 | 动作值 | **不单独建字段**：`AttackSkillConfig.damage` 就是「攻击力 100 时的每段伤害」，动作值 = `damage / 100`，只读展示 |
| 6 | 持续伤害护符 | 每跳生效（不是施加时快照） |
| 7 | 炼狱导管 | 每次手势攻击最多触发一次减冷却 |
| 8 | 精密手镯 | 以「一次手势攻击」为单位统计受伤敌人数 |
| 9 | 防身护符 | 复活次数**先用饰品的**，用尽后移除饰品 |
| 10 | 力士护符 | 上限提升时**只把增量补进当前血量** |

## 2. 伤害分域

### 2.1 现状（代码实读）

- 统一出口 `UpgradeEffectManager.ComputeDamage(base)` → `StatLayerModel.Evaluate("atk", base)`：
  `(基础 + 固定值 + 转化器定值) × (1 + 加法% + 转化器%) × Π(1 + 乘区)`。
- 固定值 = `attack_power`（锐意，每级 +1）；加法% = `damage_multiplier`（神力）与连击 Buff；转化器 = `StatConverter`（当前 0 处注册）。
- 武器伤害：`GetFinalDamage(cfg)` = `ComputeDamage(cfg.damage)`，再 `× 范围惩罚`，命中时 `× 暴击`。
- 被动/道具里有多处直接调用 `ComputeDamage`（如 `PassiveTriggerModule`、`InputManager.ExecuteLightning`、`WhirlwindController`），因此**现在也吃攻击力与伤害%**。

### 2.2 问题（数值证据）

基础戳击三连（资产 `Zhangfei_Jab1/2/3`，即 stabC1/C2/C3）伤害 30 / 35 / 40，枪突收尾 60。锐意满级 +10 定值时：

| | 三连合计 105 | 枪突收尾 60 |
|---|---|---|
| 锐意 +10 | 135（**+28.6%**） | 70（**+16.7%**） |

定值攻击力**按段生效**：段数越多、单段越轻，收益越高。攻击力继续变大会改变同一把武器里的最优连段，不是想要的结果。

### 2.3 定稿公式

```
攻击力 = (100 + 定值攻击力) × (1 + 攻击力%)
         定值：锐意、霸王手镯（生命上限转化）
         百分比：攻击护符、无伤、狂战士

武器每段 = 招式基础 × 攻击力 / 100
         × (1 + 伤害% + 连击)
         × Π(其它乘区)
         × 范围惩罚
         × 蓄力等级倍率（预留，当前未接）
       命中时 × 暴击

被动 / 道具 = 走原出口，公式中没有攻击力项 → 自动不吃
```

### 2.4 分层表

| 层 | 武器 | 被动 | 道具 | 大招 |
|---|---|---|---|---|
| 攻击力定值（锐意 / 霸王） | 是 | 否 | 否 | 否 |
| 攻击力%（攻击 / 无伤 / 狂战士） | 是 | 否 | 否 | 否 |
| 伤害%（神力 / 连击） | 是 | 是 | 是 | 否（现状） |
| 范围惩罚 | 是 | 否 | 否 | 否 |
| 蓄力等级倍率 | 预留 | 否 | 否 | 否 |
| 暴击 | 是 | 是 | 是 | 否（现状） |

附：幻影武器走 `GetFinalDamage(武器cfg) × 比例`，属**武器派生**，保留攻击力；其余被动排除。

### 2.5 结构影响

1. 定值攻击力从 `atk` 固定值层移出，成为独立的「攻击力」值；`StatConverter` 的目标也改为攻击力。
2. 武器伤害多乘一个 `攻击力 / 100`；被动 / 道具继续走原出口，不改调用即自动排除。
3. 落雷（`InputManager.ExecuteLightning`）与大旋风（`WhirlwindController`）已随 `ComputeDamage` 去掉攻击力；是否进一步改成「只吃道具伤害加成、放弃伤害%」留到批次 3 再定（与 §1 第 3 条「伤害%全局」保持一致）。
4. `GetChargeLevelMultiplier` 与资产 `chargeLevelDamageMultipliers` 目前**全项目 0 个调用点**（设计文档亦记录「蓄力等级无收益」）；公式中先占位，接入时不改其它层。

## 3. 动作值与数值填写方式

- **策划继续写绝对伤害**：例如"我要 stabC1 / C2 / C3 分别是 30 / 35 / 40"，直接填 `AttackSkillConfig.damage`。
- **动作值是派生值**：`动作值 = damage / 100`（30 → 0.30，60 → 0.60），只读展示，不单独维护，不引入第二份真源。
- **换基准倒推**：若希望"攻击力 150 时该招打 45"，则 `damage = 45 ÷ (150/100) = 30`，仍填 30。一次除法即可。
- **不做完整《怪物猎人》式动作值表**：本项目无部位肉质、无斩味，只有一把主武器，B 已经获得"每招等比例缩放"的关键性质；显式动作值字段只增加迁移面。
- **将来升级路径**：若出现第二把需要不同成长曲线的主武器，再把 `攻击力 / 100` 拆成 `武器基础攻击 / 100 × 招式动作值`；B 与 C 可无损互转，届时再迁不浪费。

## 4. 数值建议（写入，正式配置前可调）

### 4.1 锐意（`attack_power`）

| 方案 | 三连 30/35/40 | 枪突收尾 60 |
|---|---|---|
| 现状（每级 +1 定值） | +33% / +29% / +25% | +17% |
| **B 每级 +2（满级 +20）** | +20% | +20% |
| B 每级 +3（满级 +30） | +30% | +30% |

建议 **每级 +2**：最接近现状的平均收益，同时给攻击力%留空间。

### 4.2 霸王手镯

满配生命上限：基础 100 + 天赋 90 + 固本 200 = 390，乘力士 1.2 = **468**。

| 档位 | 转化率 | 满配获得 | 武器增伤 |
|---|---|---|---|
| Lv1 | 每 25 生命 → +1 攻击力 | +18 | +18% |
| Lv2 | 每 20 → +1 | +23 | +23% |
| Lv3 | 每 15 → +1 | +31 | +31% |

旧草案"每 100 生命 +20 攻击力"在 B 下是 +80% 以上，不可照抄。定值会被攻击力%再乘一次（霸王 Lv3 + 攻击护符 +15% ≈ +50%），正式数值需实测后再收。

## 5. 12 件饰品口径

| 饰品 | 落点 | 已定口径 | 仍待定 / 建议 |
|---|---|---|---|
| 持续伤害护符 | DoT 每跳乘区 | 每跳读当前装备；灼烧 / 疾病 / 未来玩家 DoT | 各级数值；取整（建议每跳四舍五入） |
| 冷却护符 | 冷却缩减加法池（与专注同池） | 只影响主动武装 | 数值；上限（建议 60~70%）；已在冷却中的技能**不重算**，下次释放生效 |
| 嵌伤护符 | 敌人「减伤」值 | **就是减伤**，每次受伤后下降，可为负（负值=受伤增加） | 每次幅度 / 下限；DoT 跳伤**建议不计数、不受益**；格挡命中建议计数；敌人回池清零 |
| 炼狱导管 | 命中事件 → 减 CD + 灼烧 | 每次手势攻击最多一次；灼烧按各自受到的伤害% | X 秒 / Y% / Z 秒；减所有主动武装剩余冷却；灼烧跳伤不再触发 |
| 精密手镯 | 本次手势独立系数 | N=1 → ×(1+2X)；N≥2 → ×(1+X/N) | X；共享血量组建议按 `Enemy` 实例计数；波内多段共用同一系数 |
| 霸王手镯 | 攻击力定值（生命上限转化） | 每 {0} 生命 → {1} 攻击力，向下取整 | 见 §4.2；与攻击力%的叠乘已确认 |
| 防身护符 | 独立复活次数 | 先用饰品；按最大生命 {1}% 回复；用尽后移除饰品 | {0} / {1}；**新增存档字段**保存剩余次数（否则读档回满） |
| 无伤护符 | 攻击力%（条件） | 满血时生效，实时启停 | 判定 `currentHealth >= MaxHealth - ε`；数值 |
| 攻击护符 | 攻击力%（无条件） | 只作用于武器 | 数值；卡面建议写「攻击力」而非「伤害」，与神力区分 |
| 力士护符 | 生命上限乘区 | `(基础+天赋+定值) × (1+%)`；当前血量只补增量；卸下反向扣并夹紧 | 数值；读档改用 `PlayerState.MaxHealth`（见 §8） |
| 狂战士护符 | 攻击力% + 攻速%（条件） | 按缺失生命比例实时计算；攻速进现有加法池 | 每 {0}% 缺失 → {1}% 攻击力 / {2}% 攻速；建议分档向下取整；上限 |
| 升级护符 | 经验加法池（与智慧同池） | 击杀结算读取 | 数值；与波次倍率叠序（建议同池相加） |

## 6. 数据与运行时形状（未实施）

### 6.1 分类三维

| 维度 | 落点 | 判据 |
|---|---|---|
| 来源 / 占不占槽 | `UpgradeDefinition.statId` | 非空 = 属性（不占槽）；空 = 装备 |
| 形态 | `UpgradeDefinition.category` | 新增 `Accessory`：占被动槽、常驻、不周期触发 |
| 效果 | `effectType` + 每级参数 | 决定运行逻辑 |

### 6.2 定义与存储

新建 `AccessoryDefinition : UpgradeDefinition`，按等级一份命名参数表（不用 `floatValue/intValue/secondaryIntValue`）：

```csharp
[Serializable] public struct AccessoryLevelConfig
{
    public float attackPowerPercent;             // 攻击护符（无条件）
    public float fullHealthAttackPowerPercent;   // 无伤（满血时）
    public float berserkPerMissingPercent;       // 狂战士：每损失 X%
    public float berserkAttackPowerPercent;
    public float berserkAttackSpeedPercent;
    public float berserkMaxMissingPercent;
    public float maxHealthPercent;               // 力士
    public float cooldownReduction;              // 冷却
    public float expPercent;                     // 升级
    public float dotPercent;                     // 持续伤害
    public float shredPerHitPercent;             // 嵌伤
    public float shredCapPercent;
    public float convertPerMaxHealth;            // 霸王
    public float convertAttackGain;
    public int reviveCharges;                    // 防身
    public float reviveHealPercent;
    public float singleTargetBonusPercent;       // 精密
    public float onHitCooldownSeconds;           // 炼狱导管
    public float burnPercentOfHit;
    public float burnDurationSeconds;
}
```

品质 / 可见等级只做显示；池内档位与权重仍在 `EquipmentPoolConfig` 的变体行上；真实数值全部在这些等级行里。

### 6.3 运行时

新增 `AccessoryEffectRuntime`：`Equip(def, level)` / `Unequip(def)` 维护当前实例；对外只提供**读数**（`DamagePercent`、`AttackSpeedPercent`、`MaxHealthPercent`、`CooldownReduction`、`ExpPercent`、`DotMultiplier`、`ReviveCharges`）。条件件在查询时读 `PlayerState.currentHealth / MaxHealth`，不订阅事件、不缓存。

**为什么拉取式**：现有 `_statLayers` 只增不减（`RemoveUpgrade` 明确拒绝 `Numeric`），压进去就无法干净拆卸；拉取式装卸只是增删实例。

### 6.4 接入点

| 位置 | 改动 |
|---|---|
| `UpgradeEffectManager.ComputeDamage` | 去掉定值攻击力与转化器，只保留伤害%与乘区（被动 / 道具出口） |
| 新增武器出口（`GetFinalDamage` 调） | `ComputeDamage(base) × 攻击力 / 100` |
| `GetAttackSpeedMultiplier` | `+ AttackSpeedPercent` |
| `PlayerState.MaxHealth` | `(基础 + 天赋 + 定值) × (1 + MaxHealthPercent)` |
| `ActiveSkillInventory.TryActivate` | CDR 与专注同池相加后 clamp |
| `EnemyManager` 经验结算 | `+= ExpPercent` |
| `EnemyStatusBurn.Tick` / `EnemyStatusDisease.Tick` | 每跳 `× DotMultiplier` |
| `PlayerState.HandleDeath` | 先扣饰品复活次数 |
| `Enemy.TakeDamage` | 嵌伤扣减该敌人减伤值 |
| `HitFeedbackManager.OnPlayerHitEnemy` | 炼狱导管（事件需扩目标/来源参数） |

### 6.5 影响面

`AccessoryLoadout.IsSwappable`、`EquipmentVariantRules.IsEquippableCategory/Validate`、`UpgradeEffectManager.ApplyUpgrade/RemoveUpgrade/ResetAll/_passiveSlotUsers`、`UpgradePoolSampler.CollectAccessories/CollectUnified`、`UpgradeChoiceManager` 槽位上限、`UI/PassiveSkillRow`、`UpgradeCard` 标签——约 8 处仍写死 `AttackPassive || TimedPassive`。

落地前先加 `UpgradeCategoryRules.OccupiesPassiveSlot(category)` 统一判定，再加 `Accessory`，避免漏一处导致「装上了但不算槽 / 拆不掉」。

### 6.6 存档

- `RouteUpgradeSaveState` 目前只有 `upgradeId / level`，需加防身护符剩余次数。
- `FakeRouteRuntime.Checkpoint` 存 `heroConfig.maxHealth`、恢复按它算比例，漏了天赋与局内加成；加入力士百分比后会更失真，必须改用 `PlayerState.MaxHealth`。

## 7. 实施批次

| 批次 | 内容 | 验收 |
|---|---|---|
| 0 | `Accessory` 分类 + `AccessoryDefinition` + 拉取式运行时 + 武器攻击力倍率 + 攻击护符竖切 | 装上生效、换下完全还原、卡面数值与真实效果一致 |
| 1 | 纯数值组：攻击、冷却、升级、力士、霸王 | 各件单独装卸；力士上限与当前血量增量；霸王转化向下取整 |
| 2 | 条件组：无伤、狂战士、防身 | 满血/缺血实时启停；复活先饰品、用尽移除、读档次数 |
| 3 | 战斗事件组：持续伤害、嵌伤、炼狱导管、精密 | 每跳 DoT；减伤可为负；每手势一次冷却；N 计数 |

每批都要回归：满槽换装 / 跳过流程、旧档（含 checkpoint）、教学关与 V1 道具。

## 8. 现状数据与风险（本轮实读）

- `EquipmentPoolConfig`：20 行 = 8 主动 + 8 旧饰品 + 4 测试变体，全部 `tier=1`、只有一段圈数；其中 6 件旧饰品仍 `weight=100`（`TimedFireAOE=0`），**「暂时停用」尚未落到配置**。
- 场景 `EndlessRunController.debugForceEliteDropsFirstCircle = true`，首圈强制掉箱，属测试配置。
- `IEffectExecutor` 注册表全项目 0 处注册；`BattleHUD` 等 UI 不读取装备效果。
- `UpgradeEffectManager.Remove.cs` 明确拒绝非占槽类拆卸；`Numeric` 没有可逆减法。
- 属性池 14 行，品质权重 精良 / 传说 = 0（占位）。
- `GetChargeLevelMultiplier` 无调用点（蓄力等级无伤害收益）。

## 9. 边界

- 批次 0 已按用户 2026-11-26「开工」授权落地（见 §11）；**批次 1–3、池配置、正式数值仍不授权**。
- 不改池、不删旧资产 / GUID、不调场景。
- 不做完整《怪物猎人》式动作值数据迁移。
- 不定稿正式平衡、品质 / 等级矩阵、掉落概率。
- 12 件饰品之外的旧被动（震荡、蛇形喷射、冲击波、回旋波、连锁弹射、箭矢齐射、虚幻武器、连珠箭雨）不属于本轮内容。

## 10. 仍需策划拍板

1. 炼狱导管：每次减多少秒、灼烧百分比与持续时间的具体值。
2. 嵌伤：DoT 是否计数（建议否）、格挡是否计数（建议是）、下限值。
3. 精密：共享血量组按实例还是按组计数。
4. 锐意每级 +2、霸王 25/20/15 是否作为正式值。
5. 各饰品的品质 / 等级矩阵与正式数值。

## 11. 批次 0 实现记录（2026-11-26，未验收）

**授权**：用户回复「开工吧」，范围为「`Accessory` 分类 + `AccessoryDefinition` + 拉取式运行时 + 武器攻击力倍率 + 攻击护符竖切」。未改池、未改旧资产、未调场景。

### 11.1 新增文件

| 文件 | 内容 |
|---|---|
| `Assets/Scripts/Data/AccessoryDefinition.cs` | `AccessoryDefinition : UpgradeDefinition` + `AccessoryLevelConfig` + `AccessoryEffectTypes` |
| `Assets/Scripts/Data/UpgradeCategoryRules.cs` | `OccupiesPassiveSlot` / `IsSlotEquipment` 单一判定 |
| `Assets/Scripts/Core/AccessoryEffectRuntime.cs` | 拉取式运行态（Equip / Unequip / Clear + `AttackPowerPercent`） |
| `Assets/ScriptableObjects/Equipment/Accessories/Accessory_AttackCharm.asset` | 攻击护符（普通 Lv1，3 行：8% / 11% / 14% 占位值；**未入池**） |

### 11.2 改动文件

- `UpgradeDefinition`：枚举末尾加 `Accessory`（不改旧值）。
- `UpgradeEffectManager`：`_attackPowerFlat`、`AttackPowerBase = 100`、`GetAttackPower()`、`ComputeWeaponDamage()`；`ResetAll` 清空运行时。
- `UpgradeEffectManager.Apply/Remove`：`Accessory` 走 `ApplyUpgradeAtLevel` → `AccessoryEffectRuntime.Equip`；拆卸走 `Unequip`，不进触发模块。
- `AccessoryLoadout` / `EquipmentVariantRules` / `EquipmentLoadout` / `UpgradePoolSampler`：占槽判定收敛到 `UpgradeCategoryRules`。
- `DefaultUpgradeDescriptionFormatter`：新增 `Accessory` 分支（每级绝对值填充 `{0}`）。
- `AttackSystem.Utils.GetFinalDamage` / `AttackSystem.Unlock`：改用 `ComputeWeaponDamage`。
- `IUpgradeStatSink.AddAttackPowerBonus`：改为累加武器攻击力定值，不再写入 `atk` 固定值层。
- `CombatDataTableWindow.Upgrades`：`accessory_attack_percent` 展示 `accessoryLevels`。

### 11.3 验证（Play Mode 实测）

| 步骤 | 结果 |
|---|---|
| 装备前 | attack=100.00，weapon(30)=30.00，passive(30)=30.00，slots=0 |
| 装备攻击护符 Lv1 | attack=108.00，weapon(30)=32.40，**passive(30)=30.00**（不吃攻击力），slots=1，level=1，acquired=1 |
| 卸下 | attack=100.00，weapon(30)=30.00，passive(30)=30.00，slots=0，level=0，acquired=0，运行时为空 |
| 快照式重复 `ApplyUpgrade` | 保持 Lv1（不叠成 Lv2），slots 不重复 |
| 重复 `Equip` 同一资产 | 运行时仍 1 件，攻击力% 不重复计数 |
| 编译 | 成功，0 error；运行时 Console 0 error |

### 11.4 未覆盖 / 后续

- 攻击护符**未加入** `EquipmentPoolConfig`，自然流程抽不到；只在 Play Mode 用 API 验证。
- 锐意资产仍是每级 +1（现为 +1% 武器伤害），尚未按 §4.1 重标为 +2；属批次 1。
- 满槽替换、同款换品质、读档恢复尚未跑（需要第二个变体 / 池配置）。
- 池里 6 件旧饰品仍 weight=100，未处理。

## 12. 12 件饰品全部实现（2026-11-26，批次 1–3 机制，未验收）

**授权**：用户回复「先把要做的饰品内容先实现，我后续再验收攻击力的改动和饰品」。
本轮把 12 件的机制、接入点与资产全部实现；**仍未加入装备池**，未调场景，未改旧资产。

### 12.1 运行时与接入点

| 饰品 | effectType | 接入点 |
|---|---|---|
| 攻击护符 | `accessory_attack_percent` | `GetAttackPower()` → 武器伤害 |
| 无伤护符 | `accessory_full_health_attack_percent` | 同上，满血时计入 |
| 狂战士护符 | `accessory_berserk` | `GetAttackPower()` + `GetAttackSpeedMultiplier()`，按缺失生命分档 |
| 霸王手镯 | `accessory_life_to_attack` | `GetAttackPower()` 定值部分：`floor(MaxHealth / {0}) × {1}` |
| 力士护符 | `accessory_max_health_percent` | `PlayerState.MaxHealth`：`(基础+天赋+定值) × (1+%)`；装/卸时当前血量补/扣增量 |
| 冷却护符 | `accessory_cooldown_reduction` | `ActiveSkillInventory.TryActivate`：与专注同池相加 |
| 升级护符 | `accessory_exp_percent` | `EnemyManager` 击杀经验：与智慧同池相加 |
| 持续伤害护符 | `accessory_dot_percent` | `EnemyStatusBurn.Tick` / `EnemyStatusDisease.Tick`：每跳 ×倍率 |
| 嵌伤护符 | `accessory_shred` | `Enemy.TakeDamage`：直接命中后累加 `shreddedDamageReduction`（cap），`GetDamageMultiplier` 应用；DoT 不计数 |
| 炼狱导管 | `accessory_infernal_conduit` | `HitFeedbackManager` → `AccessoryEffectRuntime.HandlePlayerHit`：只认武器/主动技能；减所有主动冷却（每手势一次）+ 按各自伤害附灼烧 |
| 精密手镯 | `accessory_precision` | `AttackSystem` 5 个招式：先取目标数再算伤害；N=1 ×(1+2X)，N≥2 ×(1+X/N) |
| 防身护符 | `accessory_revive_charges` | `PlayerState.HandleDeath`：先用饰品次数，用尽移除；`RouteUpgradeSaveState` 存剩余次数 |

其他改动：

- `HitFeedbackManager.OnPlayerHitEnemy` 事件扩为 `(float damage, Enemy enemy, HitFeedbackSource source)`；订阅方 `PlayerState` 同步更新。
- `AccessoryEffectRuntime` 扩为全部拉取式读数 + 复活次数 + 炼狱导管手势门。
- `PlayerState.ResetPlayer`：`ResetAll` 后把当前血量夹回新上限（力士）。
- `FakeRouteRuntime.Checkpoint`：存档 `maxHealthAtSave = PlayerState.MaxHealth`；恢复时先算比例、重放升级后按**最终上限**落位；恢复防身护符剩余次数。
- `AttackSystem.TryExecuteAttack` / `ActiveSkillRunner.TryActivate`：调用 `BeginAttackGesture()`。
- 炼狱导管灼烧：低伤害命中时按“跳数”兜底，保证至少 1 点/跳（否则 10 伤害 × 10% ÷ 3 跳 = 0）。

### 12.2 资产（全部 `visibleLevel=1`，3 行；未入池）

| 文件 | 品质 | Lv1 / Lv2 / Lv3（占位值） |
|---|---|---|
| `Accessory_AttackCharm` | 普通 | 攻击力 +8% / +11% / +14% |
| `Accessory_FullHealthCharm` | 精良 | 满血攻击力 +12% / +16% / +20% |
| `Accessory_BerserkCharm` | 精良 | 每损失 10%：攻击 +2% / +2.5% / +3%，攻速 +1% / +1.5% / +2% |
| `Accessory_MaxHealthCharm` | 精良 | 生命上限 +10% / +15% / +20% |
| `Accessory_LifeToAttackBracelet` | 传说 | 每 25 / 20 / 15 生命上限 → +1 攻击力 |
| `Accessory_CooldownCharm` | 普通 | 冷却 -8% / -12% / -16% |
| `Accessory_ExpCharm` | 普通 | 经验 +8% / +12% / +16% |
| `Accessory_DotCharm` | 精良 | 持续伤害 +10% / +15% / +20% |
| `Accessory_ShredCharm` | 精良 | 每击减伤 -2% / -3% / -4%，上限 -20% / -25% / -30% |
| `Accessory_InfernalConduit` | 传说 | 冷却 -0.5 / -0.8 / -1.2 秒，灼烧 10% / 15% / 20%，3 秒 |
| `Accessory_PrecisionBracelet` | 精良 | 单目标攻击力 +15% / +20% / +25% |
| `Accessory_ReviveCharm` | 精良 | 1 / 1 / 2 次复活，回复 50% / 60% / 70% |

全部通过 `EquipmentVariantRules.Validate`；卡文由 `DefaultUpgradeDescriptionFormatter.FormatAccessory` 填充。

### 12.3 Play Mode 实测结果

| 项 | 结果 |
|---|---|
| 攻击护符 | attack 100→108，weapon(30) 30→32.40，被动仍 30 |
| 力士 | max 100→110，hp 100→110；卸下 110→100；带伤卸下 105→95 |
| 霸王 | max 100 → flat 4 → attack 104，weapon 31.20；力士+霸王 max 110 → flat 4 → attack 104 |
| 无伤 | 满血 attack 112，受伤 100 |
| 狂战士 | 满血 attack 100/AS 1.000；50% 血 attack 110/AS 1.050 |
| 持续伤害 | 5 点 1 秒灼烧：无饰品 -5；带饰品 -6（round(5×1.1)） |
| 嵌伤 | 单次命中削 2%，`GetDamageMultiplier` 1.000→1.020；DoT 不计数；15 次封顶 20%，倍率 1.200 |
| 炼狱导管 | 冷却 10→9.50（首次）、同手势第二次仍 9.50、新手势 9.00；低伤害灼烧至少 1/跳 |
| 精密 | N=1 ×1.30、N=2 ×1.075、N=3 ×1.05；weapon(30) 39.00 / 32.25 |
| 防身 | 1 次复活：致死→回复 50%，次数 0，饰品移除、槽位 0 |
| 冷却护符 | 主动技能基础 CD 6.00 → 带饰品 5.52（×0.92） |

编译 0 error；Play Mode 运行期 Console 0 error。

### 12.4 未验证 / 后续

1. **已入池**（2026-11-26 第二轮，见 §13）：12 件可正常抽取；旧 8 件与 4 个测试变体已从池中移除（资产保留）。
2. 锐意仍每级 +1（= +1% 武器），未按 §4.1 重标 +2。
3. 经验护符只验证了运行时读数，未跑“击杀→宝石”整链。
4. 精密只验证了伤害公式与接入顺序，未跑真实手势多点命中。
5. 读档恢复（力士上限 / 防身次数）代码已改，未实机跑路线检查点。
6. 满槽替换、同款换品质需要第二个变体才能验。
7. UI：卡片仍显示“被动”标签；正式“饰品”标签与图标由 UI 线处理。

## 13. 入池与池清理（2026-11-26，用户指令）

**指令**：“入池且移除不在规划内的内容”。

### 13.1 改动

- **加入 12 件饰品** 到 `Assets/ScriptableObjects/Equipment/EquipmentPoolConfig.asset`：全部 `tier=1`、`weight=100`。
- **从池中移除**（资产 / GUID **保留**，符合交接文档红线）：
  - 旧 8 件饰品：`charge_hit_shockwave`、`timed_fire_aoe`、`charge_shockwave`、`return_wave`、`chain_bounce`、`arrow_volley`、`phantom_weapon`、`timed_arrow_volley`。
  - 4 个测试变体：`test_active_fire_line_fine`、`test_active_fire_line_legendary`、`test_timed_fire_aoe_fine`、`test_timed_fire_aoe_legendary`。
- **火龙舌基础行** `active_fire_line`：`weight 0 → 100`。原因：它原本靠两个测试变体才能掉；删掉测试变体后若不恢复基础行，火龙舌会变成永远抽不到。若你要它暂不可用，把这行改回 0 即可。

### 13.2 结果

- 池：**20 行 = 8 主动（影之武装） + 12 饰品**，全部 `tier=1`、`weight=100`，无 weight 0。
- 圈数阶段仍是占位配置（只有 tier 1，权重 1）；正式档位 / 权重待用户填。
- 抽池模拟：连续 3 次 `Draw(1, 3)` 均返回 3 个候选、无配置错误。

### 13.3 未动

- 旧饰品 / 测试变体的**资产与 GUID 未删**；它们只是不在装备池里。
- V1 的 `UpgradePoolConfig` 未改（V2 不走它，且要保留 V1 / 教学兼容）。
- 场景 `EndlessRunController.debugForceEliteDropsFirstCircle` 仍是测试开关，未关。

## 14. 测试配装：出击自带饰品 / 影之武装（2026-11-26）

**背景**：用户问「原本测试用进游戏就自带的装备升级功能还能用吗？能否自选饰品或装备出击验收？」

### 14.1 旧测试功能的现状

| 功能 | 状态 |
|---|---|
| `EndlessRunController.startingChoices` | **仍可用**，但 `GrantChoices` 只发**属性 / 升级三选一**（`_pendingLevelUps`），不会发饰品或影之武装。 |
| `EndlessRunController.debugForceEliteDropsFirstCircle` | **仍可用**：首圈 N1/E0 全敌强制掉装备宝箱。 |
| 旧装备池测试变体 | 已从池中移除（§13），但资产保留。 |

### 14.2 新增：测试配装

| 文件 | 作用 |
|---|---|
| `Assets/Scripts/Data/TestLoadoutConfig.cs` | 配置资产：`enabled` + `accessories`（饰品）+ `armaments`（影之武装） |
| `Assets/Scripts/Core/TestLoadoutService.cs` | 应用服务：按真实槽位上限装备，失败打 Warning |
| `Assets/Scripts/Core/TestLoadoutApplier.cs` | 场景登记器（`[DefaultExecutionOrder(-1000)]`） |
| `Assets/Scripts/Editor/TestLoadoutWindow.cs` | 菜单 `一夫当关/测试配装（出击自带）`：勾选、清空、立即应用 |
| `Assets/ScriptableObjects/Equipment/TestLoadout.asset` | 配置资产实例 |
| `Assets/Scenes/Battle.scene` 根物体 `TestLoadout` | 挂 `TestLoadoutApplier` 并引用上面的资产 |

**应用时机**：`PlayerState.ResetPlayer` → `ResetAll` → 当前血量夹回上限 → `TestLoadoutService.ApplyIfConfigured()`。
所以每次开新关 / 重开都会带上；`ResetAll` 不会冲掉。

**约束**：不绕过真实槽位上限（饰品 2 + 天赋，主动 2 + 天赋）；同款不重复；超过上限的条目失败并打 Warning，不扩槽。

### 14.3 用法

1. 菜单 `一夫当关/测试配装（出击自带）`；
2. 勾选要带的饰品 / 影之武装（可随时“清空选择”）；
3. 直接 Play 并开始关卡 → 自动装备；
4. Play 中也可点「立即应用到当前局」（无需重开）；
5. 测试完取消 `enabled` 或删除场景根物体 `TestLoadout` 即恢复正常开局。

### 14.4 验证

选 攻击护符 + 冷却护符 + 染病，Play → `StartStage` 后：

- 饰品槽 2/2，运行时 = `accessory_attack_charm Lv.1` + `accessory_cooldown_charm Lv.1`；
- 影之武装 1 件 = 染病 Lv.1；
- attack 108.00、weapon(30)=32.40、CDR=0.08。

验证后已把配置清空（`accessories=0, armaments=0`，`enabled=true`），场景保存且未 dirty。

## 15. 装配后的战斗数值自测（2026-11-26，工程自测，非验收）

**目的**：不只验证读数，而是让攻击真正命中敌人，比对 `Enemy.currentHealth` 的实际掉血与公式预期。

### 15.1 方法

- 测试期间禁用 `Tutorial Director`、清 `TutorialAttackGate`、强制 `Time.timeScale=1`（退出 Play 后场景恢复原状）；
- 用 `AttackSystem.TryExecuteAttack` 发动真实攻击，等命中后读 HP 差；
- 预期值 = `ComputeWeaponDamage(招式基础, N) × (1 - 范围惩罚) × 敌人伤害倍率`；
- 同一敌人先回满血再打，避免击杀干扰。

### 15.2 结果（预期 = 实际）

| 配装 | 攻击力 | 预期 | 实际 |
|---|---|---|---|
| 无饰品（基准） | 100 | 20.00 | 20.00 |
| 攻击护符 +8% | 108 | 21.60 | 21.60 |
| 攻击护符 + 精密（N=1） | 108 | 28.08 | 28.08 |
| 力士 + 霸王（上限 110） | 104 | 20.80 | 20.80 |
| 狂战士（50% 血） | 110 | 22.00 | 22.00 |
| 无伤（满血） | 112 | 22.40 | 22.40 |
| 嵌伤（0.02 / 0.04 层） | 100 | 20.40 / 20.80 | 20.40 / 20.80 |

- 炼狱导管：真实命中后灼烧挂上，主动冷却 -0.5 秒（另有自然流逝的少量冷却）。
- 实际跳字（`HitFeedbackManager` 记录）与 HP 差一致，没有重复结算 / 零伤害 / 异常大数。

### 15.3 观察与风险

1. **攻击是异步命中**：戳击约 3.0 秒后才结算，斩击约 2.5 秒；`TryExecuteAttack` 返回 false 不代表没打到（视觉门/动作锁会拒绝下一次，但上一次的延迟命中仍可能落在下一个测量窗口）。这是测试节奏问题，不是玩法 bug。
2. **炼狱导管 Lv3**（-1.2 秒/手势）配高攻速可能连续触发，接近永久减 CD；建议正式数值时加“每秒最多减多少”或触发间隔。
3. **精密 Lv3** 单目标 +50%（2×25%），可能是单目标最强件；需与攻击护符对比。
4. **霸王 Lv3** 满配 468 血 ≈ +31% 攻击力，再乘攻击力% 可到 +50% 左右；需整局节奏验证。
5. **嵌伤** 封顶 +20%~30% 受伤增加，与所有其它增伤相乘，对 Boss / 高血量目标可能过强；封顶值建议按 Boss 单独审。
6. 无伤与狂战士互斥（满血 / 缺血），同槽竞争合理，未发现叠加异常。

测试结束：Console 0 error，场景未 dirty。
