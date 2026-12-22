// dllfix <in.dll> <out.dll>: turn a hollow AssetRipper DLL into a linkable no-op library.
// Native imports become managed bodies returning default; the image is marked as a DLL.
using Mono.Cecil;
using Mono.Cecil.Cil;
var m = ModuleDefinition.ReadModule(args[0], new ReaderParameters { InMemory = true });
int n = 0, fields = 0;
IEnumerable<TypeDefinition> All(IEnumerable<TypeDefinition> ts) => ts.SelectMany(t => new[] { t }.Concat(All(t.NestedTypes)));
foreach (var t in All(m.Types))
    foreach (var x in t.Methods)
    {
        bool native = x.IsPInvokeImpl || (x.ImplAttributes & (MethodImplAttributes.InternalCall | MethodImplAttributes.Native)) != 0;
        bool delegateLike = t.BaseType?.FullName is "System.MulticastDelegate";
        if (delegateLike || x.IsAbstract || (!native && x.HasBody)) continue;
        x.PInvokeInfo = null; x.IsPInvokeImpl = false; /* order matters: the PInvokeInfo setter sets the flag */ x.ImplAttributes = MethodImplAttributes.IL;
        x.Body = new MethodBody(x) { InitLocals = true };
        var il = x.Body.GetILProcessor();
        foreach (var p in x.Parameters.Where(p => p.IsOut && p.ParameterType is ByReferenceType))
        { il.Emit(OpCodes.Ldarg, p); il.Emit(OpCodes.Initobj, ((ByReferenceType)p.ParameterType).ElementType); }
        if (x.ReturnType.FullName != "System.Void") { var v = new VariableDefinition(x.ReturnType); x.Body.Variables.Add(v); il.Emit(OpCodes.Ldloc, v); }
        il.Emit(OpCodes.Ret); n++;
    }
m.ModuleReferences.Clear();
m.Kind = ModuleKind.Dll; m.EntryPoint = null;
m.Write(args[1]);
Console.WriteLine($"{Path.GetFileName(args[0])}: {n} native methods made no-op");
var bad = All(ModuleDefinition.ReadModule(args[1], new ReaderParameters { InMemory = true }).Types).SelectMany(t => t.Methods.Where(x => t.BaseType?.FullName != "System.MulticastDelegate" && !x.IsAbstract && (x.IsPInvokeImpl || !x.HasBody || x.Body.Instructions.Count == 0))).ToList();
if (bad.Count > 0) { Console.WriteLine($"STILL WITHOUT A BODY: {bad.Count}, e.g. {bad[0].FullName}"); return 1; }
return 0;
