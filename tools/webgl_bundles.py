"""Retarget the shipped Addressables bundles (text tables only) from Windows to WebGL.
   python tools/webgl_bundles.py <src aa dir> <dst aa dir>
Only the platform id changes; blocks are stored uncompressed. Catalog checksums are cleared because the bytes differ."""
import sys, os, struct, glob, re, base64, json, collections
def lz4(src, size):
    out = bytearray(); i = 0
    while i < len(src):
        t = src[i]; i += 1; n = t >> 4
        if n == 15:
            while True:
                b = src[i]; i += 1; n += b
                if b != 255: break
        out += src[i:i+n]; i += n
        if i >= len(src): break
        off = src[i] | src[i+1] << 8; i += 2; m = (t & 15)
        if m == 15:
            while True:
                b = src[i]; i += 1; m += b
                if b != 255: break
        m += 4; p = len(out) - off
        if off >= m: out += out[p:p+m]
        else:
            chunk = bytes(out[p:]); out += (chunk * (m // off + 1))[:m]
    assert len(out) == size, (len(out), size); return bytes(out)
def cstr(b, p): e = b.index(0, p); return b[p:e], e + 1
def unpack(raw, flags, size):
    k = flags & 63
    if k == 0: return raw
    if k in (2, 3): return lz4(raw, size)
    import lzma
    pr, dic = raw[0], struct.unpack('<I', raw[1:5])[0]
    f = [{'id': lzma.FILTER_LZMA1, 'dict_size': dic, 'lc': pr % 9, 'lp': pr // 9 % 5, 'pb': pr // 45}]
    return lzma.LZMADecompressor(lzma.FORMAT_RAW, filters=f).decompress(raw[5:], size)
def convert(path):
    b = open(path, 'rb').read(); _, p = cstr(b, 0); ver = struct.unpack('>I', b[p:p+4])[0]; p += 4
    a, p = cstr(b, p); u, p = cstr(b, p); _, ci, ui, fl = struct.unpack('>qIII', b[p:p+20]); p += 20
    if ver >= 7: p = (p + 15) & ~15
    assert not fl & 0x80, 'block info at end'
    info = unpack(b[p:p+ci], fl, ui); p += ci
    if fl & 0x200: p = (p + 15) & ~15
    q = 16; n = struct.unpack('>I', info[q:q+4])[0]; q += 4; data = bytearray()
    for _ in range(n):
        us, cs, bf = struct.unpack('>IIH', info[q:q+10]); q += 10; data += unpack(b[p:p+cs], bf, us); p += cs
    nodes = info[q:]; cnt = struct.unpack('>I', nodes[:4])[0]; r = 4; found = []
    for _ in range(cnt):
        off, size, f = struct.unpack('>qqI', nodes[r:r+20]); r += 20; name, r = cstr(nodes, r)
        if not f & 4: continue                                  # not a serialized file
        sv = struct.unpack('>I', data[off+8:off+12])[0]; assert sv >= 22, sv
        assert data[off+16] == 0, 'big endian'
        _, t = cstr(data, off + 48); found.append(struct.unpack('<i', data[t:t+4])[0]); data[t:t+4] = struct.pack('<i', 20)
    size, blocks, done = len(data), b'', 0
    while done < size: k = min(size - done, 0x20000); blocks += struct.pack('>IIH', k, k, 0); done += k
    ni = info[:16] + struct.pack('>I', len(blocks) // 10) + blocks + nodes
    head = b'UnityFS\0' + struct.pack('>I', ver) + a + b'\0' + u + b'\0'
    hs = len(head) + 20; pad = lambda x: (-x) % 16
    body = b'\0' * (pad(hs) if ver >= 7 else 0) + ni
    if fl & 0x200: body += b'\0' * pad(hs + len(body))
    total = hs + len(body) + size
    return head + struct.pack('>qIII', total, len(ni), len(ni), fl & ~63) + body + bytes(data), found, u.decode()
src, dst = sys.argv[1:3]
for f in sorted(glob.glob(src + '/StandaloneWindows64/*.bundle')):
    out, found, u = convert(f); o = os.path.join(dst, 'StandaloneWindows64', os.path.basename(f))
    os.makedirs(os.path.dirname(o), exist_ok=True); open(o, 'wb').write(out); print(os.path.basename(f)[:60], u, found, '->', len(out))
c = json.load(open(src + '/catalog.json', encoding='utf-8')); x = base64.b64decode(c['m_ExtraDataString']).decode('latin1')
x, n = re.subn(r'(?<="\0:\0)((?:[0-9]\0)+)', lambda m: ('0\0' + ' \0' * (len(m[1]) // 2 - 1)) if x[m.start()-12:m.start()].endswith('C\0r\0c\0"\0:\0') else m[1], x)
c['m_ExtraDataString'] = base64.b64encode(x.encode('latin1')).decode(); json.dump(c, open(dst + '/catalog.json', 'w', encoding='utf-8'), separators=(',', ':'))
print('checksums cleared:', len(re.findall('C\0r\0c\0"\0:\x000\0(?: \0)*,', x)), 'of', len(glob.glob(src + '/StandaloneWindows64/*.bundle')))
