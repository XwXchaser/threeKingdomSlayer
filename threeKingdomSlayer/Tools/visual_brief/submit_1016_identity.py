"""1016 自爆兵 · idle 身份图候选提交脚本（单参考图：1011 已验收 idle）。

依据
    Locus/knowledge/plan/enemy-idle-art-handoff-20261129.md §2.1（画布/落位）、§4.2（提示词）、
    §4.3（负面词）、§5.1（每次 n=1、候选分别留档、不自动重试、不自动扩量）

提示词真源（唯一）
    Tools/visual_brief/prompts/1016_identity_v1.txt        英文本体（提交正文）
    Tools/visual_brief/prompts/1016_identity_v1.cn.txt     中文本体（留档）
    Tools/visual_brief/prompts/1016_identity_v1.negative.txt  英文负面词（接口无独立字段 → 附在正文末尾）
    Tools/visual_brief/prompts/refs_1016_identity_v1.json  参考图顺序与职责

接口（沿用项目既有链路）
    POST https://api.muskapis.com/v1/images/edits
    multipart/form-data；图片字段名 `image[]`
    model=gpt-image-2.6-sunburst / size=1024x1024 / quality=max
    output_format=png / n=1 / background=transparent（本轮走原生透明分支）
    **不发送 input_fidelity**（默认）：`quality=max` + `input_fidelity=high` 同发在本路由稳定 502，
      见 memory/gpt-image-workflow-check-20261022.md「2026-11-29 复检」；确需 fidelity 用
      `--input-fidelity high`，但要同时把 quality 降下来才可能过（P5/P8 探针口径）。
    response_format 不传（服务端回 b64_json）
    超时 900s / 自动重试 0

纪律
    · 提交前先 GET /v1/models 复核模型可用（零计费）
    · 一次只提交一张；不覆盖已有产物；失败先报告，不擅自连续重提
    · 先落盘图片再清洗响应 JSON（memory/gpt-image-workflow-check-20261022.md 坑 1）
    · 保存后立即实测真实 PNG color type / Alpha 直方图 / bbox，不以请求参数代替 Alpha 验收

用法
    python Tools/visual_brief/submit_1016_identity.py --candidate c1 --dry-run
    python Tools/visual_brief/submit_1016_identity.py --candidate c1 --approve
"""

import argparse
import base64
import hashlib
import json
import mimetypes
import os
import struct
import time
import urllib.error
import urllib.request
import uuid

PROJ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROMPT_DIR = os.path.join(PROJ, "Tools", "visual_brief", "prompts")
ASSET_DIR = os.path.join(PROJ, "Enemy1016ArtSource", "02_IdentityImages")
OUT_ROOT = r"C:/Users/steam/Pictures/gptGen/enemy1016_identity_v1"

VERSION = "1016_identity_v1"
ENDPOINT = "https://api.muskapis.com/v1/images/edits"
MODELS_ENDPOINT = "https://api.muskapis.com/v1/models"
MODEL = "gpt-image-2.6-sunburst"
SIZE = "1024x1024"
QUALITY = "max"
INPUT_FIDELITY = "none"   # none = 不发该字段（max+high 组合稳定 502）
BACKGROUND = "transparent"
TIMEOUT = 900


def abs_path(p):
    return p if os.path.isabs(p) else os.path.join(PROJ, p.replace("/", os.sep))


def read_text(name):
    with open(os.path.join(PROMPT_DIR, name), "r", encoding="utf-8") as fh:
        return fh.read().strip()


def load_refs(version):
    with open(os.path.join(PROMPT_DIR, "refs_%s.json" % version), "r", encoding="utf-8") as fh:
        return json.load(fh)


def sha256_file(path):
    with open(path, "rb") as fh:
        return hashlib.sha256(fh.read()).hexdigest()


def png_info(path):
    with open(path, "rb") as fh:
        head = fh.read(33)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not a PNG")
    if head[12:16] != b"IHDR":
        raise ValueError("no IHDR")
    width, height = struct.unpack(">II", head[16:24])
    return {"width": width, "height": height, "bit_depth": head[24], "color_type": head[25]}


def alpha_report(path):
    """实测 Alpha：直方图 / 全透明像素 / bbox(Alpha>=128) / 底留白与体量。"""
    from PIL import Image
    import numpy as np

    img = Image.open(path)
    mode = img.mode
    img = img.convert("RGBA")
    arr = np.asarray(img)
    alpha = arr[:, :, 3]
    h, w = alpha.shape
    visible = alpha >= 128
    rows = np.where(visible.any(axis=1))[0]
    cols = np.where(visible.any(axis=0))[0]
    out = {
        "pil_mode": mode,
        "size": [w, h],
        "alpha_full_transparent_px": int((alpha == 0).sum()),
        "alpha_ge128_px": int(visible.sum()),
        "alpha_min": int(alpha.min()),
        "alpha_max": int(alpha.max()),
    }
    if rows.size and cols.size:
        top, bottom = int(rows[0]), int(rows[-1])
        left, right = int(cols[0]), int(cols[-1])
        out["bbox_ge128"] = {"left": left, "top": top, "right": right, "bottom": bottom,
                            "width": right - left + 1, "height": bottom - top + 1}
        out["visible_height_px"] = bottom - top + 1
        out["visible_height_ratio"] = round((bottom - top + 1) / h, 4)
        out["bottom_margin_px"] = h - 1 - bottom
        out["bottom_margin_ratio"] = round((h - 1 - bottom) / h, 4)
        out["bbox_center_x"] = round((left + right) / 2.0, 1)
        out["canvas_center_x"] = round((w - 1) / 2.0, 1)
        out["corner_alphas"] = [int(alpha[0, 0]), int(alpha[0, -1]), int(alpha[-1, 0]), int(alpha[-1, -1])]
    return out


