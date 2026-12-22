"""shaderdis.py <name part> [max variants per stage] [--full]: the game's real compiled shader, from the YAML export
(work/rip-yaml): pass names, tags, render state, keywords, constant layout, D3D11 disassembly."""
import sys, glob, os, re, struct, ctypes, yaml, lz4.block
D = 'work/rip-yaml/Megabonk/ExportedProject/Assets'
part = sys.argv[1]; nmax = int(sys.argv[2]) if len(sys.argv) > 2 else 1; only = {int(a) for a in sys.argv[3:] if a.isdigit()}  # further arguments: just these variant numbers
dll = ctypes.WinDLL('d3dcompiler_47')
def dis(b):
    i = b.find(b'DXBC')
    if i < 0: return '(no code)'
    n = struct.unpack_from('<I', b, i + 24)[0]; c = b[i:i + n]; blob = ctypes.c_void_p()
    if dll.D3DDisassemble(c, len(c), 0, None, ctypes.byref(blob)): return '(cannot disassemble)'
    vt = ctypes.cast(ctypes.cast(blob, ctypes.POINTER(ctypes.c_void_p))[0], ctypes.POINTER(ctypes.c_void_p))
    p = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.c_void_p)(vt[3])(blob); s = ctypes.string_at(p).decode()
    return '\n'.join(l for l in s.splitlines() if not l.startswith('//') or re.match(r'// (SV_|TEXCOORD|POSITION|NORMAL|COLOR|TANGENT)', l))
u32 = lambda h: [struct.unpack_from('<i', bytes.fromhex(h), i)[0] for i in range(0, len(h) // 2, 4)] if h else []
def flat(x):
    if isinstance(x, dict): return x.get('val') if set(x) == {'val', 'name'} else {k: flat(v) for k, v in x.items()}
    return x
for f in [f for f in glob.glob(D + '/**/*.asset', recursive=True) if part.lower() in os.path.basename(f).lower() and 'hader' in f]:
    y = yaml.load(re.sub(r'(m_KeywordIndices|compressedBlob|offsets|compressedLengths|decompressedLengths): ([0-9a-f]+)$', r'\1: "\2"', '\n'.join(open(f, encoding='utf-8').read().split('\n')[3:]), flags=re.M), yaml.CSafeLoader)['Shader']
    pf = y['m_ParsedForm']; print('#####', y['m_Name'], '| fallback', pf.get('m_FallbackName'))
    raw = bytes.fromhex(str(y['compressedBlob'])); seg = []
    fl = lambda k: sum((u32(x) if isinstance(x, str) else [x] if isinstance(x, int) else x for x in (y[k] if isinstance(y[k], list) else [y[k]])), [])
    for o, c, d in zip(fl('offsets'), fl('compressedLengths'), fl('decompressedLengths')):
        seg.append(raw[o:o + c] if c == d else lz4.block.decompress(raw[o:o + c], uncompressed_size=d))
    n = struct.unpack_from('<i', seg[0])[0]; ent = [struct.unpack_from('<iii', seg[0], 4 + 12 * i) for i in range(n)]
    kw = pf.get('m_KeywordNames') or []
    for si, ss in enumerate(pf['m_SubShaders']):
        print('== SubShader', si, 'LOD', ss['m_LOD'], ss['m_Tags'].get('tags', ss['m_Tags']))
        for p in ss['m_Passes']:
            s = p['m_State']; st = flat(s); names = {v: k for k, v in (p['m_NameIndices'] or {}).items()}
            if p.get('m_UseName'): print('-- UsePass', p['m_UseName']); continue
            print('\n-- Pass', st['m_Name'], '| tags', st['m_Tags'].get('tags'), '| blend', {k: v for k, v in st['rtBlend0'].items()})
            print('   ', {k: v for k, v in st.items() if k in ('zTest', 'zWrite', 'culling', 'offsetFactor', 'offsetUnits', 'alphaToMask', 'stencilOp', 'stencilRef', 'fogMode', 'lighting', 'zClip')})
            for stage in ('progVertex', 'progFragment'):
                pr = p[stage]
                def nm(x):
                    if isinstance(x, dict): return {k: (names.get(v, v) if k == 'm_NameIndex' else nm(v)) for k, v in x.items()}
                    return [nm(v) for v in x] if isinstance(x, list) else x
                cp = nm(pr['m_CommonParameters'])
                for cb in cp['m_ConstantBuffers']:
                    print('  cb', cb['m_NameIndex'], {v['m_Index'] // 16 if v['m_Index'] % 16 == 0 else f"{v['m_Index']//16}.{'xyzw'[v['m_Index']%16//4]}": v['m_NameIndex'] for k in ('m_VectorParams', 'm_MatrixParams') for v in cb.get(k) or []})
                print('  bind', [(c['m_NameIndex'], c['m_Index']) for c in cp['m_ConstantBufferBindings']], 'tex', [(c['m_NameIndex'], c['m_Index'], c.get('m_SamplerIndex')) for c in cp['m_TextureParams']], 'buf', [(c['m_NameIndex'], c['m_Index']) for c in cp['m_BufferParams']])
                k = 0
                for g in pr['m_PlayerSubPrograms'] or []:
                    for v in g or []:
                        ks = [kw[i] for i in struct.unpack(f'<{len(str(v["m_KeywordIndices"] or ""))//4}H', bytes.fromhex(str(v['m_KeywordIndices'] or '')))]
                        print(f'  >> {stage} variant {v["m_BlobIndex"]} {ks}')
                        if v['m_BlobIndex'] in only or (not only and k < nmax):
                            o, l, sg = ent[v['m_BlobIndex']]; print(dis(seg[sg][o:o + l]))
                        k += 1
