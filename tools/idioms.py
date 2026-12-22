"""Collapse compiler idioms that il2csharp leaves spelled out (applied by il2csharp_post.py, text level):
   * interface calls: an inline search through the interface table, ending in an indirect call
   * unboxing: class compare + il2cpp_object_unbox + typed read
   * the finally block of a non-generic foreach
"""
import re

HITS = {"iface": 0, "iface_left": 0, "unbox": 0, "dispose": 0, "classcheck": 0}
# slot -> (source, kind, number of arguments); kind m = method, g = property getter
SLOTS = {
    "IEnumerator": {0: ("MoveNext", "m", 0, "bool"), 1: ("Current", "g", 0, "object"), 2: ("Reset", "m", 0, "void")},
    "ILocalesProvider": {0: ("Locales", "g", 0, "List<UnityEngine.Localization.Locale>"), 1: ("GetLocale", "m", 1, "UnityEngine.Localization.Locale")},
    "IButton": {0: ("Select", "m", 0, "void"), 1: ("Deselect", "m", 1, "void"), 2: ("GetButton", "m", 0, "UnityEngine.UI.Button"), 3: ("GetAssociatedContent", "m", 0, "UnityEngine.GameObject"),
                4: ("IsTabSelectable", "m", 0, "bool"), 5: ("Enable", "m", 0, "void"), 6: ("Disable", "m", 0, "void")},
    "IUpgradable": {0: ("GetName", "m", 0, "string"), 1: ("GetUpgradeDescription", "m", 3, "string"), 2: ("GetIcon", "m", 0, "Texture"), 3: ("GetLevel", "m", 0, "int"),
                    4: ("GetMaxLevel", "m", 0, "int"), 5: ("GetUpgradeOffer", "m", 1, "List<StatModifier>")},
    "CFSettings": {0: ("GetHeaders", "m", 0, "List<SettingHeader>")},
    "IShakeParameters": {10: ("PositionInfluence", "g", 0, "UnityEngine.Vector3"), 12: ("RotationInfluence", "g", 0, "UnityEngine.Vector3")},
}
CALL = r"sub_18026f510(?:/\*[^*]*\*/)?\((\w+), typeof\(([\w.<>]+)\), (\d+)\)"


def args_of(s):
    out, depth, cur = [], 0, ""
    for c in s:
        if c in "([{<": depth += 1
        if c in ")]}>": depth -= 1
        if c == "," and depth == 0: out.append(cur.strip()); cur = ""
        else: cur += c
    return out + [cur.strip()] if cur.strip() else out


def interface_calls(text):
    pos = 0
    while True:
        m = re.compile(r"(?m)^([ \t]*)(?:object|long|int|var) (\w+) = " + CALL + r";\n").search(text, pos)
        if not m: return text
        pos = m.end(); HITS["iface_left"] += 1
        res, recv, iface, slot = m[2], m[3], m[4], int(m[5])
        gen = re.match(r"IEnumerator<(.+)>$", iface)
        info = (("Current", "g", 0, gen[1]) if gen and slot == 0 else SLOTS.get(iface.split(".")[-1], {}).get(slot))
        if not info: continue
        # head: `object A = ((byte*)__addr(R.getClass()) + 0x12e)[0]; if (!(0 >= ...A...)) { goto L1; }`
        before = text[max(0, m.start() - 900): m.start()]
        h = None
        for h in re.finditer(r"[ \t]*(?:object|var|int|long) (\w+) = \(\(byte\*\)__addr\((\w+)\.getClass\(\)\) \+ 0x12e\)\[0\];\n(?:[ \t]*\w[^\n]*;\n)*?[ \t]*if \(!\(0 >= [^\n]*\)\)\n[ \t]*\{\n[ \t]*goto (L_\w+);\n[ \t]*\}\n", before): pass
        if not h: continue
        start = m.start() - len(before) + h.start()
        after = text[m.end():]
        g = re.match(r"((?:[ \t]*(?:[\w.<>\[\]]+ )?\w+ = \w+;\n)*)[ \t]*goto (L_\w+);\n", after)
        if not g: continue
        lab = re.search(r"(?m)^[ \t]*" + g[2] + r": ?;?\n?", after)
        if not lab: continue
        nvar = [x[0] for x in re.findall(r"(\w+) = (" + res + r");", g[1])] or [res]
        n = nvar[-1]
        tail = after[lab.end():]
        c = re.match(r"((?:[ \t]*(?:[\w.<>\[\]]+ )?\w+ = \w+;\n){0,4})([ \t]*)(.*?)(\([\w.<>]+\))?\(\(byte\*\)__addr\(" + n + r"\) \+ 0x0\)\[0\]\(\)\(", tail)
        if not c or "\n" in c[3]: continue
        i, d = c.end(), 1
        while d: d += {"(": 1, ")": -1}.get(tail[i], 0); i += 1
        a = args_of(tail[c.end(): i - 1])
        name, kind, count, rtype = info
        call = f"{a[0]}.{name}" + ("" if kind == "g" else "(" + ", ".join(x.lstrip("&") if name == "GetLocale" else x for x in a[1: 1 + count]) + ")")
        lead = re.sub(r"^(object|long|int|var|string)(?= \w+ = $)", rtype, c[3])
        middle = text[start + (h.end() - h.start()): m.start()]                # copies + label of the taken path
        middle = re.sub(r"(?m)^[ \t]*L_\w+: ?;?\n", lambda k: k[0] if re.search(r"goto " + k[0].strip(" :;\n\t") + ";", text[:start]) else "", middle)
        copies = re.sub(r"[ \t]*(?:[\w.<>\[\]]+ )?" + n + r" = " + res + r";\n", "", g[1])
        text = text[:start] + middle + copies + c[1] + c[2] + lead + (c[4] or "") + call + tail[i:]
        # the label we removed stays reachable only if something else jumps to it
        HITS["iface"] += 1; HITS["iface_left"] -= 1; pos = start
        text = re.sub(r"if \(" + (re.search(r"(\w+) = $", lead) or [0, "\0"])[1] + r" == null\)", lambda k: k[0] if rtype not in ("bool", "int") else "if (!" + re.search(r"(\w+) = $", lead)[1] + ")" if rtype == "bool" else "if (" + re.search(r"(\w+) = $", lead)[1] + " == 0)", text, count=1) if re.search(r"(\w+) = $", lead) else text


