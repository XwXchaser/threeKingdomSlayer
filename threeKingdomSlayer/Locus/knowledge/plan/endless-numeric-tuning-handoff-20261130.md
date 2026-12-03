---
id: kd_b5042175-4637-4002-83cc-52923a4dc6eb
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 无尽 Demo 数值调整与测试交接（2026-11-30）

> 交接目的：把这一轮的**数值口径、真源位置、改动清单、实测数据、已知问题**一次写清，换到别处可以接着做。
> 设计口径以 `design/endless-difficulty-curve.md` 为准；实测原始数据见 `plan/endless-bot-experiments-20261130.md`；总入口 `plan/endless-demo-handoff-20261129.md`。
>
> **回血口径更正（用户确认）**：Boss 给出回复玩家 **25% 最大生命值**的道具；无尽箱子也能回血，回复 **10% 最大生命值**。波次自动回血仍关闭，用户否决过每波回 25%。当前工程 Boss 包子实际飞到玩家后固定回复 20 点，尚不等于上述 25% 道具口径；道具的持有 / 使用时机不在此擅定。无尽箱子当前代码是 50% 概率回 10% 最大生命，否则回 50% 大招充能；是否保留此概率与另一分支，并非本次新确认的规则。
>
> **最新体验反馈（用户）**：当前最大问题是节奏不好——玩家操作频繁、需要操作的内容量很大，但获得升级和装备的节奏不够快，Build 也尚未实现。后续分析需把操作负担、有效成长与装备 / Build 形成一起看，不能只按生存轮数或单波时长判断。

---

## 0.0 本轮部署快照（2026-11-30，待用户手动测试）

本节为下文历史数值和波次描述的更正，勿把旧的“每波约 1000 / 每圈 4 箱 / 尚未做变体”当成现状。

- 第一圈 `N1_A`、`E0_A`、`N2_A`、`N3_A` 的经验倍率 ×1.30；N3 第 2 波修正到约 1300 XP。按实际敌人基础经验、无经验加成静态核算，两条路均约 **14296–14300 XP / 17 次升级**；第 2 圈配置经验倍率未调。
- E0 第 2 波、N2 / N3 第 1 波各把一只 1011 替换成 2011，A / C2 均配置；新增精英放在波次靠后。两条路线每内部圈 **5 名精英与 1 个 Boss = 6 次装备机会**，敌人总数不变。N2 第 4 波 A / C2 连续空排从 3 排压到 2 排。
- 新增无尽专用 `Assets/RouteData/Endless/Rewards/EquipmentPool_Endless.asset`，**33 个变体、21 个种类**；只在无尽期间切换，结束恢复剧情池。染病 Lv1–5、抡斧 / 持续伤害护符 / 冷却护符 / 霸王手镯 Lv1–3 已入池；所有档位均 1、每个变体权重 100。样板种类因此比单变体种类更常出现，高等级也可早期出现。
- 无尽染病 Lv1–5 完整持续总伤 **24 / 40 / 60 / 80 / 108**，持续 **4 / 4 / 5 / 5 / 6 秒**，CD **6 / 5 / 5 / 4 / 3 秒**，Lv3 起智能传播。疾病每跳保留小数以免持续伤害护符的 +10% 被取整抹掉；其余四类样板沿用现有逐级数据。疾病精度修正作用于通用运行逻辑，不限无尽。
- 完整编译成功、Console 无 error；静态核算与纯内存测试验证了左右 17 次 / 6 次、奖励抽取同次去重、同款替换和疾病单跳 3 → 3.3。**未实跑整局，≤20 秒 / 构筑感受 / 手动操作负担待用户验收。** Boss 固定 20 点与 25% 目标差异未在本批修改。

---

## 0. 一句话现状