def check_models(key):
    req = urllib.request.Request(MODELS_ENDPOINT, headers={"Authorization": "Bearer %s" % key})
    with urllib.request.urlopen(req, timeout=60) as resp:
        payload = json.loads(resp.read().decode("utf-8"))
    ids = sorted({m["id"] for m in payload.get("data", [])})
    return {"all_models": ids, "image_models": [i for i in ids if "image" in i]}


def build_multipart(fields, files):
    boundary = "----locus%s" % uuid.uuid4().hex
    out = bytearray()
    for k, v in fields.items():
        out += ("--%s\r\n" % boundary).encode()
        out += ('Content-Disposition: form-data; name="%s"\r\n\r\n' % k).encode()
        out += (v + "\r\n").encode()
    for name, path in files:
        ctype = mimetypes.guess_type(path)[0] or "application/octet-stream"
        with open(path, "rb") as fh:
            blob = fh.read()
        out += ("--%s\r\n" % boundary).encode()
        out += ('Content-Disposition: form-data; name="%s"; filename="%s"\r\n'
                % (name, os.path.basename(path))).encode()
        out += ("Content-Type: %s\r\n\r\n" % ctype).encode()
        out += blob + b"\r\n"
    out += ("--%s--\r\n" % boundary).encode()
    return bytes(out), "multipart/form-data; boundary=%s" % boundary


def save_payload(item, out_path):
    b64 = item.get("b64_json")
    url = item.get("url")
    if b64:
        blob = base64.b64decode(b64)
        with open(out_path, "wb") as fh:
            fh.write(blob)
        return {"download": "b64_json", "bytes": len(blob)}
    if url:
        with urllib.request.urlopen(url, timeout=300) as resp:
            blob = resp.read()
        with open(out_path, "wb") as fh:
            fh.write(blob)
        return {"download": "url", "url": url, "bytes": len(blob)}
    raise SystemExit("no image payload (neither b64_json nor url)")


