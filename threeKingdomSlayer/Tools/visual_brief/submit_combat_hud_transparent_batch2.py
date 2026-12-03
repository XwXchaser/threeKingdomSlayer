# -*- coding: utf-8 -*-
"""战斗 HUD 透明件 批次 2：头像框外框（含大招侧弧）+ 内部填充物。

依据
    Locus/knowledge/plan/combat-hud-transparent-split-generation-plan-20261130.md
        §4 分件表 / §6 参数 / §7.1 暂停键 / §7.2 防御键
    参考裁片 manifest：_art_process/Authoring/combat_hud_approved_crops_v1/crops.manifest.json

提示词真源（英文为提交正文，中文为存档，负向为英文）
    Tools/visual_brief/prompts/combat_hud_portrait_frame_v1.{txt,cn.txt,negative.txt}
    Tools/visual_brief/prompts/combat_hud_portrait_fill_v1.{txt,cn.txt,negative.txt}

接口
    POST https://api.muskapis.com/v1/images/edits
    model=gpt-image-2.6-sunburst / size=1024x1024 / quality=max
    background=transparent / output_format=png / n=1
    **不发送 input_fidelity**（quality=max + input_fidelity=high 在本路由有稳定 502/503 记录）
    超时 900s / 自动重试 0 / 每件只提交一次

纪律
    · 提交前 GET /v1/models 复核模型可用（零计费）
    · 参考图哈希与裁片产物一致才提交
    · 不覆盖已有产物；失败保留 request/response/status 并汇报，不自动重发或改参数

用法
    python Tools/visual_brief/submit_combat_hud_transparent_batch2.py --dry-run
    python Tools/visual_brief/submit_combat_hud_transparent_batch2.py --approve
    python Tools/visual_brief/submit_combat_hud_transparent_batch2.py --approve --only pause
"""
from __future__ import annotations

import argparse
import base64
import hashlib
import json
import mimetypes
import os
import struct
import sys
import time
import urllib.error
import urllib.request
import uuid

PROJ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PROMPT_DIR = os.path.join(PROJ, "Tools", "visual_brief", "prompts")
CROP_DIR = os.path.join(PROJ, "_art_process", "Authoring", "combat_hud_approved_crops_v1")

ENDPOINT = "https://api.muskapis.com/v1/images/edits"
MODELS_ENDPOINT = "https://api.muskapis.com/v1/models"
MODEL = "gpt-image-2.6-sunburst"
SIZE = "1024x1024"
QUALITY = "max"
BACKGROUND = "transparent"
TIMEOUT = 900
NO_BACKGROUND = False   # E1：去掉 background=transparent
TAG = ""                # 输出文件名/目录后缀，区分实验版本

AUDIT_ROOT = r"C:/Users/Administrator/Pictures/gptGen/combat_hud_transparent_v1"
DELIVER_ROOT = os.path.join(PROJ, "_art_process", "Authoring", "combat_hud_transparent_v1")

JOBS = [
    {
        "key": "portrait_frame",
        "only": "frame",
        "title": "头像框外框（含大招侧弧）",
        "prompt_base": "combat_hud_portrait_frame_v1",
        "ref": os.path.join(CROP_DIR, "crop05_ultimate_portrait_reference.png"),
        "ref_sha_prefix": "d1ffb13648872033",
        "ref_role": "图1：已选定头像框裁片，唯一造型依据（含大招侧弧）",
        "out_name": "combat_hud_portrait_frame_v1.png",
    },
    {
        "key": "portrait_fill",
        "only": "fill",
        "title": "头像框内部填充物（大招填充层）",
        "prompt_base": "combat_hud_portrait_fill_v1",
        "ref": os.path.join(CROP_DIR, "crop05_ultimate_portrait_reference.png"),
        "ref_sha_prefix": "d1ffb13648872033",
        "ref_role": "图1：已选定头像框裁片；本次只取框内开口的轮廓与色系",
        "out_name": "combat_hud_portrait_fill_v1.png",
    },
]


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


def read_text(path: str) -> str:
    with open(path, "r", encoding="utf-8") as fh:
        return fh.read().strip()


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


