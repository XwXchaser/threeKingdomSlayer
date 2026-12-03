# -*- coding: utf-8 -*-
"""批次 1 产物初检：透明边 / 连通域 / 开口 / 宽高比 / 主色 / 缩小辨识。

只读生成结果与参考裁片，产出：
    _art_process/Authoring/combat_hud_transparent_v1/_check/<job>_check.png
    _art_process/Authoring/combat_hud_transparent_v1/_check/<job>_check.json
"""
from __future__ import annotations

import json
import pathlib

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = pathlib.Path(__file__).resolve().parents[2]
CROP = ROOT / "_art_process/Authoring/combat_hud_approved_crops_v1"
GEN = ROOT / "_art_process/Authoring/combat_hud_transparent_v1"
OUT = GEN / "_check"

JOBS = [
    ("pause_button", CROP / "crop03_pause_button_reference.png",
     GEN / "pause_button/combat_hud_pause_button_v1.png", (91, 93)),
    ("defense_button", CROP / "crop04_defense_button_reference.png",
     GEN / "defense_button/combat_hud_defense_button_v1.png", (160, 160)),
]


def premul_resize(img: Image.Image, size) -> Image.Image:
    a = np.asarray(img.convert("RGBA")).astype(np.float32) / 255.0
    pm = np.concatenate([a[..., :3] * a[..., 3:4], a[..., 3:4]], axis=2)
    out = Image.fromarray((pm * 255).astype(np.uint8), "RGBA").resize(size, Image.BOX)
    b = np.asarray(out).astype(np.float32) / 255.0
    rgb = np.where(b[..., 3:4] > 1e-4, b[..., :3] / np.maximum(b[..., 3:4], 1e-4), 0)
    return Image.fromarray((np.concatenate([rgb, b[..., 3:4]], axis=2) * 255).clip(0, 255).astype(np.uint8), "RGBA")


def ref_mask(crop_path: pathlib.Path) -> np.ndarray:
    a = np.asarray(Image.open(crop_path).convert("RGBA")).astype(np.int16)
    rgb = a[..., :3]
    ring = np.concatenate([rgb[:2].reshape(-1, 3), rgb[-2:].reshape(-1, 3),
                           rgb[:, :2].reshape(-1, 3), rgb[:, -2:].reshape(-1, 3)])
    bg = np.median(ring, axis=0)
    diff = np.abs(rgb - bg).max(axis=2)
    return diff > 12


def fill_holes(mask: np.ndarray) -> np.ndarray:
    """把外轮廓填实（用于只比外形）。"""
    h, w = mask.shape
    m = Image.fromarray((mask * 255).astype(np.uint8), "L").copy()
    ff = m.copy()
    ImageDraw.floodfill(ff, (0, 0), 128, thresh=0)
    arr = np.asarray(ff)
    outside = arr == 128
    holes = (~mask) & (~outside)
    return mask | holes


def comps(mask: np.ndarray) -> int:
    h, w = mask.shape
    seen = np.zeros_like(mask, bool)
    n = 0
    for y in range(h):
        for x in range(w):
            if mask[y, x] and not seen[y, x]:
                n += 1
                stack = [(y, x)]
                seen[y, x] = True
                while stack:
                    cy, cx = stack.pop()
                    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        ny, nx = cy + dy, cx + dx
                        if 0 <= ny < h and 0 <= nx < w and mask[ny, nx] and not seen[ny, nx]:
                            seen[ny, nx] = True
                            stack.append((ny, nx))
    return n


