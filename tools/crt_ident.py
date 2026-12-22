"""Identify CRT math leaf functions in GameAssembly.dll by calling them (DLL mapped without running its init) and comparing results."""
import ctypes as C, math, os, sys
k=C.WinDLL('kernel32',use_last_error=True); k.LoadLibraryExW.restype=C.c_void_p; k.LoadLibraryExW.argtypes=[C.c_wchar_p,C.c_void_p,C.c_uint]
h=k.LoadLibraryExW(os.environ.get('MEGABONK_DIR',r'C:\Program Files (x86)\Steam\steamapps\common\Megabonk')+r'\GameAssembly.dll',None,1)
a=int(sys.argv[1],16); x,y=0.73,1.9
def close(r,v): return abs(r-v)<1e-4*max(1,abs(v))
F={n:getattr(math,n) for n in 'sin cos tan asin acos atan sinh cosh tanh exp log log10 log2 sqrt floor ceil cbrt fabs'.split()}; F['round']=round; F['trunc']=math.trunc
G={'pow':math.pow,'atan2':math.atan2,'fmod':math.fmod}
for T,t in((C.c_float,'f'),(C.c_double,'')):
    f=C.CFUNCTYPE(T,T)(h+a)
    try: v=[f(q) for q in (x,0.31,0.62)]
    except OSError: v=None
    if v:
        for n,g in F.items():
            try:
                w=[g(q) for q in (x,0.31)]
                if all(close(p,q) for p,q in zip(v,w)): 
                    try: ok=close(v[2],g(0.62))
                    except ValueError: ok=True
                    if ok: print(hex(a),n+t)
            except ValueError: pass
    f=C.CFUNCTYPE(T,T,T)(h+a)
    try: v=[f(x,y),f(5.3,1.7)]
    except OSError: continue
    for n,g in G.items():
        if close(v[0],g(x,y)) and close(v[1],g(5.3,1.7)): print(hex(a),n+t)
