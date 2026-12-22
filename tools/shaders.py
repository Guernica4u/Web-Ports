"""shaders.py: replace AssetRipper's one-pass dummy shaders in src/Megabonk.
Post-processing, TextMeshPro and ProBuilder: the original sources, from the Unity packages in tools/pkgbuild.
The game's own: src/overrides/Shaders/<same file name> holds the SubShaders; name and properties come from the dummy.
Run it again after any change; it always starts from work/backup/Shader."""
import re, glob, os, re, shutil
A = 'src/Megabonk/Assets'; S = A + '/Shader'; B = 'work/backup/Shader'; PC = 'tools/pkgbuild/Library/PackageCache/'
if not os.path.isdir(B):
    shutil.copytree(S, B); shutil.copytree(A + '/Resources/shaders', B + '/Resources')
rd = lambda p: open(p, encoding='utf-8-sig', errors='replace').read()
def wr(p, s): os.makedirs(os.path.dirname(p), exist_ok=True); open(p, 'w', encoding='utf-8', newline='\n').write(s)
name = lambda s: re.search(r'Shader\s+"([^"]+)"', s)[1]
# AssetRipper writes colours as Vector; a Vector gets no gamma conversion, so every colour would come out too bright
Y = 'work/rip-yaml/Megabonk/ExportedProject/Assets'
def colours(base):  # the properties that really are colours, from the export with the full shader data
    f = [x for x in glob.glob(Y + '/**/*.asset', recursive=True) if os.path.basename(x) == base[:-7] + '.asset']
    return set(re.findall(r'- m_Name: (\w+)\n(?:        m_(?:Description|Attributes|Flags).*\n|        - .*\n)*?        m_Type: 0\n', rd(f[0]))) if f else set()
def props(s, base):
    b = s[:re.search(r'\n\t//DummyShaderTextExporter|\n\tSubShader', s).start()]; c = colours(base)
    return re.sub(r'^(\s*(?:\[[^\]]*\]\s*)*(\w+)\s*\("[^"]*",\s*)Vector', lambda m: m[1] + ('Color' if m[2] in c else 'Vector'), b, flags=re.M)
O = 'src/overrides/Shaders/'
def ours(base):  # our SubShaders for this shader, or None
    if base.startswith('MK_Toon'):
        t = rd(O + 'MKToon.sub').replace('//@OUTLINE', rd(O + 'MKToonOutline.sub').strip() if 'Outline' in base else '')
        return t.replace('//@DEFINES', '#define MK_VERTEX_COLOR' if 'Particles' in base else '')
    return rd(O + base).replace('//@TERRAINOUTLINE', rd(O + 'TerrainOutline.sub').strip()) if os.path.isfile(O + base) else None

src = {}
pp = glob.glob(PC + 'com.unity.postprocessing*')[0] + '/PostProcessing/Shaders'
for f in glob.glob(pp + '/**/*', recursive=True):
    if f.endswith(('.hlsl', '.h', '.cginc')):
        wr(S + '/PostFX/' + os.path.relpath(f, pp).replace('\\', '/'), rd(f).replace('Packages/com.unity.postprocessing/PostProcessing/Shaders/', 'Assets/Shader/PostFX/'))
    elif f.endswith('.shader'):
        # shaders move to Assets/Shader, so includes relative to their package folder need the full path
        rel = os.path.relpath(os.path.dirname(f), pp).replace('\\', '/')
        t = re.sub(r'#include "(?!Assets/|Packages/|Unity)([^"]+)"', lambda m: '#include "Assets/Shader/PostFX/' + ('' if rel == '.' else rel + '/') + m.group(1) + '"', rd(f))
        src[name(t)] = t.replace('Packages/com.unity.postprocessing/PostProcessing/Shaders/', 'Assets/Shader/PostFX/')
for f in glob.glob(PC + 'com.unity.probuilder*/Content/Shader/*.shader'): src[name(rd(f))] = rd(f)
for f in glob.glob(PC + 'com.unity.probuilder*/Content/Shader/*.cginc'): wr(S + '/' + os.path.basename(f), rd(f))
for d in glob.glob('work/tmpess/*/pathname'):
    p = open(d).readline().strip(); a = os.path.dirname(d) + '/asset'
    if '/Shaders/' not in p or not os.path.isfile(a): continue
    if p.endswith(('.cginc', '.hlsl')): wr(S + '/' + os.path.basename(p), rd(a))
    elif p.endswith('.shader'): src[name(rd(a))] = rd(a)

for f in glob.glob(O + '*.cginc'): wr(S + '/' + os.path.basename(f), rd(f))
done = {'package': 0, 'ours': 0}; left = []
for f in sorted(glob.glob(B + '/**/*.shader', recursive=True)):
    f = f.replace('\\', '/'); base = os.path.basename(f); t = rd(f); n = name(t)
    out = A + '/Resources/shaders/' + base if '/Resources/' in f else S + '/' + base
    o = ours(base)
    if o: body, k = props(t, base) + '\n' + o.rstrip() + '\n}\n', 'ours'
    elif n in src: body, k = src[n], 'package'
    else: body, k = t, None; left.append(base)
    if k: done[k] += 1
    if rd(out) != body: wr(out, body)
print(done, 'still dummies:', len(left)); print('\n'.join('  ' + x for x in left))