def srgb_to_lab(c: np.ndarray) -> np.ndarray:
    c = c / 255.0
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    m = np.array([[0.4124, 0.3576, 0.1805],
                  [0.2126, 0.7152, 0.0722],
                  [0.0193, 0.1192, 0.9505]])
    xyz = (c @ m.T) / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    L = 116 * f[..., 1] - 16
    A = 500 * (f[..., 0] - f[..., 1])
    B = 200 * (f[..., 1] - f[..., 2])
    return np.stack([L, A, B], axis=-1)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    report = []
    for job, crop_path, gen_path, target in JOBS:
        g = np.asarray(Image.open(gen_path).convert("RGBA")).astype(np.int16)
        al = g[..., 3]
        mask = al > 8
        ys, xs = np.nonzero(mask)
        bbox = [int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1]

        # 1) 透明边
        corners = [al[:8, :8], al[:8, -8:], al[-8:, :8], al[-8:, -8:]]
        corner_max = int(max(c.max() for c in corners))
        edge = np.concatenate([al[:2, :].ravel(), al[-2:, :].ravel(), al[:, :2].ravel(), al[:, -2:].ravel()])
        edge_max = int(edge.max())

        # 2) 连通域 / 开口（降到 256 再数，避免慢）
        small_mask = np.asarray(Image.fromarray((mask * 255).astype(np.uint8), "L")
                                .resize((256, 256), Image.BOX)) > 127
        ncomp = comps(small_mask)
        filled = fill_holes(small_mask)
        hole_pixels = int((filled & ~small_mask).sum())

        # 3) 外形 IoU（裁片参考 → 生成图 bbox）
        rm = ref_mask(crop_path)
        rys, rxs = np.nonzero(rm)
        rbox = (rxs.min(), rys.min(), rxs.max() + 1, rys.max() + 1)
        ref_crop = Image.fromarray((rm[rys.min():rys.max() + 1, rxs.min():rxs.max() + 1] * 255).astype(np.uint8), "L")
        bw, bh = bbox[2] - bbox[0], bbox[3] - bbox[1]
        ref_scaled = np.asarray(ref_crop.resize((max(1, bw), max(1, bh)), Image.NEAREST)) > 127
        ref_canvas = np.zeros(mask.shape, bool)
        ref_canvas[bbox[1]:bbox[1] + bh, bbox[0]:bbox[0] + bw] = ref_scaled
        ref_canvas = fill_holes(ref_canvas)
        gen_filled = fill_holes(mask)
        inter = int((ref_canvas & gen_filled).sum())
        union = int((ref_canvas | gen_filled).sum())
        iou = round(inter / max(1, union), 4)

        # 4) 宽高比
        crop_ar = (rbox[2] - rbox[0]) / (rbox[3] - rbox[1])
        gen_ar = bw / bh
        ar_delta = abs(gen_ar - crop_ar) / crop_ar

        # 5) 主色 ΔE（取 alpha>200 的像素中位色）
        solid = al > 200
        if solid.sum() == 0:
            solid = mask
        gen_rgb = np.median(g[..., :3][solid], axis=0)
        crop_rgb_img = np.asarray(Image.open(crop_path).convert("RGB")).astype(np.int16)
        subj = np.zeros(rm.shape, bool)
        subj[rys.min():rys.max() + 1, rxs.min():rxs.max() + 1] = rm[rys.min():rys.max() + 1, rxs.min():rxs.max() + 1]
        crop_rgb = np.median(crop_rgb_img[subj], axis=0)
        de = float(np.linalg.norm(srgb_to_lab(np.array(gen_rgb, float)) - srgb_to_lab(np.array(crop_rgb, float))))

        # 6) 缩小辨识
        gi = Image.open(gen_path).convert("RGBA")
        gen_bbox_img = gi.crop(bbox)
        small = premul_resize(gen_bbox_img, target)

        item = {
            "job": job,
            "generated": str(gen_path).replace("\\", "/"),
            "size": [g.shape[1], g.shape[0]],
            "bbox": bbox,
            "bbox_size": [bw, bh],
            "corner_max_alpha": corner_max,
            "edge_max_alpha": edge_max,
            "components_256": ncomp,
            "hole_pixels_256": hole_pixels,
            "silhouette_iou": iou,
            "aspect_generated": round(gen_ar, 3),
            "aspect_reference": round(crop_ar, 3),
            "aspect_delta_pct": round(ar_delta * 100, 2),
            "dominant_rgb": [int(v) for v in gen_rgb],
            "reference_rgb": [int(v) for v in crop_rgb],
            "delta_e": round(de, 1),
            "target_size": list(target),
        }
        report.append(item)

        # 对照图：裁片 / 生成(深) / 生成(浅) / 目标1:1 / 目标4×
        cell = 320
        sheet = Image.new("RGB", (cell * 5, cell + 28), (40, 40, 44))
        draw = ImageDraw.Draw(sheet)
        try:
            font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 14)
        except OSError:
            font = ImageFont.load_default()
        tiles = []
        c = Image.open(crop_path).convert("RGBA")
        c.thumbnail((cell - 16, cell - 16), Image.LANCZOS)
        tiles.append(("参考裁片", c, (58, 58, 62)))
        gb = gen_bbox_img.copy()
        gb.thumbnail((cell - 16, cell - 16), Image.LANCZOS)
        tiles.append(("生成(深底)", gb, (22, 22, 26)))
        tiles.append(("生成(浅底)", gb, (238, 238, 236)))
        tiles.append((f"目标 1:1 {target[0]}x{target[1]}", small, (22, 22, 26)))
        z = small.resize((small.width * 4, small.height * 4), Image.NEAREST)
        z.thumbnail((cell - 16, cell - 16), Image.NEAREST)
        tiles.append(("目标 4×", z, (22, 22, 26)))
        for i, (label, im, bgcol) in enumerate(tiles):
            bg = Image.new("RGBA", (cell, cell), bgcol + (255,))
            bg.alpha_composite(im, ((cell - im.width) // 2, (cell - im.height) // 2))
            sheet.paste(bg.convert("RGB"), (i * cell, 0))
            draw.text((i * cell + 6, cell + 8), label, fill=(235, 235, 235), font=font)
        sheet.save(OUT / f"{job}_check.png")

    (OUT / "batch1_check.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    for r in report:
        print(json.dumps(r, ensure_ascii=False))
    print("->", OUT)


if __name__ == "__main__":
    main()
