"""show.py <File-or-class> <method-regex> [maxlines]: recovered body with decompiler noise removed, for hand-porting."""
import re,sys,glob,os
sys.stdout.reconfigure(encoding='utf-8')
cls,rx=sys.argv[1],re.compile(sys.argv[2]); mx=int(sys.argv[3]) if len(sys.argv)>3 else 400
fs=glob.glob(f'work/ported_raw/**/{cls}.cs',recursive=True)
if not fs: sys.exit('no file '+cls)
t=open(fs[0],encoding='utf-8').read()
for p in re.split(r'\n\s*// RVA:',t)[1:]:
    head=next((l for l in p.split('\n')[1:] if '(' in l),'')
    if not rx.search(head): continue
    b='\n'.join(p.split('\n')[1:])
    b=b.replace('global::WebPort.Raw.','Raw.').replace('RuntimeHelpers.RunClassConstructor','RCC')
    b=re.sub(r'(?m)^\s*RCC\(.*\n','',b)
    b=re.sub(r'\(\(byte\*\)__addr\(([\w.]+)\) \+ 0x([0-9a-f]+)\)\[0\]',r'\1@\2',b)
    b=re.sub(r'\(\(\w+\*\)\(\(byte\*\)__addr\(([\w.]+)\) \+ 0x([0-9a-f]+)\)\)\[0\]',r'\1@\2',b)
    for _ in range(8): b=re.sub(r'unchecked\(\((?:int|uint|long|ushort|byte)\)\((\w+|[\w.]+)\)\)',r'\1',b)
    b=re.sub(r'if \([^\n]* == null\)\s*\{\s*(?:\w[\w<>.\[\]]* \w+ = [^\n]*;\s*)?(?:throw new NullReferenceException\(\);|goto L_\w+;)\s*\}\n','',b)
    b=re.sub(r'(?m)^\s*(?:throw new (?:NullReference|IndexOutOfRange)Exception\(\);|L_\w+:\s*;?)\s*$(?=\n\s*(?:L_\w+:|\}))','',b)
    b=re.sub(r'(?m)^\s*float (real\d+) = (vector\d+)\.([xyz]);\n',lambda m:m[0] if len(re.findall(r'\b'+m[1]+r'\b',b))>1 else '',b)
    b=re.sub(r'new Vector3 \{ x = ([^,}]*), y = ([^,}]*), z = ([^}]*) \}',r'V3(\1, \2, \3)',b)
    out=[l for l in b.split('\n') if l.strip() not in('{','')]
    ind=[len(l)-len(l.lstrip()) for l in out]
    out=[' '*((i-4)//4)+l.strip() for i,l in zip(ind,out)]
    print('=====',len(out)); print('\n'.join(o[:230] for o in out[:mx]))
