"""Install the ported scripts, real package DLLs and hand-written overrides into src/Megabonk.
Existing .meta files (and so every scene/prefab reference) are kept. Originals: work/backup, work/rip.
    python tools/apply.py
"""
import os, shutil, struct, filecmp
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); os.chdir(R)
A = 'src/Megabonk/Assets'
def put(s, d):
    os.makedirs(os.path.dirname(d), exist_ok=True)
    if not (os.path.exists(d) and filecmp.cmp(s, d, shallow=False)): shutil.copyfile(s, d); return 1
    return 0
n = 0
want = set()
for r, _, fs in os.walk('work/ported'):
    for f in fs:
        if f.endswith('.cs'):
            rel = os.path.relpath(os.path.join(r, f), 'work/ported'); want.add(os.path.normcase(rel))
            n += put(os.path.join(r, f), f'{A}/Scripts/Assembly-CSharp/{rel}')
print('scripts changed', n)
# scripts from an earlier apply that no longer exist in the port (never touches files that shipped in the export)
for r, _, fs in os.walk(f'{A}/Scripts/Assembly-CSharp'):
    for f in fs:
        rel = os.path.relpath(os.path.join(r, f), f'{A}/Scripts/Assembly-CSharp')
        if f.endswith('.cs') and os.path.normcase(rel) not in want and not os.path.exists(f'work/backup/Assembly-CSharp/{rel}'):
            print('stale, removing', rel); os.remove(os.path.join(r, f))
n = 0
skip = {'Unity.VisualScripting.Flow.dll', 'Unity.VisualScripting.State.dll'}
for f in os.listdir('work/refs'):
    if not f.endswith('.dll') or f in skip: continue
    b = bytearray(open(f'work/refs/{f}', 'rb').read())
    pe = struct.unpack_from('<I', b, 0x3c)[0]; ch = struct.unpack_from('<H', b, pe + 22)[0]
    # AssetRipper leaves IMAGE_FILE_DLL unset; UnityLinker then looks for an entry point and crashes
    struct.pack_into('<H', b, pe + 22, ch | 0x2000)
    d = f'{A}/Plugins/{f}'
    if not os.path.exists(d) or open(d, 'rb').read() != bytes(b): open(d, 'wb').write(b); n += 1
print('plugins changed', n)
n = 0
if os.path.isdir('src/overrides/Assets'):
    for r, _, fs in os.walk('src/overrides/Assets'):
        for f in fs: n += put(os.path.join(r, f), os.path.join(A, os.path.relpath(os.path.join(r, f), 'src/overrides/Assets')))
print('override assets changed', n)
