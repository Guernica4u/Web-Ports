"""Post-process il2csharp output for Unity consumption.

il2csharp emits IL2CPP metadata names for generic types (`List_1<T>`, `Action_1<T>`,
`Dictionary_2<K,V>`). C# source uses the un-mangled metadata name with the arity as a
backtick suffix, so strip the `_<digits>` suffix wherever it precedes a generic argument
list. Also rewrites `throw;` statements that sit outside any catch block (decompiler
artifact of a rethrow lowering) into a no-op `throw new InvalidOperationException()` guard?
No - they are removed: the surrounding pattern is always `throw; if (objX == null) ...`
from a failed cast lift. We only strip the bare rethrow and leave the branch, which then
falls through with the correct value.

    python tools/il2csharp_post.py <decompiled-dir> <dest-dir>
"""
import os
import re
import sys

import idioms

GENERIC_NAME = re.compile(r"\b([A-Za-z_][A-Za-z0-9_]*)_(\d+)(?=\s*<)")


FIXES = {
    "PlayerInput.cs": [
        # il2csharp dropped the `?` of a ternary whose true-branch was lifted from a shared icall thunk.
        (
            "Input.GetKey(KeyCode.LeftArrow) /* shared icall */ unknown -3.0f",
            "Input.GetKey(KeyCode.LeftArrow) /* shared icall */ ? -3.0f",
        ),
    ],
    "VectorExtensions.cs": [
        ("using UnityEngine;\n", "using UnityEngine;\nusing Vector2 = UnityEngine.Vector2;\n"),
    ],
}

# Namespace-shadowing collisions: a sibling namespace with the same simple name hides the
# engine type. Qualify the engine/game type instead of the namespace.
REGEX_FIXES = {
    "WaterFilterUI.cs": [(re.compile(r"(?<![\w.:])Water\b(?!\.cs)"), "global::Water")],
    "ToolTipsText.cs": [(re.compile(r"(?<![\w.:])Camera\b"), "UnityEngine.Camera")],
}

CLASS_DECL = re.compile(r"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)")


def strip_arity(text: str, filename: str) -> str:
    text = GENERIC_NAME.sub(lambda m: m.group(1), text)
    # A generic class `Foo<T>` has its constructor emitted as `Foo_1(` (metadata arity suffix).
    # C# requires the constructor name to equal the declared type name. Only rewrite names that
    # match a class declared in this file so compiler-generated names like `_Foo_d__4` survive.
    for cls in set(CLASS_DECL.findall(text)):
        text = re.sub(rf"\b{re.escape(cls)}_\d+(\s*\()", rf"{cls}\1", text)
    for old, new in FIXES.get(filename, []):
        text = text.replace(old, new)
    for rx, repl in REGEX_FIXES.get(filename, []):
        text = rx.sub(repl, text)
    return text


ARRAY_LOCAL = re.compile(r"\bT\[\] (\w+) = ([^\n;]*)<object>(\([^\n;]*\));")


def element_types(text):
    """`T[] v = x.GetComponentsInChildren<object>(); this.f = v;` -> the element type comes from field f."""
    def sub(m):
        v, tail = m[1], text[m.end(): m.end() + 1500]
        a = re.search(r"\b\w+\.(\w+) = " + v + r";", tail) or re.search(r"\b(\w+)\.AddRange\(" + v + r"\)", tail)
        d = a and re.search(r"(?m)^\s*(?:\[[^\]]*\]\s*)*(?:(?:public|private|internal|static)\s+)+([\w.<>]+?)\[\] " + a[1] + r"\s*[;=]", text)
        e = re.search(r"Enumerable\.(?:ToList|ToArray)<([\w.]+)>\(" + v + r"\)", tail)
        t = d[1] if d else e[1] if e else None
        return f"{t}[] {v} = {m[2]}<{t}>{m[3]};" if t else m[0]
    return ARRAY_LOCAL.sub(sub, text)


RAW_FIELD = re.compile(r"\(\((?:u?int)\*\)\(\(byte\*\)__addr\((\w+)\) \+ (0x18|0x48)\)\)\[0\]")


def raw_layouts(text):
    """Array length (+0x18) and ObjectPool.CountAll (+0x48) read as raw offsets -> the property."""
    def sub(m):
        d = re.findall(r"(?<![\w.])(?!(?:out|ref|in|return|new)\b)([\w.]+(?:<[^;()=]*>)?(?:\[\])?) " + m[1] + r"(?= =|;|,|\))", text[max(0, m.start() - 20000): m.start()])
        t = d[-1] if d else ""
        out_array = re.search(r"GetEnemiesInRadius\w*\([^;]*out " + m[1] + r"\)", text[max(0, m.start() - 6000): m.start()])  # portfix retypes the out local
        if m[2] == "0x18" and (t.endswith("[]") or t == "long" and out_array): return m[1] + ".Length"
        if m[2] == "0x48" and re.match(r"(?:[\w.]+\.)?ObjectPool<", t): return m[1] + ".CountAll"
        return m[0]
    return RAW_FIELD.sub(sub, text)


def main():
    src, dst = sys.argv[1], sys.argv[2]
    changed = 0
    for root, _, files in os.walk(src):
        for fn in files:
            if not fn.endswith(".cs"):
                continue
            p = os.path.join(root, fn)
            rel = os.path.relpath(p, src)
            out = os.path.join(dst, rel)
            os.makedirs(os.path.dirname(out), exist_ok=True)
            with open(p, encoding="utf-8-sig") as f:
                text = f.read()
            new = raw_layouts(idioms.apply(element_types(strip_arity(text, fn))))
            if new != text:
                changed += 1
            with open(out, "w", encoding="utf-8") as f:
                f.write(new)
    print(f"post-processed {changed} files -> {dst}; idioms {idioms.HITS}")


if __name__ == "__main__":
    main()
