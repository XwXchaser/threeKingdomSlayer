# -*- coding: utf-8 -*-
"""批次 2 初检：头像外框（含侧弧）+ 内部填充物，并做叠合预览。

产出（_art_process/Authoring/combat_hud_transparent_v1/_check/）：
    portrait_frame_check.png       裁片 / 生成深底 / 浅底 / 目标 1:1 / 4×
    portrait_fill_check.png        同上
    portrait_composite_check.png   外框 + 填充（0% / 50% / 100%）在 130×130 下的叠合
    batch2_check.json
"""
from __future__ import annotations

import json
import pathlib

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = pathlib.Path(__file__).resolve().parents[2]
CROP = ROOT / "_art_process/Authoring/combat_hud_approved_crops_v1/crop05_ultimate_portrait_reference.png"
GEN = ROOT / "_art_process/Authoring/combat_hud_transparent_v1"
OUT = GEN / "_check"
FRAME = GEN / "portrait_frame/combat_hud_portrait_frame_v1.png"
FILL = GEN / "portrait_fill/combat_hud_portrait_fill_v1.png"
TARGET = (130, 130)


def premul_resize(img, size):
    a = np.asarray(img.convert("RGBA")).astype(np.float32) / 255.0
    pm = np.concatenate([a[..., :3] * a[..., 3:4], a[..., 3:4]], axis=2)
    out = Image.fromarray((pm * 255).astype(np.uint8), "RGBA").resize(size, Image.BOX)
    b = np.asarray(out).astype(np.float32) / 255.0
    rgb = np.where(b[..., 3:4] > 1e-4, b[..., :3] / np.maximum(b[..., 3:4], 1e-4), 0)
    return Image.fromarray((np.concatenate([rgb, b[..., 3:4]], axis=2) * 255).clip(0, 255).astype(np.uint8), "RGBA")


def bbox_of(mask):
    ys, xs = np.nonzero(mask)
    if len(xs) == 0:
        return None
    return int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1


def fill_holes(mask):
    h, w = mask.shape
    m = Image.fromarray((mask * 255).astype(np.uint8), "L")
    ff = m.copy()
    ImageDraw.floodfill(ff, (0, 0), 128, thresh=0)
    outside = np.asarray(ff) == 128
    return mask | ((~mask) & (~outside))


def ref_mask(crop_path):
    a = np.asarray(Image.open(crop_path).convert("RGBA")).astype(np.int16)
    rgb = a[..., :3]
    ring = np.concatenate([rgb[:2].reshape(-1, 3), rgb[-2:].reshape(-1, 3),
                           rgb[:, :2].reshape(-1, 3), rgb[:, -2:].reshape(-1, 3)])
    bg = np.median(ring, axis=0)
    return np.abs(rgb - bg).max(axis=2) > 12


def comps(mask):
    h, w = mask.shape
    seen = np.zeros_like(mask, bool)
    n = 0
    for y in range(h):
        for x in range(w):
            if mask[y, x] and not seen[y, x]:
                n += 1
                st = [(y, x)]
                seen[y, x] = True
                while st:
                    cy, cx = st.pop()
                    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        ny, nx = cy + dy, cx + dx
                        if 0 <= ny < h and 0 <= nx < w and mask[ny, nx] and not seen[ny, nx]:
                            seen[ny, nx] = True
                            st.append((ny, nx))
    return n


def srgb_to_lab(c):
    c = np.asarray(c, float) / 255.0
    c = np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
    m = np.array([[0.4124, 0.3576, 0.1805], [0.2126, 0.7152, 0.0722], [0.0193, 0.1192, 0.9505]])
    xyz = (c @ m.T) / np.array([0.95047, 1.0, 1.08883])
    f = np.where(xyz > 0.008856, np.cbrt(xyz), 7.787 * xyz + 16 / 116)
    return np.array([116 * f[1] - 16, 500 * (f[0] - f[1]), 200 * (f[1] - f[2])])


def per_piece(path, label):
    g = np.asarray(Image.open(path).convert("RGBA")).astype(np.int16)
    al = g[..., 3]
    mask = al > 8
    bb = bbox_of(mask)
    corners = max(al[:8, :8].max(), al[:8, -8:].max(), al[-8:, :8].max(), al[-8:, -8:].max())
    edge = max(al[:2, :].max(), al[-2:, :].max(), al[:, :2].max(), al[:, -2:].max())
    small = np.asarray(Image.fromarray((mask * 255).astype(np.uint8), "L").resize((256, 256), Image.BOX)) > 127
    holes = fill_holes(small) & ~small
    return {
        "label": label, "path": str(path).replace("\\", "/"),
        "bbox": list(bb), "bbox_size": [bb[2] - bb[0], bb[3] - bb[1]],
        "corner_max_alpha": int(corners), "edge_max_alpha": int(edge),
        "components_256": comps(small),
        "hole_pixels_256": int(holes.sum()),
        "hole_bbox_256": list(bbox_of(holes)) if holes.any() else None,
        "dominant_rgb": [int(v) for v in np.median(g[..., :3][al > 200] if (al > 200).any() else g[..., :3], axis=0)],
    }


