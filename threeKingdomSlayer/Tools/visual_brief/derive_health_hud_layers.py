# -*- coding: utf-8 -*-
"""把三张已生成的战斗 HUD 外框图切件、派生底槽与填充层。

输入（生成原图，不改动）
    _art_process/Authoring/combat_hud_p0/health_modular_v1/player_frame/combat_hud_player_health_frame_v1.png
    _art_process/Authoring/combat_hud_p0/health_modular_v1/boss_frames/combat_hud_boss_frames_v1.png
    _art_process/Authoring/combat_hud_p0/health_modular_v1/enemy_frames/combat_hud_enemy_frames_v1.png

输出（同一内容框，逐层共享画布，保证 1:1 对位）
    derived/combat_hud_player_health_{frame,trough,fill}_v1.png
    derived/combat_hud_boss_health_{frame,trough,fill}_v1.png
    derived/combat_hud_boss_aux_{frame,trough,fill}_v1.png
    derived/combat_hud_enemy_health_{frame,trough,fill}_v1.png
    derived/combat_hud_elite_badge_plate_v1.png
    derived/pieces.manifest.json

规则
    · 开口 = 外框内部封闭透明区（binary_fill_holes - 外框）
    · 底槽 = 开口填深铁色 + 2px 内侧压暗；填充 = 开口内缩 3px 填纯白（Unity 里用 Image.color 染色）
    · 九宫格 border 由实测端帽宽度与边宽推出，写入 manifest
"""
from __future__ import annotations

import json
import os

import numpy as np
from PIL import Image
from scipy import ndimage

PROJ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ROOT = os.path.join(PROJ, "_art_process", "Authoring", "combat_hud_p0", "health_modular_v1")
OUT = os.path.join(ROOT, "derived")

ALPHA_SOLID = 16


def load(rel: str) -> np.ndarray:
    return np.array(Image.open(os.path.join(ROOT, rel)).convert("RGBA"))


def luminance(rgb: np.ndarray) -> np.ndarray:
    r, g, b = rgb[:, :, 0].astype(np.float32), rgb[:, :, 1].astype(np.float32), rgb[:, :, 2].astype(np.float32)
    return 0.299 * r + 0.587 * g + 0.114 * b


def pieces_of(alpha: np.ndarray, min_px: int = 500):
    mask = alpha > ALPHA_SOLID
    lab, n = ndimage.label(mask, structure=np.ones((3, 3)))
    out = []
    for i in range(1, n + 1):
        ys, xs = np.nonzero(lab == i)
        if len(xs) < min_px:
            continue
        out.append({"id": i, "px": int(len(xs)),
                    "x0": int(xs.min()), "x1": int(xs.max()),
                    "y0": int(ys.min()), "y1": int(ys.max())})
    out.sort(key=lambda p: p["y0"])
    return out, mask


