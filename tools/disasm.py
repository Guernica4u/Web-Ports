"""disasm.py <Class> <method-regex>: native x64 of a method, float constants resolved. For values the lifter lost."""
import re,sys,glob,os,struct
from iced_x86 import *
import pefile
dll=os.environ.get('MEGABONK_DIR','C:/Program Files (x86)/Steam/steamapps/common/Megabonk')+'/GameAssembly.dll'
pe=pefile.PE(dll,fast_load=True); base=pe.OPTIONAL_HEADER.ImageBase
cls,rx=sys.argv[1],re.compile(sys.argv[2])
fs=glob.glob(f'work/decompiled2/Assembly-CSharp/**/{cls}.cs',recursive=True)
L=open(fs[0],encoding='utf-8').read().split('\n')
def data(va,n): return pe.get_data(va-base,n)
allva=sorted({int(m[1],16) for l in L for m in [re.search(r'VA: 0x(18[0-9A-F]+)',l)] if m})
fmt=Formatter(FormatterSyntax.INTEL)
for i,l in enumerate(L):
    m=re.search(r' VA: 0x(18[0-9A-F]+)',l)
    if not m or not rx.search(L[i+1]): continue
    va=int(m[1],16); print('=====',L[i+1].strip())
    end=min([v for v in allva if v>va]+[va+0x4000])
    for ins in Decoder(64,data(va,end-va),ip=va):
        s=fmt.format(ins); c=''
        if ins.is_ip_rel_memory_operand and ins.mnemonic!=Mnemonic.CMP:
            a=ins.ip_rel_memory_address
            try: b=data(a,16); c='  ; %x f=%g %g %g %g'%((a,)+struct.unpack('4f',b))
            except Exception: pass
        if ins.mnemonic==Mnemonic.INT3: break
        print('%x %s%s'%(ins.ip&0xffffff,s,c))
