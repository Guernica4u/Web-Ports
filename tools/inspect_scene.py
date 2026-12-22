"""Map a ripped scene/prefab's GameObjects to the MonoScript classes attached to them.

    python tools/inspect_scene.py <project-root> <asset-file> [--all] [--grep TEXT]

GameObject names come from the scene YAML; MonoBehaviour script names come from
m_Script GUIDs resolved through Assets/Scripts/**/*.cs.meta.
"""
import argparse
import os
import re
import sys

DOC = re.compile(r"--- !u!(\d+) &(-?\d+)[^\n]*\n")


def script_map(root):
    g2s = {}
    scripts = os.path.join(root, "Assets", "Scripts")
    for dp, _, fs in os.walk(scripts):
        for f in fs:
            if not f.endswith(".cs.meta"):
                continue
            t = open(os.path.join(dp, f), encoding="utf-8", errors="ignore").read()
            m = re.search(r"guid:\s*([0-9a-f]{32})", t)
            if m:
                g2s[m.group(1)] = f[:-8]
    return g2s


def parse_docs(text):
    parts = DOC.split(text)
    out = []
    for i in range(1, len(parts), 3):
        out.append((parts[i], parts[i + 1], parts[i + 2]))
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("root")
    ap.add_argument("asset")
    ap.add_argument("--grep", default="")
    ap.add_argument("--prefab", action="store_true")
    a = ap.parse_args()
    g2s = script_map(a.root)
    text = open(a.asset, encoding="utf-8", errors="ignore").read()
    docs = parse_docs(text)
    names = {}
    gotrans = {}
    for cls, id_, body in docs:
        if cls == "1":
            m = re.search(r"m_Name:\s*(.*)", body)
            names[id_] = (m.group(1).strip() if m else "?").replace("\ufeff", "")
            m = re.search(r"m_IsActive:\s*(\d)", body)
            gotrans[id_] = m.group(1) if m else "1"
        elif cls == "4":  # Transform
            m = re.search(r"m_GameObject:\s*\{fileID: (-?\d+)\}", body)
            if m:
                names.setdefault("T" + id_, m.group(1))
    comps = {}
    types = {}
    parents = {}
    for cls, id_, body in docs:
        go = re.search(r"m_GameObject:\s*\{fileID: (-?\d+)\}", body)
        if go and cls not in ("1",):
            gid = go.group(1)
            if cls == "4":
                p = re.search(r"m_Father:\s*\{fileID: (-?\d+)\}", body)
                if p and p.group(1) != "0":
                    parents[gid] = p.group(1)
            elif cls == "114":
                g = re.search(r"m_Script:\s*\{fileID: -?\d+, guid: ([0-9a-f]{32})", body)
                comps.setdefault(gid, []).append(g2s.get(g.group(1), "?" + g.group(1)) if g else "?noscr")
            else:
                comps.setdefault(gid, []).append("!" + cls)
    # resolve parent gameobject of transform id
    t2g = {}
    for cls, id_, body in docs:
        if cls == "4":
            m = re.search(r"m_GameObject:\s*\{fileID: (-?\d+)\}", body)
            if m:
                t2g[id_] = m.group(1)
    def name_of(gid):
        return names.get(gid, "?")
    # print tree
    children = {}
    roots = []
    for gid, g in names.items():
        pass
    for cls, id_, body in docs:
        if cls == "4":
            m = re.search(r"m_GameObject:\s*\{fileID: (-?\d+)\}", body)
            if not m:
                continue
            gid = m.group(1)
            p = re.search(r"m_Father:\s*\{fileID: (-?\d+)\}", body)
            pid = p.group(1) if p else "0"
            pg = t2g.get(pid)
            if pg:
                children.setdefault(pg, []).append(gid)
            else:
                roots.append(gid)
    def walk(gid, depth):
        nm = name_of(gid)
        cs = comps.get(gid, [])
        line = "  " * depth + ("[off] " if gotrans.get(gid) == "0" else "") + nm
        interesting = [c for c in cs if not c.startswith("!")]
        if interesting:
            line += "  { " + ", ".join(interesting) + " }"
        if not a.grep or a.grep.lower() in line.lower() or any(a.grep.lower() in c.lower() for c in cs):
            print(line)
        for c in children.get(gid, []):
            walk(c, depth + 1)
    if a.prefab:
        # prefab: single root
        pass
    seen = set()
    for r in roots:
        if r not in seen:
            walk(r, 0)
            seen.add(r)


if __name__ == "__main__":
    main()
