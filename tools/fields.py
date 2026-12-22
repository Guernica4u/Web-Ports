"""python tools/fields.py <class regex>... : field and method declarations of classes in work/ported_next."""
import re,sys,glob,os
for f in glob.glob('work/ported_next/**/*.cs',recursive=True):
    n=os.path.basename(f)[:-3]
    if not any(re.fullmatch(p,n) for p in sys.argv[1:]): continue
    t=open(f,encoding='utf-8',errors='replace').read(); print('=====',n, f); depth=0
    for l in t.split('\n'):
        s=l.strip()
        s=re.sub(r'^(\[[^\]]*\]\s*)+','',s)
        if depth<=2 and s and not s.startswith(('//','using','{','}')): print(('  '*depth)+re.sub(r'\b(public|private|internal|global::)\s*','',s)[:170])
        depth+=l.count('{')-l.count('}')
