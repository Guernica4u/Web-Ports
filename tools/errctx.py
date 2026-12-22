"""errctx.py <regex> [count] [context] - show recovered-code context for matching compile errors."""
import re,sys,random
rx=re.compile(sys.argv[1]); n=int(sys.argv[2]) if len(sys.argv)>2 else 3; c=int(sys.argv[3]) if len(sys.argv)>3 else 5
src=sys.argv[4] if len(sys.argv)>4 else 'work/ported_raw'
L=[l for l in open('work/report/errors.txt',encoding='utf-8') if rx.search(l)]
random.seed(4); seen=set()
print(f'### {sys.argv[1]}: {len(L)}')
for l in random.sample(L,len(L)):
    m=re.match(r'[\\/]*(.*?)\((\d+),(\d+)\): (.*)',l)
    if not m or m[1] in seen: continue
    seen.add(m[1])
    t=open(f'{src}/{m[1]}',encoding='utf-8-sig').read().split('\n'); k=int(m[2])-1
    print(f'-- {m[1]}:{m[2]} {m[4][:130]}')
    for j in range(max(0,k-c),min(len(t),k+c+1)): print('   '+('>' if j==k else ' ')+t[j].strip()[:170])
    n-=1
    if n==0: break
