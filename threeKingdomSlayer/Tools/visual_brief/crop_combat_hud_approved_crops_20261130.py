# -*- coding: utf-8 -*-
"""战斗 HUD 已选款式 → 参考裁片（只裁参考，不抠图、不导入 Unity）。

输入严格按 `Locus/knowledge/plan/combat-hud-approved-crops-and-layer-generation-handoff.md` §2 的七项：
    主动技能动作图形 / 饰品展示槽 / 暂停键 / 防御键 / 头像·大招 / 经验球 / 暗源火焰。

口径
    * 每个目标先在一个「安全窗口」内测内容包围盒，窗口本身已排除相邻候选与构件示意；
    * 包围盒外扩安全边（默认 12px）后再收缩到「四边外圈 2px 全部是背景」，确保不混入邻格；
    * 纯裁切：不改像素、不缩放、不重绘、不调色；RGB 板保留烘焙背景并在 manifest 标 has_background；
    * RGBA 板（暗源火焰）原样保留 alpha，不清理低 alpha 像素（1–8 一个都不许少）。

产物
    _art_process/Authoring/combat_hud_approved_crops_v1/
        crop01..crop07_*_reference.png
        crops.manifest.json
        crops_contact_sheet.png
        crop07_flame_check_light.png / crop07_flame_check_dark.png（浅／深底检查用，非交付素材）

用法
    python Tools/visual_brief/crop_combat_hud_approved_crops_20261130.py
"""
from __future__ import annotations

import hashlib
import json
import pathlib

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = pathlib.Path(__file__).resolve().parents[2]
OUT_DIR = ROOT / "_art_process/Authoring/combat_hud_approved_crops_v1"

P0 = ROOT / "_art_process/Authoring/combat_hud_p0"
SRC = {
    "b01": P0 / "b01_shadow_armament_slots/b01_shadow_armament_slots_v1b.raw.png",
    "b05": P0 / "b05_accessory_slot/b05_accessory_slots_v1.raw.png",
    "b02": P0 / "b02_defense_pause_controls/b02_defense_pause_controls_v2_docspec.raw.png",
    "board": P0 / "remaining_ui_selection_board_v1/remaining_ui_selection_board_v1.raw.png",
    "ult": pathlib.Path("C:/Users/Administrator/Pictures/gptGen/combat_hud_ultimate_portrait_button_v1.png"),
    "orb": pathlib.Path("C:/Users/Administrator/Pictures/gptGen/combat_hud_b04_experience_orb_liquid_v2.png"),
}

# 交接文档 §2 记录的 SHA-256（用于开裁前的防错校验）
EXPECTED_SHA = {
    "b01": "7c5f06bd60e485abff78e8f53709ee75284f479b93d57770ade9708428ace90d",
    "b05": "22bd0667e33c7f7efed3c8106edd061176181ac39b6df0d9d7e7e17a80d55aca",
    "b02": "02991e05ba07fa16074e4b9fd77e9670e691150b03791b93716efdfae2540b61",
    "board": "ab66c1deef4fe0a9397d32c0ea22fd529a10a3bd65249d76c1298929e57a7ff8",
    "ult": "6902ad5c1ec49144a39747ba302e000c7c64b66836a9a18e12f9ec58ee88bf64",
    "orb": "d284fd96a07e420584acbdd29abc38e0b2778b57a9ccd2b2049d615aca4fd13b",
}

# key, 源图, 安全窗口 (x0, y0, x1, y1) 排除式, 模式, 中文名
SPECS = [
    ("crop01_active_skill_action", "b01", (760, 0, 1536, 640), "rgb", "主动技能动作图形（右主槽）"),
    ("crop02_accessory_slot", "b05", (0, 180, 510, 660), "rgb", "饰品展示槽（左主槽）"),
    ("crop03_pause_button", "b02", (0, 0, 520, 480), "rgb", "暂停键（上排左）"),
    ("crop04_defense_button", "b02", (0, 480, 520, 1024), "rgb", "防御键（下排左）"),
    ("crop05_ultimate_portrait", "ult", (0, 0, 520, 900), "rgb", "头像／大招（左侧组件）"),
    ("crop06_experience_orb", "orb", (0, 200, 510, 820), "rgb", "经验球（左侧球壳）"),
    ("crop07_shadow_source_flame", "board", (750, 560, 1150, 1000), "rgba", "暗源图标（下排第 3 个火焰）"),
]

