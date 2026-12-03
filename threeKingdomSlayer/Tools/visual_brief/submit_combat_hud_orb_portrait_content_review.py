# -*- coding: utf-8 -*-
"""战斗 HUD｜经验球内部 + 玩家头像框 组合审阅图（单次请求）。

依据
    Locus/knowledge/plan/combat-hud-transparent-assets-handoff-20261130.md
        顶部「接续重点｜经验球内部与玩家头像框组合审阅方案」§B §C §D–§G
    skill/session-image-payload-discipline.md（图片只落盘，不进对话）

本次范围
    只产出 1 张不透明组合审阅图 + 审计记录。
    不裁图、不抠图、不派生正式层、不导入 Unity、不改工程资产。

接口
    POST https://api.muskapis.com/v1/images/edits
    model=gpt-image-2.6-sunburst / size=1536x1024 / quality=max
    output_format=png / n=1
    **不发送 background=transparent**（普通不透明审阅背景）
    **不发送 input_fidelity**（与 quality=max 同发在本路由有稳定 502/503 记录）
    超时 900s / 自动重试 0 / 本次只提交一次

纪律
    · 提交前 GET /v1/models 复核模型可用（零计费、不产图）
    · 三张参考按 图1 图2 图3 顺序上传，哈希必须与交接文档记录一致
    · 不覆盖已有产物；失败保留 request/response/status 并汇报，不改词、不降档、不换参考、不自动重发

用法
    python Tools/visual_brief/submit_combat_hud_orb_portrait_content_review.py --dry-run
    python Tools/visual_brief/submit_combat_hud_orb_portrait_content_review.py --approve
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
ART = os.path.join(PROJ, "_art_process", "Authoring")

ENDPOINT = "https://api.muskapis.com/v1/images/edits"
MODELS_ENDPOINT = "https://api.muskapis.com/v1/models"
MODEL = "gpt-image-2.6-sunburst"
SIZE = "1536x1024"
QUALITY = "max"
TIMEOUT = 900

AUDIT_DIR = r"C:/Users/Administrator/Pictures/gptGen/combat_hud_orb_portrait_content_review_v1"
DELIVER_DIR = os.path.join(ART, "combat_hud_p0", "orb_portrait_content_review_v1")

PROMPT_BASE = "combat_hud_orb_portrait_content_review_v1"
OUT_STEM = "combat_hud_orb_portrait_content_review_v1"

# 顺序即 image[] 顺序，不得调换
REFS = [
    {
        "order": 1,
        "path": os.path.join(ART, "combat_hud_transparent_v1", "experience_orb_frame_v1",
                             "combat_hud_experience_orb_frame_v1.png"),
        "role": "已验收经验球外环；约束外环/承托/材质，重点设计球内",
        "sha256": "b454f5599204501bd978f1aec02ee2b3c8cf7d10d628fbc9db19c4850c055803",
    },
    {
        "order": 2,
        "path": os.path.join(ART, "combat_hud_transparent_v1", "portrait_frame",
                             "combat_hud_portrait_frame_v1.png"),
        "role": "尚未验收头像框候选；仅作轮廓/材质/右侧轨道起点，不把烘焙红色当动态层",
        "sha256": "1ac4afb8498099668f9b2d1d3f80faa333adf299f5f1e7f3e5e8107885ce45b8",
    },
    {
        "order": 3,
        "path": os.path.join(ART, "combat_hud_concept_v1", "combat_hud_concept_v1.png"),
        "role": "当前 HUD 画风/材质/尺度与两组件位置关系；不复制整屏",
        "sha256": "d0cf1c8552b4fae6703d73629b2d0e43652e4efd4d27fdb272f210d01b278eb0",
    },
]


def sha256_file(path: str) -> str:
    with open(path, "rb") as fh:
        return hashlib.sha256(fh.read()).hexdigest()


def png_info(path: str) -> dict:
    with open(path, "rb") as fh:
        head = fh.read(33)
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError("not a PNG: %s" % path)
    width, height = struct.unpack(">II", head[16:24])
    return {"width": width, "height": height, "color_type": head[25],
            "bytes": os.path.getsize(path)}


def read_text(path: str) -> str:
    with open(path, "r", encoding="utf-8") as fh:
        return fh.read().strip()


def verify_refs() -> list:
    verified = []
    for ref in REFS:
        path = ref["path"]
        if not os.path.isfile(path):
            raise SystemExit("参考缺失: %s" % path)
        digest = sha256_file(path)
        if digest != ref["sha256"]:
            raise SystemExit("参考哈希不符: %s\n  期望 %s\n  实际 %s"
                             % (path, ref["sha256"], digest))
        info = png_info(path)
        verified.append({**ref, "verified_sha256": digest, **info})
    return verified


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
    try:
        with urllib.request.urlopen(req, timeout=120) as resp:
            payload = json.loads(resp.read().decode("utf-8"))
        status = resp.status
    except Exception as exc:  # noqa: BLE001
        return {"ok": False, "error": "%s: %s" % (type(exc).__name__, exc)}
    ids = sorted(item.get("id", "") for item in payload.get("data", []))
    image_models = [i for i in ids if "image" in i]
    return {"ok": True, "http_status": status, "image_models": image_models,
            "model_available": MODEL in image_models}


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--dry-run", action="store_true", help="只打印请求与校验结果，不提交")
    ap.add_argument("--approve", action="store_true", help="真正提交一次（需用户明确批准）")
    args = ap.parse_args()

    key = os.environ.get("MUSK_API_KEY")
    if not key:
        raise SystemExit("Missing MUSK_API_KEY")

    refs = verify_refs()
    en = read_text(os.path.join(PROMPT_DIR, PROMPT_BASE + ".txt"))
    cn = read_text(os.path.join(PROMPT_DIR, PROMPT_BASE + ".cn.txt"))
    neg = read_text(os.path.join(PROMPT_DIR, PROMPT_BASE + ".negative.txt"))
    neg_cn = read_text(os.path.join(PROMPT_DIR, PROMPT_BASE + ".negative_cn.txt"))
    prompt = en + "\n\nNegative constraints: " + neg

    fields = {
        "model": MODEL,
        "prompt": prompt,
        "size": SIZE,
        "quality": QUALITY,
        "output_format": "png",
        "n": "1",
    }

    img_out = os.path.join(AUDIT_DIR, OUT_STEM + ".png")
    deliver_out = os.path.join(DELIVER_DIR, OUT_STEM + ".png")

    summary = {
        "endpoint": ENDPOINT,
        "fields": {k: (v if k != "prompt" else "<%d chars>" % len(v)) for k, v in fields.items()},
        "prompt_chars": len(prompt),
        "prompt_sha256": hashlib.sha256(prompt.encode("utf-8")).hexdigest(),
        "references": [{"order": r["order"], "path": r["path"], "sha256": r["verified_sha256"],
                        "width": r["width"], "height": r["height"],
                        "color_type": r["color_type"], "bytes": r["bytes"]} for r in refs],
        "audit_output": img_out,
        "deliver_output": deliver_out,
        "output_exists": os.path.exists(img_out) or os.path.exists(deliver_out),
        "automatic_retries": 0,
    }

    print(json.dumps(summary, indent=2, ensure_ascii=False))

    if args.dry_run or not args.approve:
        print("\n[dry-run] 未提交。加 --approve 且仅在用户明确批准后提交一次。")
        print(json.dumps(check_models(key), indent=2, ensure_ascii=False))
        return 0

    if summary["output_exists"]:
        raise SystemExit("拒绝覆盖已有产物: %s" % img_out)

    os.makedirs(AUDIT_DIR, exist_ok=True)
    os.makedirs(DELIVER_DIR, exist_ok=True)

    request_json = os.path.join(AUDIT_DIR, OUT_STEM + ".request.json")
    response_json = os.path.join(AUDIT_DIR, OUT_STEM + ".response.json")
    status_json = os.path.join(AUDIT_DIR, OUT_STEM + ".status.json")

    body, ctype = build_multipart(fields, [("image[]", r["path"]) for r in refs])

    with open(os.path.join(AUDIT_DIR, OUT_STEM + ".prompt.txt"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write(prompt)
    with open(os.path.join(AUDIT_DIR, OUT_STEM + ".prompt_cn.txt"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write(cn)
    with open(os.path.join(AUDIT_DIR, OUT_STEM + ".negative.txt"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write(neg)
    with open(os.path.join(AUDIT_DIR, OUT_STEM + ".negative_cn.txt"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write(neg_cn)
    with open(request_json, "w", encoding="utf-8") as fh:
        json.dump({
            "batch": "combat_hud_orb_portrait_content_review_v1",
            "plan": r"Locus\knowledge\plan\combat-hud-transparent-assets-handoff-20261130.md",
            "endpoint": ENDPOINT,
            "method": "POST",
            "content_type": "multipart/form-data",
            "fields": {k: (v if k != "prompt" else "<prompt>") for k, v in fields.items()},
            "reference_images": [{"order": r["order"], "path": r["path"], "role": r["role"],
                                  "sha256": r["verified_sha256"], "bytes": r["bytes"]} for r in refs],
            "prompt_chars": len(prompt),
            "prompt_sha256": hashlib.sha256(prompt.encode("utf-8")).hexdigest(),
            "automatic_retries": 0,
            "read_timeout_seconds": TIMEOUT,
            "submitted_at_local": time.strftime("%Y-%m-%d %H:%M:%S"),
        }, fh, indent=2, ensure_ascii=False)

    request = urllib.request.Request(ENDPOINT, data=body, method="POST",
                                     headers={"Authorization": "Bearer %s" % key,
                                              "Content-Type": ctype})

    status = {"state": "submitted", "http_status": None, "seconds": None,
              "error": None, "output_image": img_out}
    t0 = time.time()
    try:
        with urllib.request.urlopen(request, timeout=TIMEOUT) as resp:
            raw = resp.read()
            status["http_status"] = resp.status
    except urllib.error.HTTPError as exc:
        status["state"] = "failed"
        status["error"] = "HTTPError %s: %s" % (exc.code, exc.read().decode("utf-8", "replace")[:1200])
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return 1
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "%s: %s" % (type(exc).__name__, exc)
        status["seconds"] = round(time.time() - t0, 2)
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return 1

    status["seconds"] = round(time.time() - t0, 2)
    with open(os.path.join(AUDIT_DIR, OUT_STEM + ".response.raw.json"), "wb") as fh:
        fh.write(raw)

    try:
        payload = json.loads(raw.decode("utf-8"))
    except Exception as exc:  # noqa: BLE001
        status["state"] = "failed"
        status["error"] = "非 JSON 响应: %s" % exc
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return 1

    usage = payload.get("usage")
    safe = {
        "id": payload.get("id"),
        "created": payload.get("created"),
        "created_by": payload.get("created_by", payload.get("model")),
        "size": payload.get("size"),
        "background": payload.get("background"),
        "output_format": payload.get("output_format"),
        "quality": payload.get("quality"),
        "usage": usage,
        "data_count": len(payload.get("data") or []),
        "has_url": bool((payload.get("data") or [{}])[0].get("url")),
        "has_b64": bool((payload.get("data") or [{}])[0].get("b64_json")),
    }
    with open(response_json, "w", encoding="utf-8") as fh:
        json.dump(safe, fh, indent=2, ensure_ascii=False)

    item = (payload.get("data") or [{}])[0]
    if item.get("b64_json"):
        blob = base64.b64decode(item["b64_json"])
        with open(img_out, "wb") as fh:
            fh.write(blob)
    elif item.get("url"):
        urllib.request.urlretrieve(item["url"], img_out)
    else:
        status["state"] = "failed"
        status["error"] = "响应无 url / b64_json"
        with open(status_json, "w", encoding="utf-8") as fh:
            json.dump(status, fh, indent=2, ensure_ascii=False)
        print(json.dumps(status, indent=2, ensure_ascii=False))
        return 1

    info = png_info(img_out)
    with open(img_out, "rb") as src, open(deliver_out, "wb") as dst:
        dst.write(src.read())
    deliver_info = png_info(deliver_out)
    status.update({"state": "ok", "png": info,
                   "sha256": sha256_file(img_out),
                   "deliver_sha256": sha256_file(deliver_out),
                   "deliver_png": deliver_info,
                   "audit_dir": AUDIT_DIR, "deliver_dir": DELIVER_DIR})
    with open(status_json, "w", encoding="utf-8") as fh:
        json.dump(status, fh, indent=2, ensure_ascii=False)
    print(json.dumps(status, indent=2, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    sys.exit(main())
