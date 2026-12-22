"""stdin: output of show.py/stubbed.py -> stdout: the same without compiled null-check scaffolding (for reading only)."""
import re, sys
t = sys.stdin.read()
t = '\n'.join(l.strip() for l in t.split('\n'))
for _ in range(6):
    t = re.sub(r'if \([^\n]* != null\)\ngoto (L_\w+);\n\}\n(?:[^\n]*\n){0,3}?\1:\n', '', t)             # if (x != null) goto L; slow path; L:
    t = re.sub(r'if \(([^\n]*) == null\)\n(?:(?:var |object |[\w.<>\[\]]+ )?\w+ = [^\n;]*;\n){0,6}\}\nelse\n', '{\n', t)  # if (x == null) dead = x; else
    t = re.sub(r'if \(([^\n]*) == null\)\n(?:(?:var |object |[\w.<>\[\]]+ )?\w+ = [^\n;]*;\n){0,6}\}\nelse if', 'if', t)
    t = re.sub(r'if \(([^\n]*) == null\)\n(?:(?:var |object |[\w.<>\[\]]+ )?\w+ = [^\n;]*;\n){0,6}(?:break;\n)?\}\n', '', t)
    t = re.sub(r'if \(\w+ == null\)\nthrow new InvalidCastException\(\);\n\}\n', '', t)
    t = re.sub(r'goto (L_\w+);\n\1:\n', '', t)
t = re.sub(r'\n(?:unsafe|;|;?\{\}|long num\d+ = 0;|object obj\d+ = null;)(?=\n)', '', t)
labels = set(re.findall(r'goto (L_\w+)', t)); t = re.sub(r'(?m)^(L_\w+):\n', lambda m: m[0] if m[1] in labels else '', t)
t = re.sub(r'\bunchecked\(\((?:byte|sbyte|uint)\)\((\w+)\)\)', r'\1', t); t = re.sub(r'\(object\)\((\w+)\)', r'\1', t)
t = re.sub(r'Raw\.L\((\w+)\)\._size', r'\1.Count', t); t = re.sub(r'(?:\}\n){2,}', lambda m: '}' * (len(m[0]) // 2) + '\n', t)
t = re.sub(r'(\w+) = (true|1);\n\}\nelse\n', r'\1 = \2; } else\n', t)
t = re.sub(r'===== \d+\n', '', t)
def dead(part):                                          # locals that nothing reads
    for _ in range(8):
        L = part.split('\n'); words = {}
        for w in re.findall(r'[A-Za-z_]\w*', part): words[w] = words.get(w, 0) + 1
        keep = [l for l in L if not ((m := re.match(r'(?:const )?[\w.<>\[\], ]+? (\w+)(?: = (.*))?;$', l)) and words.get(m[1], 0) == 1 and not l.startswith(('return', 'goto', 'throw')) and not re.search(r'\w\(', m[2] or ''))]
        if len(keep) == len(L): break
        part = '\n'.join(keep)
    part = re.sub(r'(?m)^(?:if \(Raw\.ElemClass.*|throw new InvalidCastException\(\);|throw new System.ArrayTypeMismatchException\(\);)\n', '', part)
    part = re.sub(r'if \((\w+) == null\)\n\}\n', '', part); return re.sub(r'(?:\}+\n){2,}', '}}\n', part)
seen = set(); out = []
for part in re.split(r'(?m)^(?=#### )', t):
    head, _, body = part.partition('\n')
    if body in seen: out.append(head + '   (same dump as above)\n'); continue
    seen.add(body); out.append(dead(part))
print(''.join(out))