CLS = r"\(\(byte\*\)__addr\((?:\(\(byte\*\)__addr\((\w+)\) \+ 0x0\)\[0\]|([\w.]+)\.getClass\(\))\) \+ 0x40\)\[0\]"


def boxed(text):
    alias = {m[1]: m[2] for m in re.finditer(r"(?:object|var|long) (\w+) = \(\(byte\*\)typeof\(([\w.<>]+)\) \+ 0x40\)\[0\];", text)}
    kinds = []
    def check(m):
        v, t = m[1] or m[2], m[4] or alias.get(m[5])
        if not t: return m[0]
        kinds.append((m.start(), v, t)); HITS["classcheck"] += 1
        return f"if ({'!' if m[3] == '!=' else ''}({v} is {t}))".replace("if ((", "if ((")
    for _ in range(1):
        text2 = re.sub(r"if \(" + CLS + r" (!=|==) (?:\(\(byte\*\)typeof\(([\w.<>]+)\) \+ 0x40\)\[0\]|(\w+))\)", check, text)
    text = text2
    # unbox of a value whose class was just compared
    for m in reversed(list(re.finditer(r"object (\w+) = il2cpp_object_unbox\((\w+)\);", text))):
        u, v = m[1], m[2]
        k = None
        for k in re.finditer(r"\(" + v + r" is ([\w.<>]+)\)", text[max(0, m.start() - 1500): m.start()]): pass
        if not k: continue
        t, head, tail = k[1], text[:m.start()], text[m.end():]
        end = re.search(r"\b\w+ " + u + r" = |\n(?:    ){1,3}\}\n", tail); end = end.start() if end else len(tail)
        body = tail[:end]
        num = u if t in ("int", "float", "bool") else f"((int){u})"
        body = body.replace(f"((int*)((byte*)__addr({u}) + 0x0))[0]", num).replace(f"((float*)((byte*)__addr({u}) + 0x0))[0]", u).replace(f"((byte*)__addr({u}) + 0x0)[0]", u)
        text = head + f"{t} {u} = ({t}){v};" + body + tail[end:]; HITS["unbox"] += 1
    return text


def disposes(text):
    def sub(m):
        p = None
        for p in re.finditer(r"object " + m[2] + r" = &(\w+);", text[:m.start()]): pass
        if not p: return m[0]
        HITS["dispose"] += 1
        return f"({p[1]} as System.IDisposable)?.Dispose();"
    text = re.sub(r"object \w+ = (sub_\w+)\(&(\w+)\);", sub, text)
    return text


def apply(text):
    if "sub_18026f510" in text: text = interface_calls(text)
    if "0x40)[0]" in text: text = boxed(text)
    if re.search(r"= sub_\w+\(&\w+\);", text): text = disposes(text)
    return text
