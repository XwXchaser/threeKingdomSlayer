# -*- coding: utf-8 -*-
"""六人并排同族比例研究图 v3（1011 / 1012 / 1013 / 1051 / 1021 / 1014 投壶兵·民兵版 + 瘦脸奸笑）。

v2 相对 v1 的两处改动（依据 plan/session-handoff-20261114.md §7.7 + §7.8）：
  ① 输入图从「已部署精灵帧」换成「像素风锚图 / 身份锚图」（v4 组图那套）
     —— 教训八：已部署像素帧只会被当成形体参考，整图会被重绘成平滑厚涂。
  ② 1014 改成「与 1012 同源的基层民兵 + 小型单手水壶」（v1 的重甲抱大陶壶方向已否决）。

依据：Locus/knowledge/plan/session-handoff-20261114.md §7.8
     Locus/knowledge/design/enemy-1014-art-brief.md §7
提示词与参考图清单的唯一真源：Tools/visual_brief/prompts/enemy_proportion_lineup_1014_v2.*
接口：POST https://api.muskapis.com/v1/images/edits（multipart，**六张 image[]**，顺序固定）
模型：gpt-image-2.6-sunburst（发起前用 GET /v1/models 核对）
  ⚠ 若返回 503 upstream_unavailable（上游抖动，非内容拦截）→ 等 60~120s 重试一次
参数：size=1536x1024 / quality=max / 不发 input_fidelity / output_format=png / n=1 / 不传 background
纪律：最多提交一次，不自动重试，不覆盖已有产物；400 不计费，可改措辞再试但不得降级输入图

用法
    python Tools/visual_brief/submit_enemy_proportion_lineup_1014_v3_small.py --dry-run
    python Tools/visual_brief/submit_enemy_proportion_lineup_1014_v3_small.py --approve
"""
from __future__ import annotations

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
PROMPT_EN_FILE = "enemy_proportion_lineup_1014_v3.txt"
PROMPT_CN_FILE = "enemy_proportion_lineup_1014_v3.cn.txt"
NEG_FILE = "enemy_proportion_lineup_1014_v3.negative.txt"
REFS_FILE = "refs_enemy_proportion_lineup_1014_v3_small.json"

OUT_DIR = r"C:/Users/steam/Pictures/gptGen/enemy_proportion_lineup_1014_v3_small"
OUT_NAME = "enemy_proportion_lineup_1014_v3_small.png"
ENDPOINT = "https://api.muskapis.com/v1/images/edits"
MODELS_ENDPOINT = "https://api.muskapis.com/v1/models"
MODEL = "gpt-image-2.6-sunburst"
SIZE = "1536x1024"
QUALITY = "max"
INPUT_FIDELITY = None  # 不发该字段；max+high 同发稳定 502（见 memory/gpt-image-workflow-check-20261022.md）
TIMEOUT = 900


def abs_path(p: str) -> str:
    return p if os.path.isabs(p) else os.path.join(PROJ, p.replace("/", os.sep))


def read_text(name: str) -> str:
    with open(os.path.join(PROMPT_DIR, name), "r", encoding="utf-8") as fh:
        return fh.read().strip()


def sha256_file(path: str) -> str:
    with open(path, "rb") as fh:
        return hashlib.sha256(fh.read()).hexdigest()


def png_info(path: str) -> dict:
    with open(path, "rb") as fh:
        head = fh.read(33)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not a PNG")
    w, h = struct.unpack(">II", head[16:24])
    return {"width": w, "height": h, "bit_depth": head[24], "color_type": head[25]}


def build_multipart(fields, files):
    boundary = "----locus%s" % uuid.uuid4().hex
    out = bytearray()
    for k, v in fields.items():
        if v is None:
            continue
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


def check_models(key: str) -> dict:
    req = urllib.request.Request(MODELS_ENDPOINT, headers={"Authorization": "Bearer %s" % key})
    with urllib.request.urlopen(req, timeout=120) as resp:
        payload = json.loads(resp.read().decode("utf-8"))
    ids = sorted(item.get("id", "") for item in payload.get("data", []))
    return {"http_status": resp.status, "models": ids,
            "image_models": [i for i in ids if "image" in i]}


