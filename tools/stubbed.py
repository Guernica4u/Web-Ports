"""stubbed.py <class regex>... : readable recovered bodies of every still-stubbed member of the matching classes."""
import re, subprocess, sys
rows = [l.split('\t')[0] for l in open('work/report/stubbed.txt', encoding='utf-8')]
for rx in sys.argv[1:]:
    for r in rows:
        ctor = '..' in r; h = r.split('(')[0]
        cls, name = (h.split('..')[0], h.split('..')[1]) if ctor else h.rsplit('.', 1)
        if '__c' in cls or '_d__' in cls: cls2 = cls
        c = cls.split('.')[-1]
        if not re.fullmatch(rx, c): continue
        n = (r' (static )?%s\(' % re.escape(c)) if ctor else (r' %s\(' % re.escape(name.replace('get_', '').replace('set_', '')))
        out = subprocess.run([sys.executable, 'tools/show.py', c, n, '400'], capture_output=True, text=True, encoding='utf-8').stdout
        print('#### ' + r); print('\n'.join(l[:170] for l in out.split('\n') if not re.match(r'\s*(unsafe|\}|\}?\s*|L_\w+:|goto L_\w+;|;|throw;)$', l) or re.match(r'\s*(L_|goto|\})', l)))