玩家成长是「固定卡的线性成长」，所以难度曲线全部做在敌人身上：**圈 1 血量 1.0**、之后按台阶（1.15/1.15/1.30/1.30/1.50）；**每波压到 6~9 人、约 10~20 秒**。用户确认的回血来源包括 **Boss 给的 25% 最大生命回复道具**和**无尽箱子的 10% 最大生命回复**；波次自动回血关闭。Boss 25% 与当前固定回血实现尚不一致，见 §2.3。机器人已会晚格挡、挡飞行物、放大招/主动技能，但**不会招架**。

---

## 1. 设计口径（用户本轮拍板，优先级最高）

1. **玩家成长是线性的**：卡固定（攻 +5、血 +20 …），选择只决定分配，不产生“非线性成长”。
   ⇒ 手感曲线只能由**敌人血量台阶**制造（难—易交替）。
2. **圈 1 血量必须 1.0**，不允许对圈 1 打折。
3. **每波通关 ≤20 秒**（先按 30 秒做过一版，后收紧到 20 秒）；允许给节点加更多波次来补经验节奏。
4. **波次阵列空排不允许超过 2**（当前做到 ≤1）。
5. **Boss 给出回复玩家 25% 最大生命的道具；无尽箱子也能回复 10% 最大生命**。波次自动回血 25% 被否（“太多了”）；Boss 道具持有 / 使用时机及箱子回复概率不在此擅定。
6. 数值提升要有感知：敌人血量要卡在**刀数阈值**上（连招累计 0.2/0.5/1.0/1.2/1.5 倍攻击力）。

参考：
- `design/endless-difficulty-curve.md`（本轮新增：线性成长 × 敌人台阶 × 五种取舍）
- `design/gameplay-progression-loop.md` §3.3–3.4（属性/装备边界）
- `design/endless-mode-design.md`（无尽拓扑、刷怪、计分）
- `plan/in-run-numeric-deployment-plan-20261129.md`（旧方案，顶部已加更正注记）
- `plan/endless-bot-experiments-20261130.md`（逐跑次实测记录）

---

## 2. 当前配置（真源）

### 2.1 无尽控制器（`Assets/Scenes/Battle.scene` 上的 `EndlessRunController`）

| 字段 | 值 | 说明 |
|---|---|---|
| `hpMultiplierPerCircle` | `1, 1.15, 1.15, 1.30, 1.30, 1.50` | 按圈查表；超出沿用最后一格；圈 1 = 1.0 |
| `startHpScale` | 1.0 | 表为空时才走旧公式 |
| `startDamageScale` | 0.5 | 圈 1 敌人伤害冷启动补偿（玩家无天赋/装备） |
| `startAttackSpeedScale` | 0.8 | 同上，攻速 |
| `expGrowthPerCircle` | 1.5 | 每圈经验 ×1.5 |
| `endlessExpCurve` | `Assets/ScriptableObjects/ExpCurve/ExpCurve_Endless.asset` | 60 级 / 每级 ×1.04 / 总需求 142,797 |
| `waveClearHealPercent` | **0** | 波次自动回血关闭；不代表其他回血来源关闭 |
| `cratesPerWave` / `cratePrefab` | 0 / `Prop_Crate_Breakable` | 每波额外刷箱已关；场景/路线本身会按节点生成箱子 |
| `debugForceEliteDropsFirstCircle` | false | 测试开关已关 |

### 2.2 属性卡（`Assets/ScriptableObjects/Upgrades/Definitions`）

| 卡 | 每次 | 变体（精良/传说） |
|---|---|---|
| 攻击力 | +5 | +8 / +11 |
| 生命上限 | +20 | +30 / +45 |
| 攻速 | +3% | +4.5% / +6.75% |
| 减伤 | +2% | +3% / +4.5% |
| 破防阈值 | +20 | +30 / +45 |
| 幸运 | +10% | +15% / +22.5% |

- 品质权重：`AttributePoolConfig.qualityWeights` = 1 / 0.06 / 0.017（普通/精良/传说）。
- 保底：`pityFineStep 0.03 / max 0.22`、`pityLegendaryStep 0.0055 / max 0.06`。
- 幸运系数：`AttributePoolConfig` 与 `EquipmentPoolConfig` 均为 `luckFineWeightPerPoint=1.0`、`luckLegendaryWeightPerPoint=0.5`。
- 攻速在属性池的权重：30（其他 100）。