def load_refs():
    with open(os.path.join(PROMPT_DIR, REFS_FILE), "r", encoding="utf-8") as fh:
        data = json.load(fh)
    refs = sorted(data["references"], key=lambda r: r["order"])
    out = []
    for ref in refs:
        p = abs_path(ref["path"])
        if not os.path.isfile(p):
            raise SystemExit("参考图缺失: %s" % p)
        digest = sha256_file(p)
        prefix = ref.get("expected_sha256_prefix")
        if prefix and not digest.startswith(prefix):
            raise SystemExit("参考图哈希与清单不符: %s\n  期望前缀 %s\n  实际 %s"
                             % (p, prefix, digest))
        out.append((p, ref["role"], digest))
    return out


def main() -> int:
    ap = argparse.ArgumentParser(description="提交六人并排同族比例研究图 v3（轻量版：参考图长边 640，用于规避 503 重请求）")
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--approve", action="store_true")
    ap.add_argument("--model", default=MODEL)
    ap.add_argument("--timeout", type=int, default=TIMEOUT)
    args = ap.parse_args()

    prompt_en = read_text(PROMPT_EN_FILE)
    prompt_cn = read_text(PROMPT_CN_FILE)
    negative = read_text(NEG_FILE)
    prompt = prompt_en + "\n\nNegative constraints: " + negative

    refs = load_refs()
    img_out = os.path.join(OUT_DIR, OUT_NAME)

    if args.dry_run:
        print("=== 模型 ===\n%s" % args.model)
        print("=== 参考图（顺序固定，五张 image[]）===")
        total = 0
        for i, (p, role, digest) in enumerate(refs, 1):
            info = png_info(p)
            total += os.path.getsize(p)
            print("image %d: %s\n         %dx%d ct=%d  sha256=%s\n         %s"
                  % (i, p, info["width"], info["height"], info["color_type"], digest, role))
        print("参考图合计 %d bytes (%.2f MB)" % (total, total / 1048576.0))
        print("\n=== 提交用提示词（英文正文 + 英文负面词，%d 字符，sha256 %s）==="
              % (len(prompt), hashlib.sha256(prompt.encode("utf-8")).hexdigest()))
        print(prompt)
        print("\n=== 参数 ===")
        print("endpoint=%s\nmodel=%s size=%s quality=%s input_fidelity=%s output_format=png n=1"
              % (ENDPOINT, args.model, SIZE, QUALITY, INPUT_FIDELITY))
        print("不传 background；超时 %ds；自动重试 0；最多提交一次" % args.timeout)
        print("输出: %s" % img_out)
        print("中文存档: %s（%d 字符）" % (PROMPT_CN_FILE, len(prompt_cn)))
        return 0

    if not args.approve:
        raise SystemExit("未确认批准：加 --approve 才会真的提交（纪律：一次提交，不自动重试）")

    key = os.environ.get("MUSK_API_KEY")
    if not key:
        raise SystemExit("MUSK_API_KEY missing")
    os.makedirs(OUT_DIR, exist_ok=True)
    if os.path.exists(img_out):
        raise SystemExit("refusing to overwrite existing output: %s" % img_out)

    models = check_models(key)
    if args.model not in models["image_models"]:
        raise SystemExit("模型不可用: %s（当前图像模型 %s）" % (args.model, models["image_models"]))

    fields = {
        "model": args.model,
        "prompt": prompt,
        "size": SIZE,
        "quality": QUALITY,
        "input_fidelity": INPUT_FIDELITY,
        "output_format": "png",
        "n": "1",
    }
    body, ctype = build_multipart(fields, [("image[]", p) for p, _r, _d in refs])

    stem = OUT_NAME.replace(".png", "")
    with open(os.path.join(OUT_DIR, stem + ".prompt.txt"), "w",
              encoding="utf-8", newline="\n") as fh:
        fh.write(prompt)
    with open(os.path.join(OUT_DIR, stem + ".prompt_cn.txt"), "w",
              encoding="utf-8", newline="\n") as fh:
        fh.write(prompt_cn)
    with open(os.path.join(OUT_DIR, stem + ".prompt_negative.txt"), "w",
              encoding="utf-8", newline="\n") as fh:
        fh.write(negative)

    with open(os.path.join(OUT_DIR, stem + ".request.json"), "w",
              encoding="utf-8") as fh:
        json.dump({
            "version": "enemy_proportion_lineup_1014_v3_small",
            "handoff": r"Locus\knowledge\plan\session-handoff-20261114.md §7.13",
            "brief": r"Locus\knowledge\design\enemy-1014-art-brief.md §7",
            "endpoint": ENDPOINT,
            "method": "POST",
            "content_type": ctype,
            "fields": fields,
            "reference_images": [
                {"order": i + 1, "path": p, "role": role, "sha256": digest,
                 "bytes": os.path.getsize(p)}
                for i, (p, role, digest) in enumerate(refs)
            ],
            "models_check": models,
            "prompt_sha256": hashlib.sha256(prompt.encode("utf-8")).hexdigest(),
            "prompt_chars": len(prompt),
            "automatic_retries": 0,
            "read_timeout_seconds": args.timeout,
            "submitted_at_local": time.strftime("%Y-%m-%d %H:%M:%S"),
        }, fh, indent=2, ensure_ascii=False)

    request = urllib.request.Request(ENDPOINT, data=body, method="POST", headers={
        "Authorization": "Bearer %s" % key, "Content-Type": ctype})

    status = {"state": "submitted", "http_status": None, "seconds": None,
              "error": None, "output_image": img_out}
    t0 = time.time()
    try:
        with urllib.request.urlopen(request, timeout=args.timeout) as resp:
            raw = resp.read()
            status["http_status"] = resp.status
    except urllib.error.HTTPError as exc:
        status["state"] = "failed"
        status["error"] = "HTTPError %s: %s" % (exc.code, exc.read().decode("utf-8", "replace")[:800])
        status["seconds"] = round(time.time() - t0, 2)
        with open(os.path.join(OUT_DIR, stem + ".status.json"), "w",
                  encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        raise SystemExit(status["error"])
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "%s: %s" % (type(exc).__name__, exc)
        status["seconds"] = round(time.time() - t0, 2)
        with open(os.path.join(OUT_DIR, stem + ".status.json"), "w",
                  encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        raise SystemExit(status["error"])

    status["seconds"] = round(time.time() - t0, 2)
    payload = json.loads(raw.decode("utf-8"))
    item = payload["data"][0]
    if item.get("b64_json"):
        blob = base64.b64decode(item["b64_json"])
        status["download"] = "b64_json"
    elif item.get("url"):
        with urllib.request.urlopen(item["url"], timeout=300) as r:
            blob = r.read()
        status["download"] = "url"
    else:
        raise SystemExit("no image payload")

    cleaned = json.loads(raw.decode("utf-8"))
    for it in cleaned.get("data", []):
        if it.get("b64_json"):
            it["b64_json"] = "<base64 omitted; image saved to %s>" % img_out
    with open(os.path.join(OUT_DIR, stem + ".response.json"), "w",
              encoding="utf-8") as fh:
        json.dump(cleaned, fh, indent=2, ensure_ascii=False)

    with open(img_out, "wb") as fh:
        fh.write(blob)
    status.update(png_info(img_out))
    status["output_bytes"] = len(blob)
    status["output_sha256"] = hashlib.sha256(blob).hexdigest()
    status["usage"] = payload.get("usage")
    status["echoed_size"] = payload.get("size")
    status["echoed_quality"] = payload.get("quality")
    status["models_check"] = models
    status["state"] = "image_saved"
    with open(os.path.join(OUT_DIR, stem + ".status.json"), "w",
              encoding="utf-8") as fh:
        json.dump(status, fh, indent=2, ensure_ascii=False)
    print(json.dumps(status, indent=2, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
