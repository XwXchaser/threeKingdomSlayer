# -*- coding: utf-8 -*-
"""批次 0：暗源火焰缩小辨识测试（零成本、不生成、不导入 Unity）。

做法
    把已裁的 RGBA 火焰（252×326）按等比缩到候选显示高度，检查：
        1. 是否仍是单一连通域（不碎）
        2. 内部结构（内焰/外焰分界）在目标尺寸是否还留得下
        3. 半透明边缘是否还在（缩小时若被压掉会变硬边黑边）
    缩放用预乘 alpha，避免 RGBA 直接缩产生的暗边。

产物
    Library/Locus/tmp/hud_batch0/flame_scale_check.png   对照图（深底 1:1 / 深底 4× / 浅底 4×）
    Library/Locus/tmp/hud_batch0/flame_scale_check.json  量测
"""
from __future__ import annotations

import json
import pathlib

import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = pathlib.Path(__file__).resolve().parents[2]
SRC = ROOT / "_art_process/Authoring/combat_hud_approved_crops_v1/crop07_shadow_source_flame_reference.png"
OUT = ROOT / "Library/Locus/tmp/hud_batch0"

HEIGHTS = [16, 20, 24, 32, 40]


def premultiplied_resize(img: Image.Image, size, method=Image.BOX) -> Image.Image:
    a = np.asarray(img.convert("RGBA")).astype(np.float32) / 255.0
    rgb, al = a[..., :3], a[..., 3:4]
    pm = np.concatenate([rgb * al, al], axis=2)
    pm_img = Image.fromarray((pm * 255.0 + 0.5).clip(0, 255).astype(np.uint8), "RGBA")
    pm_small = pm_img.resize(size, method)
    b = np.asarray(pm_small).astype(np.float32) / 255.0
    rgb2, al2 = b[..., :3], b[..., 3:4]
    straight = np.where(al2 > 1e-4, rgb2 / np.maximum(al2, 1e-4), 0.0)
    out = np.concatenate([straight, al2], axis=2)
    return Image.fromarray((out * 255.0 + 0.5).clip(0, 255).astype(np.uint8), "RGBA")


def components(mask: np.ndarray) -> int:
    h, w = mask.shape
    seen = np.zeros_like(mask, dtype=bool)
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


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    src = Image.open(SRC).convert("RGBA")
    rows = []
    tiles = []

    for h in HEIGHTS:
        w = max(1, round(src.width * h / src.height))
        small = premultiplied_resize(src, (w, h))
        a = np.asarray(small).astype(np.int16)
        al = a[..., 3]
        mask = al > 8
        ys, xs = np.nonzero(mask)
        comp = components(mask)
        semi = int(((al > 8) & (al < 240)).sum())
        total = int(mask.sum())
        # 水平中线 / 垂直中线的 alpha 段数（反映内部结构）
        if len(ys):
            cy = (ys.min() + ys.max()) // 2
            cx = (xs.min() + xs.max()) // 2
            row_runs, col_runs = 0, 0
            prev = False
            for v in mask[cy]:
                if v and not prev:
                    row_runs += 1
                prev = v
            prev = False
            for v in mask[:, cx]:
                if v and not prev:
                    col_runs += 1
                prev = v
        else:
            row_runs = col_runs = 0
        rows.append({
            "height": h, "width": w,
            "alpha_pixels": total,
            "coverage_in_bbox": round(total / max(1, w * h), 3),
            "components": comp,
            "semi_transparent_pixels": semi,
            "center_row_runs": row_runs,
            "center_col_runs": col_runs,
        })
        tiles.append((h, small))

    # 对照图
    cell_w, cell_h = 260, 150
    sheet = Image.new("RGB", (cell_w * len(tiles), cell_h * 3 + 40), (40, 40, 44))
    draw = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 14)
    except OSError:
        font = ImageFont.load_default()

    for i, (h, small) in enumerate(tiles):
        x0 = i * cell_w
        # 深底 1:1
        bg = Image.new("RGBA", (cell_w, cell_h), (22, 22, 26, 255))
        bg.alpha_composite(small, ((cell_w - small.width) // 2, (cell_h - small.height) // 2))
        sheet.paste(bg.convert("RGB"), (x0, 0))
        # 深底 4×
        z = small.resize((small.width * 4, small.height * 4), Image.NEAREST)
        bg2 = Image.new("RGBA", (cell_w, cell_h), (22, 22, 26, 255))
        zz = z.copy()
        zz.thumbnail((cell_w - 8, cell_h - 8), Image.NEAREST)
        bg2.alpha_composite(zz, ((cell_w - zz.width) // 2, (cell_h - zz.height) // 2))
        sheet.paste(bg2.convert("RGB"), (x0, cell_h))
        # 浅底 4×
        bg3 = Image.new("RGBA", (cell_w, cell_h), (238, 238, 236, 255))
        bg3.alpha_composite(zz, ((cell_w - zz.width) // 2, (cell_h - zz.height) // 2))
        sheet.paste(bg3.convert("RGB"), (x0, cell_h * 2))
        draw.text((x0 + 6, cell_h * 3 + 10), f"高 {h}px  ({small.width}x{small.height})",
                  fill=(235, 235, 235), font=font)

    sheet.save(OUT / "flame_scale_check.png")
    (OUT / "flame_scale_check.json").write_text(
        json.dumps({"source": str(SRC).replace("\\", "/"), "rows": rows}, ensure_ascii=False, indent=2),
        encoding="utf-8")
    for r in rows:
        print(r)
    print("->", OUT / "flame_scale_check.png")


if __name__ == "__main__":
    main()