def main():
    ap = argparse.ArgumentParser(description="提交 1016 自爆兵 idle 身份图候选")
    ap.add_argument("--candidate", default="c1", help="候选编号 c1/c2/c3")
    ap.add_argument("--input-fidelity", default=INPUT_FIDELITY, choices=["none", "low", "high"],
                    help="input_fidelity 取值；默认 none = 不发该字段。"
                         "max + high 同发在本路由稳定 502（plan/combat-hud-equipment-selection-ui-handoff.md §318-334）")
    ap.add_argument("--model", default=MODEL)
    ap.add_argument("--timeout", type=int, default=TIMEOUT)
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--approve", action="store_true", help="确认已获用户批准，实际提交（会计费）")
    args = ap.parse_args()

    prompt_en = read_text(VERSION + ".txt")
    prompt_cn = read_text(VERSION + ".cn.txt")
    negative = read_text(VERSION + ".negative.txt")
    prompt = prompt_en + "\n\nNegative constraints: " + negative

    refs = load_refs(VERSION)
    images = [(abs_path(r["path"]), r["role"]) for r in refs["references"]]
    for p, _ in images:
        if not os.path.isfile(p):
            raise SystemExit("参考图缺失: %s" % p)

    stem = "%s_%s" % (VERSION, args.candidate)
    img_out = os.path.join(ASSET_DIR, stem + "_raw.png")

    if args.dry_run:
        print("=== 候选 %s ===" % args.candidate)
        print("=== 参考图（顺序）===")
        for i, (p, role) in enumerate(images, 1):
            info = png_info(p)
            print("image %d: %s\n         %dx%d color_type=%d sha256=%s\n         %s"
                  % (i, p, info["width"], info["height"], info["color_type"],
                     sha256_file(p)[:16], role))
        print("\n=== 提交正文（英文正文 + 英文负面词，%d 字符，sha256 %s）==="
              % (len(prompt), hashlib.sha256(prompt.encode("utf-8")).hexdigest()[:16]))
        print(prompt)
        print("\n=== 中文本体（留档，不提交）%d 字符 ===" % len(prompt_cn))
        print("\n=== 参数 ===")
        print("endpoint=%s\nmodel=%s size=%s quality=%s input_fidelity=%s output_format=png background=%s n=1"
              % (ENDPOINT, args.model, SIZE, QUALITY,
                 args.input_fidelity, BACKGROUND))
        print("超时 %ds；自动重试 0；一次提交" % args.timeout)
        print("输出: %s" % img_out)
        return 0

    if not args.approve:
        raise SystemExit("未确认批准：加 --approve 才会真的提交（纪律：一次提交，不自动重试）")

    key = os.environ.get("MUSK_API_KEY")
    if not key:
        raise SystemExit("MUSK_API_KEY missing")

    models = check_models(key)
    if args.model not in models["image_models"]:
        raise SystemExit("模型不可用: %s（当前图像模型 %s）" % (args.model, models["image_models"]))

    os.makedirs(OUT_ROOT, exist_ok=True)
    os.makedirs(ASSET_DIR, exist_ok=True)
    if os.path.exists(img_out):
        raise SystemExit("refusing to overwrite existing output: %s" % img_out)

    fields = {
        "model": args.model,
        "prompt": prompt,
        "size": SIZE,
        "quality": QUALITY,
        "output_format": "png",
        "background": BACKGROUND,
        "n": "1",
    }
    if args.input_fidelity != "none":
        fields["input_fidelity"] = args.input_fidelity
    body, ctype = build_multipart(fields, [("image[]", p) for p, _ in images])

    prompt_txt = os.path.join(OUT_ROOT, stem + ".prompt.txt")
    request_json = os.path.join(OUT_ROOT, stem + ".request.json")
    response_json = os.path.join(OUT_ROOT, stem + ".response.json")
    status_json = os.path.join(OUT_ROOT, stem + ".status.json")

    with open(prompt_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prompt)
    with open(request_json, "w", encoding="utf-8") as fh:
        json.dump({
            "version": VERSION,
            "candidate": args.candidate,
            "handoff": r"Locus\knowledge\plan\enemy-idle-art-handoff-20261129.md",
            "endpoint": ENDPOINT,
            "method": "POST",
            "content_type": ctype,
            "fields": fields,
            "input_fidelity": args.input_fidelity,
            "reference_images": [{"index": i + 1, "path": p, "sha256": sha256_file(p), "role": role}
                                 for i, (p, role) in enumerate(images)],
            "models_check": models,
            "prompt_sha256": hashlib.sha256(prompt.encode("utf-8")).hexdigest(),
            "prompt_chars": len(prompt),
            "automatic_retries": 0,
            "read_timeout_seconds": args.timeout,
            "submitted_at_local": time.strftime("%Y-%m-%d %H:%M:%S"),
        }, fh, indent=2, ensure_ascii=False)

    request = urllib.request.Request(
        ENDPOINT, data=body, method="POST",
        headers={"Authorization": "Bearer %s" % key, "Content-Type": ctype})

    status = {"state": "submitted", "candidate": args.candidate, "http_status": None,
              "seconds": None, "error": None, "output_image": img_out}
    t0 = time.time()
    try:
        with urllib.request.urlopen(request, timeout=args.timeout) as resp:
            raw = resp.read()
            status["http_status"] = resp.status
    except urllib.error.HTTPError as exc:
        status["state"] = "failed"
        status["error"] = "HTTPError %s: %s" % (exc.code, exc.read().decode("utf-8", errors="replace")[:800])
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        if exc.code in (502, 503) and "input_fidelity" in fields:
            print("提示：502/503 + input_fidelity 同 quality=max 是本路由已知失败组合；"
                  "去掉 input_fidelity（默认 --input-fidelity none）再试，不要原样连试。")
        raise SystemExit(status["error"])
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "%s: %s" % (type(exc).__name__, exc)
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        raise SystemExit(status["error"])

    status["seconds"] = round(time.time() - t0, 2)
    # 坑 1：先落盘图片，再清洗响应 JSON
    raw_resp_path = os.path.join(OUT_ROOT, stem + ".response.raw.json")
    with open(raw_resp_path, "wb") as fh:
        fh.write(raw)
    payload = json.loads(raw.decode("utf-8"))
    status.update(save_payload(payload["data"][0], img_out))

    cleaned = json.loads(raw.decode("utf-8"))
    for item in cleaned.get("data", []):
        if item.get("b64_json"):
            item["b64_json"] = "<base64 omitted; image saved to %s>" % img_out
    with open(response_json, "w", encoding="utf-8") as fh:
        json.dump(cleaned, fh, indent=2, ensure_ascii=False)

    status.update(png_info(img_out))
    status["output_bytes"] = os.path.getsize(img_out)
    status["output_sha256"] = sha256_file(img_out)
    status["usage"] = payload.get("usage")
    status["echoed_size"] = payload.get("size")
    status["echoed_quality"] = payload.get("quality")
    status["echoed_background"] = payload.get("background")
    try:
        status["alpha"] = alpha_report(img_out)
    except Exception as exc:  # noqa: BLE001
        status["alpha_error"] = "%s: %s" % (type(exc).__name__, exc)
    status["state"] = "image_saved"
    with open(status_json, "w", encoding="utf-8") as fh:
        json.dump(status, fh, indent=2, ensure_ascii=False)
    print(json.dumps(status, indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