### 2.3 敌人

| 改动 | 值 | 文件 |
|---|---|---|
| 109 冲锋破防加成 | 100 → **60** | `Assets/Resources/EnemyPrefabs/Enemy_109.prefab` |
| 精英骑兵 2109 血量 | 400 → **260** | `Enemy_2109.prefab` |
| 精英旗手 2013 血量 | 100 → **260** | `Enemy_2013.prefab` |
| BOSS 回血道具 | **目标：回复玩家 25% 最大生命**；当前 `bossHealAmount = 20`、包子飞到玩家后固定回血，和目标不一致 | `EnemyManager`（场景组件 / 脚本） |

- 精英变体：2011（持剑）/ 2013（旗手）/ 2109（骑兵），均已注册进 `EnemyPool`，`EndlessEnemyThreat` 有对应条目（minCircle=999，只由手写波次投放）。
- 精英标识：`EnemyHealthBar` 的 `eliteTag*`（血条上方金色「精英」），判定 = `dropsEquipment && !isBoss`。

### 2.4 无尽关卡卡（`Assets/RouteData/Endless/Battles/*.asset`）

| 节点 | 波次人数 | 血量倍率 | 伤害倍率 | 经验倍率 |
|---|---|---|---|---|
| N1（A/C2） | 5 | 0.55（约 55 血） | 1 | 2.5（约 1,000 经验） |
| E0（A/C2） | 6 / 9 / 7 / 6 / 6 | 前 3 波 0.55；后 2 波 1.0 | 1 | 每波重算到约 1,000 |
| N2（A/C2） | 6 / 6 / 6 / 6 + BOSS | 1.0 | 非 BOSS **0.8**；BOSS 1.0 | 约 1,000/波 |
| N3（A/C2） | 6 / 6 / 6 / 6 + BOSS | 1.0 | 1.0 | 约 1,000/波 |

- **每个波次：非空排之间最多 1 排空，第 1 排不允许为空**（空首排会导致波次永远不结束，见 §5.4）。

---

## 3. 代码改动（按主题）

| 主题 | 文件 | 要点 |
|---|---|---|
| 按圈血量台阶 | `Assets/Scripts/Managers/EndlessRunController.cs` | `hpMultiplierPerCircle` 查表；表空时回退旧公式 |
| 无尽经验曲线 | 同上 | 开局注入 `endlessExpCurve`，结束恢复原曲线；`expGrowthPerCircle` |
| 波次回血 | 同上 | `waveClearHealPercent` + `OnWaveCompletedForHeal`（现为 0，保留开关） |
| 波次箱子 | 同上 | `cratePrefab/cratesPerWave/crateOffset`；现关闭，场景按节点生成 |
| 跑测埋点 | `Assets/Scripts/Utils/LevelTelemetry.cs` | `run_begin/run_end/circle_begin/node_begin/node_end/travel/choice`；`damageTaken`；`run_end` 立即落盘 |
| 选卡事件 | `Assets/Scripts/Core/UpgradeChoiceManager.cs` | `OnEquipmentAction(equip/replace/skip)`；满槽 API（`AwaitingReplacementPick` 等） |
| 破防缩放 | `Assets/Scripts/Player/Combat/PlayerGuard.cs` | 冲锋破防加成按 `BaseThreshold / Threshold` 缩放；新增 `BaseThreshold` |
| 无尽箱子奖励 | `Assets/Scripts/Prop/BreakableProp.cs` | `endlessHealOrCharge`：50% 回 10% 血 / 50% 回 50% 大招；`SetInstanceId`；`EndlessMode` |
| BOSS 包子 | `Assets/Scripts/Enemy/EnemyManager.cs` | 当前使用 `bossHealAmount` 定值回血；**25% 最大生命道具为用户确认口径，尚不能按当前代码宣称已落地** |
| 飞行物进度 | `Assets/Scripts/Enemy/EnemyProjectile.cs` | `FlightProgress` / `HasArrived` |
| 机器人 | `Assets/Scripts/Utils/BattleAutoPlayer.cs` | 满槽换装、`buildStyle`（Balanced/Attack/Health）、放大招/主动技能、晚格挡（`TimeToStrike<=0.25`）、挡飞行物（`FlightProgress>=0.7`）、无敌不防御、破防条 >0.85 松手 |

