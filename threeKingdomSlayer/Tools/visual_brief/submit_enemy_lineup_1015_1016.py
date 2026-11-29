# -*- coding: utf-8 -*-
"""六人组图 v1（1011 / 1012 / 1015 / 1021 / 1014 / 1016）· 身份与比例研究图提交脚本。

依据：Locus/knowledge/plan/enemy-idle-art-handoff-20261129.md
      §2.1 组图规格 / §3 两名新兵身份 brief / §4.1 参考图与参数 / §4.2-§4.4 中英提示词与负面词

提示词与参考图清单的唯一真源
    Tools/visual_brief/prompts/enemy_proportion_lineup_1015_1016_v1.txt        英文正文（提交）
    Tools/visual_brief/prompts/enemy_proportion_lineup_1015_1016_v1.cn.txt     中文正文（留档）
    Tools/visual_brief/prompts/enemy_proportion_lineup_1015_1016_v1.negative.txt  英文负面词
    Tools/visual_brief/prompts/refs_enemy_proportion_lineup_1015_1016_v1.json  三张参考图的顺序与职责

接口（沿用项目既有链路）
    POST https://api.muskapis.com/v1/images/edits
    multipart/form-data；图片字段名 `image[]`，顺序固定为 1→3
    model=gpt-image-2.6-sunburst / size=1536x1024 / quality=max / output_format=png / n=1
    **不发送 input_fidelity**：`quality=max` + `input_fidelity=high` 同发在本路由稳定 502/503
      （见 memory/gpt-image-workflow-check-20261022.md「2026-11-29 复检」）
    不发送 background：本轮要平匀中性灰审阅图，不要求 Alpha
    超时 900s / 自动重试 0

纪律
    · 提交前 GET /v1/models 复核模型可用（零计费）；参考图哈希必须与清单一致
    · 一次提交；不覆盖已有产物；失败保留 request/response/status 并汇报，不自动重发或改参数
    · 先落盘图片再清洗响应 JSON
    · 结果同时归档到 C:/Users/steam/Pictures/gptGen/ 与 _art_process/Authoring/ 交付目录

用法
    python Tools/visual_brief/submit_enemy_lineup_1015_1016.py --dry-run
    python Tools/visual_brief/submit_enemy_lineup_1015_1016.py --approve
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
VERSION_PREFIX = "enemy_proportion_lineup_1015_1016_"
DEFAULT_VERSION = "v2"

ENDPOINT = "https://api.muskapis.com/v1/images/edits"
MODELS_ENDPOINT = "https://api.muskapis.com/v1/models"
MODEL = "gpt-image-2.6-sunburst"
SIZE = "1536x1024"
QUALITY = "max"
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
    width, height = struct.unpack(">II", head[16:24])
    return {"width": width, "height": height, "bit_depth": head[24], "color_type": head[25]}


def check_models(key: str) -> dict:
    req = urllib.request.Request(MODELS_ENDPOINT, headers={"Authorization": "Bearer %s" % key})
    with urllib.request.urlopen(req, timeout=120) as resp:
        payload = json.loads(resp.read().decode("utf-8"))
    ids = sorted(item.get("id", "") for item in payload.get("data", []))
    return {"http_status": resp.status, "models": ids,
            "image_models": [i for i in ids if "image" in i]}


def load_refs(refs_file: str):
    with open(os.path.join(PROMPT_DIR, refs_file), "r", encoding="utf-8") as fh:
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


def build_multipart(fields: dict, files) -> tuple:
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


def main() -> int:
    ap = argparse.ArgumentParser(description="提交六人组图（1011/1012/1015/1021/1014/1016）")
    ap.add_argument("--version", default=DEFAULT_VERSION, choices=["v1", "v2"],
                    help="方案版本（决定提示词真源与输出目录）；默认 v2")
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--approve", action="store_true")
    ap.add_argument("--model", default=MODEL)
    ap.add_argument("--timeout", type=int, default=TIMEOUT)
    args = ap.parse_args()

    version = VERSION_PREFIX + args.version
    prompt_en_file = version + ".txt"
    prompt_cn_file = version + ".cn.txt"
    neg_file = version + ".negative.txt"
    refs_file = "refs_" + version + ".json"
    out_dir = r"C:/Users/steam/Pictures/gptGen/" + version
    deliver_dir = os.path.join(PROJ, "_art_process", "Authoring", version)
    out_name = version + ".png"

    prompt_en = read_text(prompt_en_file)
    prompt_cn = read_text(prompt_cn_file)
    negative = read_text(neg_file)
    prompt = prompt_en + "\n\nNegative constraints: " + negative

    refs = load_refs(refs_file)
    img_out = os.path.join(out_dir, out_name)

    if args.dry_run:
        print("=== 模型 ===\n%s" % args.model)
        print("=== 参考图（顺序固定，%d 张 image[]）===" % len(refs))
        total = 0
        for i, (p, role, digest) in enumerate(refs, 1):
            info = png_info(p)
            total += os.path.getsize(p)
            print("image %d: %s\n         %dx%d ct=%d sha256=%s\n         %s"
                  % (i, p, info["width"], info["height"], info["color_type"], digest, role))
        print("参考图合计 %d bytes (%.2f MB)" % (total, total / 1048576.0))
        print("\n=== 提交用提示词（英文正文 + 英文负面词，%d 字符，sha256 %s）==="
              % (len(prompt), hashlib.sha256(prompt.encode("utf-8")).hexdigest()))
        print(prompt)
        print("\n=== 参数 ===")
        print("endpoint=%s\nmodel=%s size=%s quality=%s input_fidelity=不发送 output_format=png n=1"
              % (ENDPOINT, args.model, SIZE, QUALITY))
        print("不传 background；超时 %ds；自动重试 0；一次提交" % args.timeout)
        print("输出: %s" % img_out)
        print("中文存档: %s（%d 字符）" % (prompt_cn_file, len(prompt_cn)))
        return 0

    if not args.approve:
        raise SystemExit("未确认批准：加 --approve 才会真的提交（纪律：一次提交，不自动重试）")

    key = os.environ.get("MUSK_API_KEY")
    if not key:
        raise SystemExit("MUSK_API_KEY missing")
    os.makedirs(out_dir, exist_ok=True)
    os.makedirs(deliver_dir, exist_ok=True)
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
        "output_format": "png",
        "n": "1",
    }
    body, ctype = build_multipart(fields, [("image[]", p) for p, _r, _d in refs])

    stem = out_name[:-4]
    prompt_txt = os.path.join(out_dir, stem + ".prompt.txt")
    prompt_cn_txt = os.path.join(out_dir, stem + ".prompt_cn.txt")
    negative_txt = os.path.join(out_dir, stem + ".negative.txt")
    request_json = os.path.join(out_dir, stem + ".request.json")
    response_json = os.path.join(out_dir, stem + ".response.json")
    status_json = os.path.join(out_dir, stem + ".status.json")

    with open(prompt_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prompt)
    with open(prompt_cn_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prompt_cn)
    with open(negative_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(negative)
    with open(request_json, "w", encoding="utf-8") as fh:
        json.dump({
            "version": version,
            "handoff": r"Locus\knowledge\plan\enemy-idle-art-handoff-20261129.md",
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
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        raise SystemExit(status["error"])
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "%s: %s" % (type(exc).__name__, exc)
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        raise SystemExit(status["error"])

    status["seconds"] = round(time.time() - t0, 2)
    raw_resp_path = os.path.join(out_dir, stem + ".response.raw.json")
    with open(raw_resp_path, "wb") as fh:
        fh.write(raw)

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

    # 先落盘图片，再清洗响应 JSON
    with open(img_out, "wb") as fh:
        fh.write(blob)
    deliver_path = os.path.join(deliver_dir, out_name)
    with open(deliver_path, "wb") as fh:
        fh.write(blob)

    cleaned = json.loads(raw.decode("utf-8"))
    for it in cleaned.get("data", []):
        if it.get("b64_json"):
            it["b64_json"] = "<base64 omitted; image saved to %s>" % img_out
    with open(response_json, "w", encoding="utf-8") as fh:
        json.dump(cleaned, fh, indent=2, ensure_ascii=False)

    status.update(png_info(img_out))
    status["output_bytes"] = len(blob)
    status["output_sha256"] = hashlib.sha256(blob).hexdigest()
    status["delivered_copy"] = deliver_path
    status["usage"] = payload.get("usage")
    status["echoed_size"] = payload.get("size")
    status["echoed_quality"] = payload.get("quality")
    status["state"] = "image_saved"
    with open(status_json, "w", encoding="utf-8") as fh:
        json.dump(status, fh, indent=2, ensure_ascii=False)
    print(json.dumps(status, indent=2, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