def check_models(key: str) -> dict:
    req = urllib.request.Request(MODELS_ENDPOINT, headers={"Authorization": "Bearer %s" % key})
    with urllib.request.urlopen(req, timeout=120) as resp:
        payload = json.loads(resp.read().decode("utf-8"))
    ids = sorted(item.get("id", "") for item in payload.get("data", []))
    return {"http_status": resp.status, "models": ids,
            "image_models": [i for i in ids if "image" in i]}


def prepare(job: dict):
    ref = job["ref"]
    if not os.path.isfile(ref):
        raise SystemExit("参考裁片缺失: %s" % ref)
    digest = sha256_file(ref)
    if not digest.startswith(job["ref_sha_prefix"]):
        raise SystemExit("参考裁片哈希不符: %s\n  期望前缀 %s\n  实际 %s"
                         % (ref, job["ref_sha_prefix"], digest))
    base = job["prompt_base"]
    en = read_text(os.path.join(PROMPT_DIR, base + ".txt"))
    cn = read_text(os.path.join(PROMPT_DIR, base + ".cn.txt"))
    neg = read_text(os.path.join(PROMPT_DIR, base + ".negative.txt"))
    prompt = en + "\n\nNegative constraints: " + neg
    return {"ref": ref, "ref_sha256": digest, "prompt_en": en, "prompt_cn": cn,
            "negative": neg, "prompt": prompt}


def submit(job: dict, prep: dict, key: str, model: str, timeout: int) -> dict:
    suffix = ("_" + TAG) if TAG else ""
    audit_dir = os.path.join(AUDIT_ROOT, job["key"] + suffix)
    deliver_dir = os.path.join(DELIVER_ROOT, job["key"] + suffix)
    os.makedirs(audit_dir, exist_ok=True)
    os.makedirs(deliver_dir, exist_ok=True)

    out_name = job["out_name"][:-4] + suffix + ".png"
    img_out = os.path.join(audit_dir, out_name)
    if os.path.exists(img_out):
        raise SystemExit("拒绝覆盖已有产物: %s" % img_out)

    stem = out_name[:-4]
    prompt_txt = os.path.join(audit_dir, stem + ".prompt.txt")
    prompt_cn_txt = os.path.join(audit_dir, stem + ".prompt_cn.txt")
    negative_txt = os.path.join(audit_dir, stem + ".negative.txt")
    request_json = os.path.join(audit_dir, stem + ".request.json")
    response_json = os.path.join(audit_dir, stem + ".response.json")
    status_json = os.path.join(audit_dir, stem + ".status.json")

    fields = {
        "model": model,
        "prompt": prep["prompt"],
        "size": SIZE,
        "quality": QUALITY,
        "output_format": "png",
        "n": "1",
    }
    if not NO_BACKGROUND:
        fields["background"] = BACKGROUND
    body, ctype = build_multipart(fields, [("image[]", prep["ref"])])

    with open(prompt_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prep["prompt"])
    with open(prompt_cn_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prep["prompt_cn"])
    with open(negative_txt, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prep["negative"])
    with open(request_json, "w", encoding="utf-8") as fh:
        json.dump({
            "batch": "combat_hud_transparent_batch2",
            "job": job["key"],
            "title": job["title"],
            "plan": r"Locus\knowledge\plan\combat-hud-transparent-split-generation-plan-20261130.md",
            "endpoint": ENDPOINT,
            "method": "POST",
            "content_type": ctype,
            "fields": fields,
            "reference_images": [{
                "order": 1, "path": prep["ref"], "role": job["ref_role"],
                "sha256": prep["ref_sha256"], "bytes": os.path.getsize(prep["ref"]),
            }],
            "prompt_sha256": hashlib.sha256(prep["prompt"].encode("utf-8")).hexdigest(),
            "prompt_chars": len(prep["prompt"]),
            "automatic_retries": 0,
            "read_timeout_seconds": timeout,
            "submitted_at_local": time.strftime("%Y-%m-%d %H:%M:%S"),
        }, fh, indent=2, ensure_ascii=False)

    request = urllib.request.Request(ENDPOINT, data=body, method="POST", headers={
        "Authorization": "Bearer %s" % key, "Content-Type": ctype})

    status = {"job": job["key"], "state": "submitted", "http_status": None,
              "seconds": None, "error": None, "output_image": img_out}
    t0 = time.time()
    try:
        with urllib.request.urlopen(request, timeout=timeout) as resp:
            raw = resp.read()
            status["http_status"] = resp.status
    except urllib.error.HTTPError as exc:
        status["state"] = "failed"
        status["error"] = "HTTPError %s: %s" % (exc.code, exc.read().decode("utf-8", "replace")[:1200])
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return status
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "%s: %s" % (type(exc).__name__, exc)
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return status

    status["seconds"] = round(time.time() - t0, 2)
    with open(os.path.join(audit_dir, stem + ".response.raw.json"), "wb") as fh:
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
        status["state"] = "failed"
        status["error"] = "no image payload"
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return status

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
    return status