---

## 4. 测试方法（可复现）

1. 打开 `Assets/Scenes/Battle.scene`，Play。
2. 直接 `EndlessRunController.Instance.StartEndlessRun()`（等价于选关页「无尽关」入口），再在场景里加一个 `BattleAutoPlayer`：
   - `autoStart=true`、`attackInterval=0.4`、`useDefense=true`、`defendChance=0.9`、`bossQTEMode=Suppress`、`recordTelemetry=true`、`buildStyle=Balanced`。
3. 遥测：`Library/Locus/telemetry/run-*.jsonl`；报告：`Library/Locus/tmp/bot/run-report.txt`。
4. 解析：按 `type` 过滤 `wave_end.duration` / `node_end` / `choice`；`circle`、`node` 已写入每条事件。
5. 注意事项：
   - **不要在 Play Mode 里改场景资产**；退出后再改并保存。
   - 波次卡的第 1 排必须有敌人（空首排 = 卡死）。
   - 剪人数后要**重算该波 `expMultiplier`**（目标约 1,000/波），否则升级节奏会掉。

---

## 5. 实测结果

### 5.1 跑次总表（节选，完整见 `plan/endless-bot-experiments-20261130.md`）

| 跑次 | 配置 | 结果 |
|---|---|---|
| 1 | 改前数值 | 圈1 N2 第1波死（Lv5，3.5 min） |
| 3 | 波经验拉平 + 60 级曲线 + 属性重填 | 圈2 N2 第1波（Lv21，9.3 min） |
| 12 | + 波次回血 25% + 伤害 0.5 | 圈3（Lv33，18 min） |
| 13 | 关波次回血、机器人晚格挡/挡箭 | 圈3（Lv27，11 min） |
| 14 | N2 伤害 ×0.8 | 圈1 4:45、圈2 9:00、11 min 进圈3 |

### 5.2 每波时长（关键三版）

- **30 秒目标版**（N2 10/10/11/11、E0 8/8）：27 波里 1 波超 30 s（E0 第4波 30.5 s）。
- **20 秒目标 + 空排 ≤2**：19 波里 3 波超 20 s（N2 第2波 20.7、N2 第4波 30.1、E0 第5波 24.7）。
- **压到 6/9 人 + 空排 ≤1（当前）**：首轮观察 E0 在 ~100 s 内清完、Lv8；逐波完整数据待补（本轮最后一条跑测未跑满一圈）。

### 5.3 数值感知（刀数阈值）

1012 在 55 血（N1 / E0 前 3 波）：

- 攻击 100 / 105（0~1 张攻击卡）→ **3 刀**（0.5×105 = 52.5 < 55）
- 攻击 110（2 张攻击卡）→ **2 刀**（0.5×110 = 55）

⇒ 第二张攻击卡就能看到「3 刀变 2 刀」。100 血的敌人要攻击 200 才 2 刀，前期到不了，所以前几波必须用 55 血。

### 5.4 卡死与修复

- **空首排**：N2_C2 第4波被剪成第1排空 → 后续敌人不前进、波次永不结束（长跑 150 s 无变化）。已修复：把 1 只怪移回第 1 排；并加了「第 1 排不许为空」的处理规则。
- 机器人卡死判定已从「出招次数」改为「存活敌人数」（空挥不再算进展）。

---

## 6. 已知问题（按优先级）