def sheet(tiles, out_path, cell=320):
    sh = Image.new("RGB", (cell * len(tiles), cell + 28), (40, 40, 44))
    d = ImageDraw.Draw(sh)
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 14)
    except OSError:
        font = ImageFont.load_default()
    for i, (label, im, bg) in enumerate(tiles):
        canvas = Image.new("RGBA", (cell, cell), bg + (255,))
        canvas.alpha_composite(im, ((cell - im.width) // 2, (cell - im.height) // 2))
        sh.paste(canvas.convert("RGB"), (i * cell, 0))
        d.text((i * cell + 6, cell + 8), label, fill=(235, 235, 235), font=font)
    sh.save(out_path)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    report = [per_piece(FRAME, "外框（含侧弧）")]
    if FILL.exists():
        report.append(per_piece(FILL, "内部填充物"))

    rm = ref_mask(CROP)
    rb = bbox_of(rm)
    report[0]["reference_bbox"] = list(rb)
    report[0]["reference_aspect"] = round((rb[2] - rb[0]) / (rb[3] - rb[1]), 3)
    report[0]["aspect_delta_pct"] = round(abs(report[0]["bbox_size"][0] / report[0]["bbox_size"][1]
                                              - (rb[2] - rb[0]) / (rb[3] - rb[1]))
                                          / ((rb[2] - rb[0]) / (rb[3] - rb[1])) * 100, 2)

    # 单件对照
    for path, key in ((FRAME, "portrait_frame"), (FILL, "portrait_fill")):
        if not path.exists():
            continue
        gi = Image.open(path).convert("RGBA")
        bb = bbox_of(np.asarray(gi)[..., 3] > 8)
        body = gi.crop(bb)
        small = premul_resize(body, TARGET)
        tiles = []
        c = Image.open(CROP).convert("RGBA")
        c.thumbnail((304, 304), Image.LANCZOS)
        tiles.append(("参考裁片", c, (58, 58, 62)))
        b2 = body.copy(); b2.thumbnail((304, 304), Image.LANCZOS)
        tiles.append(("生成(深底)", b2, (22, 22, 26)))
        tiles.append(("生成(浅底)", b2, (238, 238, 236)))
        tiles.append(("目标 1:1 130x130", small, (22, 22, 26)))
        z = small.resize((small.width * 4, small.height * 4), Image.NEAREST)
        z.thumbnail((304, 304), Image.NEAREST)
        tiles.append(("目标 4×", z, (22, 22, 26)))
        sheet(tiles, OUT / f"{key}_check.png")

    # 叠合预览：填充装进外框开口
    if not FILL.exists():
        (OUT / "batch2_check.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
        print(json.dumps(report, ensure_ascii=False))
        print("fill missing -> composite skipped")
        return
    fr = Image.open(FRAME).convert("RGBA")
    fi = Image.open(FILL).convert("RGBA")
    fr_mask = np.asarray(fr)[..., 3] > 8
    fb = bbox_of(fr_mask)
    hole = fill_holes(fr_mask) & ~fr_mask
    hb = bbox_of(hole) if hole.any() else None
    comp_tiles = []
    if hb:
        # 以开口为基准把填充缩放到开口大小
        opening = fr.crop(hb)
        f_body = fi.crop(bbox_of(np.asarray(fi)[..., 3] > 8))
        for pct in (0, 50, 100):
            base = Image.new("RGBA", opening.size, (0, 0, 0, 0))
            if pct > 0:
                fh = max(1, int(opening.size[1] * pct / 100))
                part = f_body.resize((opening.size[0], opening.size[1]), Image.LANCZOS)
                part = part.crop((0, opening.size[1] - fh, opening.size[0], opening.size[1]))
                base.alpha_composite(part, (0, opening.size[1] - fh))
            composed = base.copy()
            composed.alpha_composite(opening, (0, 0))
            small = premul_resize(composed, TARGET)
            z = small.resize((TARGET[0] * 4, TARGET[1] * 4), Image.NEAREST)
            comp_tiles.append((f"填充 {pct}%（130x130 4×）", z, (22, 22, 26)))
        sheet(comp_tiles, OUT / "portrait_composite_check.png")
        report[1]["opening_bbox"] = list(hb)
        report[1]["opening_size"] = [hb[2] - hb[0], hb[3] - hb[1]]
        report[1]["fill_vs_opening_aspect_delta_pct"] = round(
            abs((report[1]["bbox_size"][0] / report[1]["bbox_size"][1])
                - ((hb[2] - hb[0]) / (hb[3] - hb[1])))
            / ((hb[2] - hb[0]) / (hb[3] - hb[1])) * 100, 2)
    else:
        report[1]["opening_bbox"] = None

    # 色差（外框对裁片主体）
    rc = np.asarray(Image.open(CROP).convert("RGB")).astype(np.int16)
    subj = np.zeros(rm.shape, bool)
    subj[rb[1]:rb[3], rb[0]:rb[2]] = rm[rb[1]:rb[3], rb[0]:rb[2]]
    report[0]["delta_e"] = round(float(np.linalg.norm(
        srgb_to_lab(report[0]["dominant_rgb"]) - srgb_to_lab(np.median(rc[subj], axis=0)))), 1)

    (OUT / "batch2_check.json").write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    for r in report:
        print(json.dumps(r, ensure_ascii=False))
    print("->", OUT)


if __name__ == "__main__":
    main()