MARGIN = 12          # 包围盒外扩安全边
RING = 2             # 外圈校验厚度
RGB_CONTENT_T = 14   # 前景判定阈值（与背景中位色最大通道差）
RGB_RING_T = 20      # 外圈“背景”容忍阈值
ALPHA_CONTENT = 4    # RGBA 前景判定
ALPHA_RING = 8       # RGBA 外圈“透明”容忍阈值


def sha256(path: pathlib.Path) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as fh:
        for chunk in iter(lambda: fh.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def load(path: pathlib.Path) -> np.ndarray:
    im = Image.open(path)
    return np.asarray(im.convert("RGBA")).astype(np.int16), im.mode, im.size


def content_mask(rgba: np.ndarray, window, mode: str):
    x0, y0, x1, y1 = window
    sub = rgba[y0:y1, x0:x1]
    if mode == "rgba":
        return sub[..., 3] > ALPHA_CONTENT
    # RGB 板：以窗口外圈中位色当背景估计
    ring_px = np.concatenate([
        sub[:2, :, :3].reshape(-1, 3), sub[-2:, :, :3].reshape(-1, 3),
        sub[:, :2, :3].reshape(-1, 3), sub[:, -2:, :3].reshape(-1, 3),
    ])
    bg = np.median(ring_px, axis=0)
    diff = np.abs(sub[..., :3] - bg).max(axis=2)
    return diff > RGB_CONTENT_T


def tight_rect(mask, window, mode: str, rgba: np.ndarray):
    x0, y0, x1, y1 = window
    ys, xs = np.nonzero(mask)
    if len(xs) == 0:
        raise RuntimeError("窗口内没有前景")
    left, right = x0 + xs.min(), x0 + xs.max() + 1
    top, bottom = y0 + ys.min(), y0 + ys.max() + 1

    # 外扩后再收缩，直到外圈全部是背景
    left, right = max(x0, left - MARGIN), min(x1, right + MARGIN)
    top, bottom = max(y0, top - MARGIN), min(y1, bottom + MARGIN)

    def ring_ok(l, t, r, b):
        band = rgba[t:b, l:r]
        if band.size == 0:
            return False
        if mode == "rgba":
            edge = np.concatenate([band[:RING, :, 3].ravel(), band[-RING:, :, 3].ravel(),
                                   band[:, :RING, 3].ravel(), band[:, -RING:, 3].ravel()])
            return int(edge.max()) <= ALPHA_RING
        # RGB：用该矩形自身外圈的中位色比较，避免整板渐变影响
        edge_px = np.concatenate([band[:RING, :, :3].reshape(-1, 3), band[-RING:, :, :3].reshape(-1, 3),
                                  band[:, :RING, :3].reshape(-1, 3), band[:, -RING:, :3].reshape(-1, 3)])
        bg = np.median(edge_px, axis=0)
        d = np.abs(edge_px - bg).max(axis=1)
        return float(d.max()) <= RGB_RING_T

    while not ring_ok(left, top, right, bottom) and left < right - 8 and top < bottom - 8:
        left += 1
        top += 1
        right -= 1
        bottom -= 1
    return left, top, right, bottom


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    cache = {}
    for key, path in SRC.items():
        if not path.exists():
            raise SystemExit(f"缺源图: {path}")
        digest = sha256(path)
        if digest != EXPECTED_SHA[key]:
            raise SystemExit(f"哈希不一致，停止: {path}\n  实际 {digest}\n  期望 {EXPECTED_SHA[key]}")
        cache[key] = (load(path), digest)

    manifest = {"generated_by": "Tools/visual_brief/crop_combat_hud_approved_crops_20261130.py",
                "crop_only": True, "matting": False, "unity_import": False, "items": []}
    tiles = []

    for name, src_key, window, mode, label in SPECS:
        (rgba, src_mode, src_size), src_sha = cache[src_key]
        mask = content_mask(rgba, window, mode)
        l, t, r, b = tight_rect(mask, window, mode, rgba)
        crop = rgba[t:b, l:r].copy()

        out_png = OUT_DIR / f"{name}_reference.png"
        Image.fromarray(crop.astype(np.uint8), mode="RGBA").save(out_png)

        # —— 校验 ——
        src_prefix = rgba[t:b, l:r]
        pixel_equal = bool(np.array_equal(src_prefix, crop))
        back = np.asarray(Image.open(out_png).convert("RGBA")).astype(np.int16)
        equal_after_io = bool(np.array_equal(back, crop))
        ring_band = crop
        if mode == "rgba":
            edge = np.concatenate([ring_band[:RING, :, 3].ravel(), ring_band[-RING:, :, 3].ravel(),
                                   ring_band[:, :RING, 3].ravel(), ring_band[:, -RING:, 3].ravel()])
            edge_max_alpha = int(edge.max())
            # 低 alpha（1–8）必须与源图**同一矩形**内逐像素等价，而不是拿整板对比
            src_region = rgba[t:b, l:r, 3]
            low_alpha_src = int(((src_region >= 1) & (src_region <= 8)).sum())
            low_alpha_out = int(((crop[..., 3] >= 1) & (crop[..., 3] <= 8)).sum())
        else:
            edge_px = np.concatenate([ring_band[:RING, :, :3].reshape(-1, 3), ring_band[-RING:, :, :3].reshape(-1, 3),
                                      ring_band[:, :RING, :3].reshape(-1, 3), ring_band[:, -RING:, :3].reshape(-1, 3)])
            bg_edge = np.median(edge_px, axis=0)
            edge_max_alpha = -1
            low_alpha_src = low_alpha_out = -1
            ring_max_diff = float(np.abs(edge_px - bg_edge).max(axis=1).max())

        item = {
            "name": name,
            "label": label,
            "source": str(SRC[src_key]).replace("\\", "/"),
            "source_size": list(src_size),
            "source_mode": src_mode,
            "source_sha256": src_sha,
            "window": list(window),
            "crop_rect": [int(l), int(t), int(r), int(b)],
            "crop_size": [int(r - l), int(b - t)],
            "output": str(out_png).replace("\\", "/"),
            "output_sha256": sha256(out_png),
            "has_background": mode == "rgb",
            "pixels_equal_source": pixel_equal,
            "pixels_equal_after_write": equal_after_io,
        }
        if mode == "rgba":
            item["ring_max_alpha"] = edge_max_alpha
            item["low_alpha_pixels_source"] = low_alpha_src
            item["low_alpha_pixels_output"] = low_alpha_out
            item["low_alpha_preserved"] = low_alpha_src == low_alpha_out
        else:
            item["ring_max_bg_diff"] = round(ring_max_diff, 2)
        manifest["items"].append(item)
        tiles.append((label, out_png, mode))
        print(f"{name}: {item['crop_size'][0]}x{item['crop_size'][1]} rect={item['crop_rect']} "
              f"ring={'alpha<=%d' % item['ring_max_alpha'] if mode == 'rgba' else 'diff<=%.1f' % ring_max_diff}")

    # —— 对照图 ——
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 16)
    except OSError:
        font = ImageFont.load_default()
    cell, pad, cols = 380, 16, 4
    rows = (len(tiles) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * cell, rows * (cell + 28)), (58, 58, 62))
    draw = ImageDraw.Draw(sheet)
    for i, (label, path, mode) in enumerate(tiles):
        im = Image.open(path).convert("RGBA")
        im.thumbnail((cell - 2 * pad, cell - 2 * pad), Image.LANCZOS)
        bg = Image.new("RGBA", (cell, cell), (58, 58, 62, 255))
        bg.alpha_composite(im, ((cell - im.width) // 2, (cell - im.height) // 2))
        cx = (i % cols) * cell
        cy = (i // cols) * (cell + 28)
        sheet.paste(bg.convert("RGB"), (cx, cy))
        draw.text((cx + 8, cy + cell + 6), f"{i + 1}. {label} ({im.width}x{im.height})",
                  fill=(230, 230, 230), font=font)
    sheet.save(OUT_DIR / "crops_contact_sheet.png")

    # —— RGBA 浅／深底检查 ——
    flame = Image.open(OUT_DIR / "crop07_shadow_source_flame_reference.png").convert("RGBA")
    for tag, color in (("light", (238, 238, 238, 255)), ("dark", (24, 24, 28, 255))):
        canvas = Image.new("RGBA", flame.size, color)
        canvas.alpha_composite(flame)
        canvas.convert("RGB").save(OUT_DIR / f"crop07_flame_check_{tag}.png")

    (OUT_DIR / "crops.manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"\n完成 {len(tiles)} 张 -> {OUT_DIR}")


if __name__ == "__main__":
    main()
