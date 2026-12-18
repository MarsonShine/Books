"""Python 3.10+. Offline by default. --live makes paid OpenAI API requests."""
import argparse
import json
import os
import time
from urllib.request import Request, urlopen

DURATION = dict(A=6, B=4, C=5, D=3)
GOAL = """两台机器从 0 同时开工。A、B、C、D 各执行一次，分别需 6、4、5、3 分钟。
每台机器按所给顺序连续执行，无空档、不可抢占。C 只能在 B 完成后开始。
找一份 9 分钟内完工的方案。先用 check 验证，失败时根据反馈调整。
通过就停，最终仅返回一个 JSON 对象，形如 {"left":"…","right":"…"}，
值为各自的任务字母串。这里只做模拟排程，不实际启动作业。"""
TOOLS = [{"type": "clock"}, {
    "type": "function", "name": "check", "strict": True,
    "description": "Check one schedule. Times are in minutes.",
    "parameters": {
        "type": "object", "additionalProperties": False,
        "properties": {k: {"type": "string"} for k in ("left", "right")},
        "required": ["left", "right"]
    }
}]
REASONING = {"experimental": {"persistent": {"deadline": "24h"}}}


def check(plan):
    if (type(plan) is not dict or set(plan) != {"left", "right"}
            or not all(type(v) is str for v in plan.values())
            or sorted(plan["left"] + plan["right"]) != list("ABCD")):
        return {"ok": False, "error": "Use each of ABCD exactly once."}
    start, finish = {}, {}
    for row in plan.values():
        t = 0
        for task in row:
            start[task] = t
            t += DURATION[task]
            finish[task] = t
    end = max(finish.values())
    return {"ok": end <= 9 and start["C"] >= finish["B"],
            "end": end, "start_C": start["C"], "finish_B": finish["B"]}


def request_body(previous, items):
    body = dict(model="gpt-6.3-astra", background=True, store=True,
                reasoning=REASONING, tools=TOOLS, instructions=GOAL, input=items)
    if previous:
        body["previous_response_id"] = previous
    return body


def api(path, data, timeout):
    req = Request("https://api.openai.com/v1/responses" + path,
                  data=None if data is None else json.dumps(data).encode(),
                  headers={"Authorization": "Bearer " + os.environ["OPENAI_API_KEY"],
                           "Content-Type": "application/json"})
    with urlopen(req, timeout=timeout) as r:
        return json.load(r)


def live(body):
    # This is a polling guard, not a guaranteed server-side spending cap.
    r = api("", body, 30)
    path = "/" + r["id"]
    print("id:", r["id"], flush=True)
    try:
        while r["status"] in ("queued", "in_progress"):
            if time.monotonic() >= stop_at:
                raise TimeoutError("local polling limit")
            time.sleep(2)
            r = api(path, None, 30)
    except (Exception, KeyboardInterrupt):
        print("Attempting cancellation:", path)
        api(path + "/cancel", {}, 15)
        raise
    return r


def run(send, until=float("inf")):
    previous, items, cutoff = None, "开始排程。", None
    passed, seen = [], {}
    for _ in range(6):
        if time.monotonic() >= until:
            raise TimeoutError("local limit")
        r = send(request_body(previous, items))
        if r["status"] != "completed":
            raise RuntimeError((r["status"], r.get("incomplete_details"), r.get("error")))
        out = r["output"]
        for x in out:
            if x["type"] == "reasoning_deadline":
                cutoff = x["deadline"]
        print(r["id"], "cutoff:", cutoff, "usage:", r.get("usage"))
        calls = [x for x in out if x["type"] == "function_call"]
        if not calls:
            texts = [p["text"] for x in out if x["type"] == "message"
                     and x.get("phase") != "commentary"
                     for p in x["content"] if p["type"] == "output_text"]
            answer = json.loads("".join(texts))
            if answer not in passed or not check(answer)["ok"]:
                raise ValueError("No matching verified solution")
            return answer
        previous, items = r["id"], []
        for c in calls:
            if c["name"] != "check" or time.monotonic() >= until:
                raise RuntimeError("tool denied or out of time")
            key, plan = c["call_id"], json.loads(c["arguments"])
            if key in seen and seen[key][0] != plan:
                raise ValueError("call_id conflict")
            if key not in seen:
                if len(seen) >= 8:
                    raise RuntimeError("tool limit")
                seen[key] = (plan, check(plan))
            result = seen[key][1]
            if result["ok"]:
                passed.append(plan)
            print(key, plan, "=>", result)
            items.append(dict(type="function_call_output", call_id=key,
                              output=json.dumps(result)))
    raise RuntimeError("response limit")


def offline(body):
    # Scripted model outputs. The verifier and the continuation path are real.
    prev = body.get("previous_response_id")
    if body["reasoning"] != REASONING or body["tools"] != TOOLS:
        raise ValueError("missing continuation settings")
    out = []
    if prev is None:
        out.append(dict(type="reasoning_deadline", reason="activated",
                        deadline="2026-12-19T09:00:00Z"))
        rid, cid, plan = "r1", "c1", dict(left="AC", right="BD")
    else:
        item, = body["input"]
        expected = {"r1": ("c1", False), "r2": ("c2", True)}
        if (item["type"] != "function_call_output" or
                (item["call_id"], json.loads(item["output"])["ok"]) != expected[prev]):
            raise ValueError("wrong tool result")
        plan = dict(left="AD", right="BC")
        if prev == "r2":
            msg = dict(type="message", content=[dict(type="output_text", text=json.dumps(plan))])
            return dict(id="r3", status="completed", output=[msg])
        rid, cid = "r2", "c2"
    out.append(dict(type="function_call", name="check", call_id=cid,
                    arguments=json.dumps(plan)))
    return dict(id=rid, status="completed", output=out)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--live", action="store_true", help="paid, stored responses")
    args = parser.parse_args()
    stop_at = time.monotonic() + 300
    print("PASS", run(live if args.live else offline, stop_at))