def main() -> int:
    ap = argparse.ArgumentParser(description="战斗 HUD 透明件 批次 2（头像外框 + 填充）")
    ap.add_argument("--dry-run", action="store_true")
    ap.add_argument("--approve", action="store_true")
    ap.add_argument("--model", default=MODEL)
    ap.add_argument("--timeout", type=int, default=TIMEOUT)
    ap.add_argument("--only", choices=["frame", "fill"], default=None)
    ap.add_argument("--no-background", action="store_true", help="E1：不发送 background=transparent")
    ap.add_argument("--tag", default="", help="输出目录/文件名后缀，用于区分实验版本")
    args = ap.parse_args()

    global NO_BACKGROUND, TAG
    NO_BACKGROUND = args.no_background
    TAG = args.tag
    jobs = [j for j in JOBS if args.only is None or j["only"] == args.only]
    preps = {j["key"]: prepare(j) for j in jobs}

    if args.dry_run:
        for j in jobs:
            prep = preps[j["key"]]
            info = png_info(prep["ref"])
            print("=== %s ===" % j["title"])
            print("参考图: %s\n        %dx%d ct=%d sha256=%s\n        职责: %s"
                  % (prep["ref"], info["width"], info["height"], info["color_type"],
                     prep["ref_sha256"], j["ref_role"]))
            print("提交正文: %d 字符 sha256=%s"
                  % (len(prep["prompt"]), hashlib.sha256(prep["prompt"].encode("utf-8")).hexdigest()))
            print(prep["prompt"])
            print("参数: endpoint=%s model=%s size=%s quality=%s background=%s "
                  "output_format=png n=1 input_fidelity=不发送 超时=%ds 重试=0"
                  % (ENDPOINT, args.model, SIZE, QUALITY,
                     "不发送(E1)" if NO_BACKGROUND else BACKGROUND, args.timeout))
            print("输出文件: %s\n审计目录: %s\n交付目录: %s\n"
                  % (os.path.join(AUDIT_ROOT, j["key"] + (("_" + TAG) if TAG else ""), j["out_name"][:-4] + (("_" + TAG) if TAG else "") + ".png"),
                     os.path.join(AUDIT_ROOT, j["key"] + (("_" + TAG) if TAG else "")),
                     os.path.join(DELIVER_ROOT, j["key"] + (("_" + TAG) if TAG else ""))))
        return 0

    if not args.approve:
        raise SystemExit("未确认批准：加 --approve 才会真的提交（一次提交，不自动重试）")

    key = os.environ.get("MUSK_API_KEY")
    if not key:
        raise SystemExit("MUSK_API_KEY missing")

    models = check_models(key)
    if args.model not in models["image_models"]:
        raise SystemExit("模型不可用: %s（当前图像模型 %s）" % (args.model, models["image_models"]))
    print("模型可用: %s" % args.model)

    results = []
    for j in jobs:
        results.append(submit(j, preps[j["key"]], key, args.model, args.timeout))

    failed = [r for r in results if r.get("state") != "image_saved"]
    summary = {"batch": "batch2", "total": len(results), "failed": len(failed),
               "results": results}
    with open(os.path.join(AUDIT_ROOT, "batch2_summary.json"), "w", encoding="utf-8") as fh:
        json.dump(summary, fh, indent=2, ensure_ascii=False)
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
