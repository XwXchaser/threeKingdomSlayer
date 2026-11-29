---
id: kd_f28ac594-be3a-43de-99e6-75de5e1b59bc
injectMode: inherit
injectAgents:
- '*'
aiEditMode: inherit
---

# 无尽 Demo 总交接（2026-11-29 v2，取代 v1）

> **2026-11-30 实测补记**：数值落地（波经验拉平、`ExpCurve_Endless` 60 级 ×1.04、每圈经验×1.5、属性攻+5/血+10~20/攻速+2%/破防+15/幸运+5%）后，机器人一局从 3.5 分钟 / Lv5 提升到 9.3 分钟 / Lv21，但仍止于第 2 圈；**当前唯一硬上限是「没有回血」**（单波最大掉血在 E0 第 3 波，70+）。跑次表、逐波数据、原因与待拍板方案见 `plan/endless-bot-experiments-20261130.md`。

> 目的：让接手的会话在 10 分钟内建立「架构 + 设计方向 + 当前状态」的整体认知。v1 只列了待办，缺架构与引用，作废。

## 1. 范围与目标

- 当前唯一主线：**无尽关 demo 的测试与数值调整**（不再扩展场景/美术/新敌人）。
- demo 目标：一圈 11 波，每波 1–2 级、每圈 ≥10 级，每圈 6 次换装，难度随圈上升直到打不动。

## 2. 系统架构

**程序集分层**（依赖只能向下）：
`Locus.Data`（配置资产）→ `Locus.Services` → `Locus.Combat`（战斗/数值/抽池）→ `Locus.Flow`（无尽/路线运行时）→ `Locus.UI`；编辑器工具在 `Locus.EditorTools`。

**无尽主流程**（`Assets/Scripts/Managers/EndlessRunController.cs`）：
```
StartEndlessRun → BuildRouteGraph（读剧情关节点+出口+wrap 边）
→ BeginCircle（清抽卡缓存）→ 每节点：查内容表抽卡 → BuildAuthoredWaves（深拷贝 + 圈倍率）
→ StageController.StartRouteBattle → WaveSpawner 逐波刷怪
→ 全波清空 → RouteBattleCompleted → 出口面板 → 旅行 → 下一节点；wrap 边 = 圈+1
```

**刷怪**（`Assets/Scripts/Wave/WaveSpawner.cs`）：`RowConfig.enemyIds[5]`（0 空 / 999 整排门）→ `EnemyPool.GetEnemy(id)`（按 prefab 名解析 id）→ 生成在「配置排+2」→ 补齐前移。**配置第 0 排必须有敌人**，否则卡死。

**内容表**（`Assets/Scripts/Data/EndlessContentTable.cs`）：
基底 → 圈 → 节点 → 配置池；空 = 沿用上一圈；同圈多张 = 随机（`seed+圈+节点` 稳定哈希）。
编辑器：`Assets/Scripts/Editor/EndlessContentTableEditor.cs`（「从上一圈复制成新卡」）。

**数值管线**（`UpgradeEffectManager`）：`武器伤害 = 动作值 × 攻击力 × (1+伤害%) × 暴击 × 范围惩罚`；被动/道具不吃攻击力；攻速是除法（动作/CD/招架后摇）。

**奖励管线**：击杀 → 经验宝石 → 升级（`UpgradeChoiceManager`）→ 波末统一弹；精英/Boss → `EquipmentChestManager` → 装备三选一；属性抽池 `AttributeChoiceDrawer`，装备抽池 `EquipmentChoiceDrawer`。

**机器人**（`Assets/Scripts/Utils/BattleAutoPlayer.cs`）：处理落地页开始、三选一（按品质取最高）、对话、路线出口；**未处理 QTE 与装备满槽替换**。

## 3. 设计方向（已拍板）

- 属性**无单卡上限**，唯一限制是一局总升级次数（未实现）。
- 难度/奖励/宝箱全部**跟圈**，波次倍率退场（现全为 1）。
- 装备三轴：**tier 决定早晚**，品质是显示与幸运挂点，visibleLevel 决定强度。
- 保底只做**属性**、按每次弹窗结算（3 次 1 精良 / 10 次 1 传说）；装备保底不做。
- 攻速**不设上限**，用每次 +2% 与低权重控制。

## 4. 文档索引

| 主题 | 文档 |
|---|---|
| 局内数值现状 | `plan/in-run-numeric-audit-20261129.md` |
| 数值部署方案 | `plan/in-run-numeric-deployment-plan-20261129.md` |
| 玩法与局内外循环 | `design/gameplay-progression-loop.md` |
| 局内 Build 旧草案（部分作废） | `design/in-run-build-design.md` |
| 无尽拓扑/地面/计分 | `design/endless-mode-design.md` |
| 敌人变体（藤甲兵/自爆兵） | `design/enemy-variants.md` |
| 装备抽取/换装验收 | `plan/equipment-draw-priority-acceptance-20261125.md` |
| 数值审计（历史） | `plan/numerical-content-audit-20261126.md` |

## 5. 当前状态

- 内容：N1/E0/N2/N3 各有 A 与 C2；N2 重排（107 收尾、1013 中段、空排节奏）；C2 加藤甲兵。
- 数值：属性 6 条、18 个变体（精良/传说 ×1.5/×2.25 占位）、品质权重 1/0.06/0.017、保底已接。
- 敌人：1015 藤甲兵已实装（霸体/火易伤 1.5×/永久灼烧）；精英标记仍为 0。
- 机器人：见 §2 末。

## 6. 下一步

1. 机器人补 QTE 与装备满槽（唯一阻塞长时间跑关的功能缺口）。
2. 波经验拉平 → 40 级曲线注入 → 属性每次值/权重 → tier 阶段 → 大招吃攻击力 → 幸运护符。
3. 跑 3 圈记录：每波升级数、每圈箱数、TTK、第几圈打不动。

## 7. 风险

- 无尽直接用剧情关节点的阵型/资产，误改会污染剧情关。
- 属性变体是占位数值，正式化前不要当平衡结果。
- 同 nodeId 多处锚点会判歧义，生成节点不能靠复制资产解决。