1. **N2 第4波仍可能超 20 s**：构成是 4 个盾卫（1021，150 血、正面格挡）+ 精英旗手 2013（260 血）+ 弓手；机器人为破盾要上挑，节奏慢。可选：减 1~2 个盾卫、把 2013 移到 BOSS 波、或 2013 血量再降到 200。
2. **E0 第4波是唯一尖峰**：精英骑兵 + 2 盾 + 7 弓，单波掉血 60~88。可选：该波伤害 ×0.8，或减 1~2 个弓手。
3. **机器人不会招架**：109 冲锋仍需靠防御硬吃（破防已从 100 降到 60）。当前数据是“不会招架的玩家”的下限。
4. **经验倍率与人数耦合**：每次改人数都要重算 `expMultiplier`（目标 1,000/波），否则升级节奏会掉。
5. **装备 tier 仍是全 1**：传说（霸王手镯/炼狱导管）第 1 圈就会出；需要 Lv2/3 变体 + `EquipmentPoolConfig.stages`。
6. **`Assets/ScriptableObjects/Equipment/TestLoadout.asset` 当前为空**（非本轮改动，可能是测试窗口清空），跑测因此没有起始装备。

---

## 7. 下一步建议

1. 用当前 6/9 人配置**完整跑 1~3 圈**，把每波 `wave_end.duration` 全部导出，确认 ≤20 s；只对超标的波再减 1 人。
2. 修 N2 第4波（盾卫/精英旗手）与 E0 第4波尖峰（见 §6.1/6.2）。
3. 先区分回血口径与实际实现：Boss 目标是给 25% 最大生命回复道具，无尽箱子也可回 10%，波次自动回血关闭。确认当前 Boss 固定 20 与目标的差异后再评价续航；不要把增加节点回血当成已批准方案。
4. 装备 tier 阶段（把传说移出第 1 圈）+ 精英补 2 只 2011 到 6 箱/圈。
5. 机器人若要更接近真人：加招架（`TryDeflectByParry` / `TimeToStrike` 已在代码里）。

---

## 8. 引用与文件索引

**设计**
- `design/endless-difficulty-curve.md`（本轮新增，核心口径）
- `design/gameplay-progression-loop.md` §3.3–3.4
- `design/endless-mode-design.md`
- `design/enemy-variants.md`

**计划 / 实测**
- `plan/endless-bot-experiments-20261130.md`（逐跑次、逐波数据）
- `plan/in-run-numeric-deployment-plan-20261129.md`（旧方案，顶部更正）
- `plan/endless-demo-handoff-20261129.md`（总入口）

**代码**
- `Assets/Scripts/Managers/EndlessRunController.cs`
- `Assets/Scripts/Utils/BattleAutoPlayer.cs`
- `Assets/Scripts/Utils/LevelTelemetry.cs`
- `Assets/Scripts/Core/UpgradeChoiceManager.cs`
- `Assets/Scripts/Core/UpgradeEffectManager.cs`
- `Assets/Scripts/Player/Combat/PlayerGuard.cs`
- `Assets/Scripts/Prop/BreakableProp.cs`
- `Assets/Scripts/Enemy/EnemyManager.cs` / `EnemyProjectile.cs` / `EnemyHealthBar.cs`

**资产**
- 无尽卡：`Assets/RouteData/Endless/Battles/Endless_*.asset`
- 属性卡：`Assets/ScriptableObjects/Upgrades/Definitions/`
- 装备池：`Assets/ScriptableObjects/Equipment/EquipmentPoolConfig.asset`
- 经验曲线：`Assets/ScriptableObjects/ExpCurve/ExpCurve_Endless.asset`
- 精英预制体：`Assets/Resources/EnemyPrefabs/Enemy_2011.prefab` / `Enemy_2013.prefab` / `Enemy_2109.prefab`

**提交（本轮）**
`5bd66a95` 数值落地 → `feb2f570` 圈数台阶/卡值 → `1560c5c9` 包子与 109 → `c8ea4745` N2 人数/空首排 → `f92b711c` N2 伤害 ×0.8 → `84306ebd` 开局 5 人/55 血 → `53e3bb7d` 全波次 6/9 人 + 空排 ≤1。
