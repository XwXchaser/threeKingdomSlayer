# Enemy 1016 自爆兵 · 美术素材包

> **当前验收**：用户确认六人组图 v2 中 **1015 与 1016 的形象尚可、已验收**；1016 位于从左至右第 6 位。已验收形象原图为 `_art_process/Authoring/enemy_proportion_lineup_1015_1016_v2/enemy_proportion_lineup_1015_1016_v2.png`（本地路径受 Git 忽略规则影响，跨设备先核对文件）；旧版三张 1016 单人候选未选定，不作身份定稿。
> **主交接**：`plan/enemy-idle-art-handoff-20261129.md` §9.2（v2 原图、用户验收和历史生成记录）。本次只确认两者形象，**并不等于裁切/去背、Sprite 技术处理或 Unity 部署已验收**；截至本次检查，`Assets/Resources/EnemyPrefabs/Enemy_1016.prefab` 不存在。
> **本轮边界**：用户会在别的对话处理后续裁切和部署；本对话只更新文档，不执行这些工作。

## 历史单人候选（2026-11-29，保留审计，不作当前定稿）

| 路径 | 内容 |
|---|---|
| `02_IdentityImages/1016_identity_v1_c1B_raw.png` | idle 身份候选 **c1B**（1024×1024 ct=6 RGBA，原生透明）——历史候选，未被选为正式身份 |
| `02_IdentityImages/1016_identity_v1_c2_raw.png` | idle 身份候选 **c2**（同上）——历史候选，未被选为正式身份 |
| `02_IdentityImages/1016_identity_v1_c3_raw.png` | idle 身份候选 **c3**（同上）——历史候选，未被选为正式身份 |
| `02_IdentityImages/1016_identity_v1_candidates.png` | 审阅板：候选原图 + 1011（画风）/101（体量）对照 + 512 归一化预览 + 闪红模拟 |
| `02_IdentityImages/1016_identity_v1_candidates.measure.json` | 三张候选的 bbox / 可见高 / 底留白 / 中心 / 近白占比实测 |

- 提交脚本：`Tools/visual_brief/submit_1016_identity.py`；提示词真源：`Tools/visual_brief/prompts/1016_identity_v1.*`
- 请求留档：`C:/Users/steam/Pictures/gptGen/enemy1016_identity_v1/`
- 参数要点：`quality=max` + **不发送 `input_fidelity`** + `background=transparent`；`max` + `high` 同发在本路由稳定 502（见 `memory/gpt-image-workflow-check-20261022.md`）。

## 后续交接

不再要求用户从旧版 c1B / c2 / c3 中选身份。已认可的形象对应 v2 组图第 6 位；**后续裁切和部署由用户在另一个对话处理**，具体流程与目标以该对话中的用户要求和实际工程状态为准。本次没有执行裁切、去背、归一化、Unity 导入或 Prefab 修改。