def rail_profile(mask: np.ndarray, box: dict) -> dict:
    sub = mask[box["y0"]:box["y1"] + 1, box["x0"]:box["x1"] + 1]
    h, w = sub.shape
    tops, bots = [], []
    for x in range(w // 4, 3 * w // 4):
        col = np.nonzero(sub[:, x])[0]
        if col.size < 2:
            continue
        gaps = np.nonzero(np.diff(col) > 1)[0]
        if gaps.size < 1:
            continue
        first_gap = int(gaps[0])
        tops.append(first_gap + 1)
        bots.append(int(col.size - 1 - gaps[-1]))
    caps = []
    for y in range(h // 2 - 3, h // 2 + 4):
        row = np.nonzero(sub[y, :])[0]
        if row.size < 2:
            continue
        gaps = np.diff(row)
        first_gap = np.argmax(gaps > 1)
        if gaps[first_gap] <= 1:
            continue
        caps.append(int(row[first_gap] + 1))
        caps.append(int(w - 1 - row[first_gap + 1]))
    return {
        "top_rail_px": int(np.bincount(tops).argmax()) if tops else None,
        "bottom_rail_px": int(np.bincount(bots).argmax()) if bots else None,
        "top_rail_range": [min(tops), max(tops)] if tops else None,
        "bottom_rail_range": [min(bots), max(bots)] if bots else None,
        "cap_widths_px": [max(caps[: len(caps) // 2]), max(caps[len(caps) // 2:])] if caps else None,
    }


def opening_of(mask: np.ndarray) -> np.ndarray:
    return ndimage.binary_fill_holes(mask) & ~mask


def erode(mask: np.ndarray, it: int) -> np.ndarray:
    return ndimage.binary_erosion(mask, iterations=it) if it > 0 else mask


def flat(rgb, alpha_mask, color) -> np.ndarray:
    h, w = alpha_mask.shape
    out = np.zeros((h, w, 4), dtype=np.uint8)
    out[:, :, 0], out[:, :, 1], out[:, :, 2] = color
    out[:, :, 3] = np.where(alpha_mask, 255, 0).astype(np.uint8)
    return out


def darkest_color(rgba: np.ndarray, mask: np.ndarray, pct: int = 22):
    lum = luminance(rgba[:, :, :3])
    vals = lum[mask]
    if vals.size == 0:
        return (36, 28, 24)
    lo, hi = np.percentile(vals, pct), np.percentile(vals, pct + 12)
    sel = mask & (lum >= lo) & (lum <= hi)
    px = rgba[:, :, :3][sel]
    med = np.median(px.reshape(-1, 3), axis=0).astype(np.float32) * 1.30
    return tuple(int(max(0, min(255, c))) for c in med)


def build_layer_set(rgba: np.ndarray, box: dict, prefix: str, files: list, manifest: dict):
    x0, x1 = box["x0"], box["x1"]
    y0, y1 = box["y0"], box["y1"]
    pad = 2
    x0 = max(0, x0 - pad); y0 = max(0, y0 - pad)
    x1 = min(rgba.shape[1] - 1, x1 + pad); y1 = min(rgba.shape[0] - 1, y1 + pad)

    frame = rgba[y0:y1 + 1, x0:x1 + 1].copy()
    alpha = frame[:, :, 3]
    mask = alpha > ALPHA_SOLID
    opening = opening_of(mask)
    if not opening.any():
        manifest[prefix] = {"error": "no enclosed opening detected"}
        return

    base = darkest_color(frame, mask)
    trough_col = tuple(int(c) for c in base)
    rim_col = tuple(int(c * 0.55) for c in base)

    trough = flat(None, opening, trough_col)
    inner_rim = opening & ~erode(opening, 2)
    trough[inner_rim] = np.concatenate([np.array(rim_col), np.array([255])]).astype(np.uint8)

    fill_mask = erode(opening, 3)
    fill = flat(None, fill_mask, (255, 255, 255))

    profile = rail_profile(mask, {"x0": 0, "x1": frame.shape[1] - 1, "y0": 0, "y1": frame.shape[0] - 1})
    caps = profile["cap_widths_px"] or [0, 0]
    border = {
        "left": int(max(caps) + 6), "right": int(max(caps) + 6),
        "top": int((profile["top_rail_px"] or 0) + 2),
        "bottom": int((profile["bottom_rail_px"] or 0) + 2),
    }

    entries = {}
    for suffix, arr in (("frame", frame), ("trough", trough), ("fill", fill)):
        name = "%s_%s_v1.png" % (prefix, suffix)
        Image.fromarray(arr, "RGBA").save(os.path.join(OUT, name))
        files.append(name)
        entries[suffix] = {"file": name, "px": [arr.shape[1], arr.shape[0]]}
    entries["frame"]["nine_slice_border_px"] = border
    entries["frame"]["rail_profile"] = profile
    entries["trough"]["color"] = "#%02X%02X%02X" % trough_col
    entries["fill"]["color"] = "white (tint at runtime)"
    entries["opening_px"] = [int(opening.sum()), int(fill_mask.sum())]
    entries["canvas_offset_in_source"] = [x0, y0]
    manifest[prefix] = entries


def build_plate(rgba: np.ndarray, box: dict, prefix: str, files: list, manifest: dict):
    pad = 2
    x0 = max(0, box["x0"] - pad); y0 = max(0, box["y0"] - pad)
    x1 = min(rgba.shape[1] - 1, box["x1"] + pad); y1 = min(rgba.shape[0] - 1, box["y1"] + pad)
    piece = rgba[y0:y1 + 1, x0:x1 + 1].copy()
    name = "%s_v1.png" % prefix
    Image.fromarray(piece, "RGBA").save(os.path.join(OUT, name))
    files.append(name)
    mask = piece[:, :, 3] > ALPHA_SOLID
    profile = rail_profile(mask, {"x0": 0, "x1": piece.shape[1] - 1, "y0": 0, "y1": piece.shape[0] - 1})
    caps = profile["cap_widths_px"] or [0, 0]
    manifest[prefix] = {
        "file": name, "px": [piece.shape[1], piece.shape[0]],
        "rail_profile": profile,
        "nine_slice_border_px": {
            "left": int(max(caps) + 6), "right": int(max(caps) + 6),
            "top": int((profile["top_rail_px"] or 0) + 2),
            "bottom": int((profile["bottom_rail_px"] or 0) + 2),
        },
        "note": "plate center stays transparent; runtime TMP label sits on it",
    }


def main() -> int:
    os.makedirs(OUT, exist_ok=True)
    files, manifest = [], {}

    p = load("player_frame/combat_hud_player_health_frame_v1.png")
    ps, _ = pieces_of(p[:, :, 3])
    build_layer_set(p, ps[0], "combat_hud_player_health", files, manifest)

    b = load("boss_frames/combat_hud_boss_frames_v1.png")
    bs, _ = pieces_of(b[:, :, 3])
    build_layer_set(b, bs[0], "combat_hud_boss_health", files, manifest)
    build_layer_set(b, bs[1], "combat_hud_boss_aux", files, manifest)

    e = load("enemy_frames/combat_hud_enemy_frames_v1.png")
    es, _ = pieces_of(e[:, :, 3])
    build_layer_set(e, es[0], "combat_hud_enemy_health", files, manifest)
    build_plate(e, es[1], "combat_hud_elite_badge_plate", files, manifest)

    with open(os.path.join(OUT, "pieces.manifest.json"), "w", encoding="utf-8") as fh:
        json.dump({"output_dir": OUT, "files": files, "pieces": manifest}, fh, indent=2, ensure_ascii=False)
    print(json.dumps(manifest, indent=2, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
