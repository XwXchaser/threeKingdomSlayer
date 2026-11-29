"""1016 自爆兵 idle 候选审阅板（c1B / c2 / c3）。

做三件事，全部本地只读原图、不改原稿：
  1. 量测：每张按 Alpha>=128 取 bbox、可见高、底留白、中心，并统计近白像素占比（闪红风险）
  2. 归一化预览：按「可见 bbox 高 -> 512 画布 54.7%（280px）+ 可见底行 y=414」落位，
     这样三张候选在同一把尺子上比较（口径见 plan/enemy-idle-art-handoff-20261129.md §2.1）
  3. 出图：候选并排（浅色棋盘底）+ 512×512 归一化预览 + 闪红模拟（RGB 乘 1,0.35,0.35）

注意：归一化用的是「含道具的全轮廓 bbox」，罐/引线会抬高 bbox 顶部，
所以预览里人体会比 280px 略矮；人体净高需选定候选后按躯干/脚部锚点另测（§2.1 补充口径）。

用法
    python Tools/visual_brief/compose_1016_candidates.py
"""

import json
import os

from PIL import Image, ImageDraw
import numpy as np

PROJ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ASSET_DIR = os.path.join(PROJ, "Enemy1016ArtSource", "02_IdentityImages")
REF_1011 = os.path.join(PROJ, "Assets", "Sprites", "Enemy", "Enemy1_1", "Enemy_1011_idle1.png")
REF_101 = os.path.join(PROJ, "Assets", "Sprites", "Enemy", "Enemy1", "Enemy1_idle1.png")

CANDIDATES = ["c1B", "c2", "c3"]
CANVAS = 512
TARGET_BODY_H = 280          # 54.7% of 512
TARGET_BOTTOM_ROW = 414      # 97px bottom margin
ALPHA_THRESHOLD = 128


def load_rgba(path):
    return Image.open(path).convert("RGBA")


def measure(img):
    arr = np.asarray(img)
    alpha = arr[:, :, 3]
    h, w = alpha.shape
    visible = alpha >= ALPHA_THRESHOLD
    rows = np.where(visible.any(axis=1))[0]
    cols = np.where(visible.any(axis=0))[0]
    rgb = arr[:, :, :3].astype(np.float32)
    body = alpha >= ALPHA_THRESHOLD
    near_white = (rgb[:, :, 0] > 240) & (rgb[:, :, 1] > 240) & (rgb[:, :, 2] > 240) & body
    out = {
        "size": [w, h],
        "bbox": [int(cols[0]), int(rows[0]), int(cols[-1]), int(rows[-1])],
        "bbox_h": int(rows[-1] - rows[0] + 1),
        "bbox_w": int(cols[-1] - cols[0] + 1),
        "bottom_row": int(rows[-1]),
        "bottom_margin": int(h - 1 - rows[-1]),
        "center_x": round(float((cols[0] + cols[-1]) / 2.0), 1),
        "canvas_center_x": round((w - 1) / 2.0, 1),
        "alpha_ge128_ratio": round(float(body.sum()) / (w * h), 4),
        "near_white_ratio_of_body": round(float(near_white.sum()) / max(1, int(body.sum())), 4),
        "alpha_zero_corners": bool(alpha[0, 0] == 0 and alpha[0, -1] == 0 and alpha[-1, 0] == 0 and alpha[-1, -1] == 0),
    }
    return out


def normalize(img, bbox, target_h=TARGET_BODY_H, target_bottom=TARGET_BOTTOM_ROW, canvas=CANVAS):
    left, top, right, bottom = bbox
    crop = img.crop((left, top, right + 1, bottom + 1))
    scale = target_h / float(crop.height)
    new_size = (max(1, int(round(crop.width * scale))), target_h)
    crop = crop.resize(new_size, Image.LANCZOS)
    out = Image.new("RGBA", (canvas, canvas), (0, 0, 0, 0))
    x = int(round((canvas - crop.width) / 2.0))
    y = target_bottom - crop.height + 1
    out.alpha_composite(crop, (x, y))
    return out


def checker(size, a=(232, 232, 232, 255), b=(198, 198, 198, 255), cell=16):
    img = Image.new("RGBA", size, a)
    d = ImageDraw.Draw(img)
    for y in range(0, size[1], cell):
        for x in range(0, size[0], cell):
            if ((x // cell) + (y // cell)) % 2:
                d.rectangle([x, y, x + cell - 1, y + cell - 1], fill=b)
    return img


def paste_on_checker(img, scale_to):
    bg = checker((scale_to, scale_to))
    im = img.resize((scale_to, scale_to), Image.LANCZOS) if img.size != (scale_to, scale_to) else img.copy()
    bg.alpha_composite(im, (0, 0))
    return bg.convert("RGB")


def red_flash(img):
    arr = np.asarray(img.convert("RGBA")).astype(np.float32)
    arr[:, :, 0] *= 1.0
    arr[:, :, 1] *= 0.35
    arr[:, :, 2] *= 0.35
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGBA")


def main():
    report = {"candidates": {}, "normalized": {}}
    thumbs = []
    norm_thumbs = []
    flash_thumbs = []

    ref1011 = load_rgba(REF_1011)
    ref101 = load_rgba(REF_101)
    report["ref_1011_idle"] = measure(ref1011)
    report["ref_101_idle"] = measure(ref101)

    thumbs.append((paste_on_checker(ref1011, CANVAS), "1011 idle (style ref)"))
    thumbs.append((paste_on_checker(ref101, CANVAS), "101 idle (size ref)"))

    for cand in CANDIDATES:
        path = os.path.join(ASSET_DIR, "1016_identity_v1_%s_raw.png" % cand)
        if not os.path.isfile(path):
            raise SystemExit("missing candidate: %s" % path)
        img = load_rgba(path)
        m = measure(img)
        report["candidates"][cand] = m
        norm = normalize(img, m["bbox"])
        nm = measure(norm)
        report["normalized"][cand] = nm
        thumbs.append((paste_on_checker(img, CANVAS), "candidate %s (raw)" % cand))
        norm_thumbs.append((paste_on_checker(norm, CANVAS), "%s 512 normalized" % cand))
        flash_thumbs.append((paste_on_checker(red_flash(norm), CANVAS), "%s flash red" % cand))

    pad = 12
    label_h = 22
    width = len(thumbs) * (CANVAS + pad) + pad
    rows = [thumbs, norm_thumbs, flash_thumbs]
    heights = [CANVAS + pad + label_h for _ in rows]
    sheet_w = max(sum(CANVAS + pad for _ in r) + pad for r in rows)
    sheet_h = sum(heights) + pad
    sheet = Image.new("RGB", (sheet_w, sheet_h), (24, 24, 28))
    d = ImageDraw.Draw(sheet)
    y = pad
    for row, h in zip(rows, heights):
        x = pad
        for im, label in row:
            sheet.paste(im, (x, y))
            d.text((x + 4, y + CANVAS + 4), label, fill=(235, 235, 235))
            x += CANVAS + pad
        y += h

    out_png = os.path.join(ASSET_DIR, "1016_identity_v1_candidates.png")
    sheet.save(out_png)
    out_json = os.path.join(ASSET_DIR, "1016_identity_v1_candidates.measure.json")
    with open(out_json, "w", encoding="utf-8") as fh:
        json.dump(report, fh, indent=2, ensure_ascii=False)

    print(json.dumps(report, indent=2, ensure_ascii=False))
    print("\nsheet:", out_png)


if __name__ == "__main__":
    main()
