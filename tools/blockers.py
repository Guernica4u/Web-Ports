"""Rank what blocks the stubbed methods (only methods with a single kind of problem)."""
import re,collections,sys
c=collections.Counter(); ex={}; tot=0
for l in open('work/report/stubbed.txt',encoding='utf-8'):
    k,_,e=l.rstrip('\n').partition('\t')
    if re.search(r'Rewired|UserDataStore|Steam|Glyph|DebugConsole',k): continue
    tot+=1; ks=set()
    for x in e.split(' ;; '):
        d=[re.sub(r'(obj|num|text|real|flag|list|vector\d|type)\d+',r'\1N',y) for y in re.findall(r"'([^']*)'",x)]
        ks.add((x.split() or [''])[0]+' '+' | '.join(d[:3])[:90])
    if len(ks)==1: s=ks.pop(); c[s]+=1; ex.setdefault(s,[]).append(k)
n=int(sys.argv[1]) if len(sys.argv)>1 else 30
print('game stubs',tot,'single-cause',sum(c.values()))
for s,m in c.most_common(n): print(m,s,'  e.g.',ex[s][0][-70:])
