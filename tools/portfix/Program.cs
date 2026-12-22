// portfix <srcDir> <outDir> <reportDir> [--no-stub] ref-dirs...
// Makes il2csharp output compile under Unity's C# 9: semantic renames first, then any member
// that still has errors gets a logging stub. Every stubbed member is listed in the report.
using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

var pos = args.Where(a => !a.StartsWith("--")).ToArray();
bool stub = !args.Contains("--no-stub");
string src = Path.GetFullPath(pos[0]), dst = pos[1], rep = pos[2];
Directory.CreateDirectory(rep);
var parse = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: new[] { "UNITY_WEBGL", "UNITY_2023_2_OR_NEWER", "ENABLE_IL2CPP" });
var refs = pos.Skip(3).SelectMany(d => Directory.GetFiles(d, "*.dll")).GroupBy(Path.GetFileName).Select(g => (MetadataReference)MetadataReference.CreateFromFile(g.First())).ToList();
var trees = Directory.GetFiles(src, "*.cs", SearchOption.AllDirectories).AsParallel()
    .Where(f => !f.EndsWith("EmbeddedAttribute.cs") && !f.EndsWith("NullableAttribute.cs") && !f.EndsWith("NullableContextAttribute.cs"))
    .Select(f => CSharpSyntaxTree.ParseText(Pre.Text(File.ReadAllText(f)), parse, f, Encoding.UTF8))
    .Select(t => CSharpSyntaxTree.ParseText(Pre.Syntax(t.GetRoot()).ToFullString(), parse, t.FilePath, Encoding.UTF8)).ToList();
foreach (var f in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "../../../../../src/overrides/WebPort"), "*.cs"))
    trees.Add(CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse, Path.Combine(src, "WebPort", Path.GetFileName(f)), Encoding.UTF8));
var opt = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, concurrentBuild: true)
    .WithSpecificDiagnosticOptions(new Dictionary<string, ReportDiagnostic> { ["CS1701"] = ReportDiagnostic.Suppress });
var comp = CSharpCompilation.Create("Assembly-CSharp", trees, refs, opt);

List<Diagnostic> Errors(CSharpCompilation c) => c.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
void Hist(string title, List<Diagnostic> e, int n = 25)
{
    Console.WriteLine($"{title}: {e.Count} errors, {e.Select(x => x.Location.SourceTree?.FilePath).Distinct().Count()} files, {e.Select(Member).Where(m => m != null).Distinct().Count()} members");
    foreach (var g in e.GroupBy(x => x.Id).OrderByDescending(g => g.Count()).Take(n)) Console.WriteLine($"  {g.Count(),6} {g.Key} {g.First().GetMessage()[..Math.Min(110, g.First().GetMessage().Length)]}");
}
SyntaxNode Member(Diagnostic d)
{
    if (d.Location.SourceTree == null) return null;
    var n = d.Location.SourceTree.GetRoot().FindNode(d.Location.SourceSpan, getInnermostNodeForTie: true);
    return n.AncestorsAndSelf().FirstOrDefault(a => a is AccessorDeclarationSyntax || (a is BaseMethodDeclarationSyntax) || (a is PropertyDeclarationSyntax p && p.ExpressionBody != null));
}

// ---- hand-ported methods: src/overrides/Methods/*.cs holds ordinary classes; members replace the recovered ones by signature
string root0 = Path.Combine(AppContext.BaseDirectory, "../../../../..");
var hand = new Dictionary<string, (MemberDeclarationSyntax m, string file)>();
var handUsings = new HashSet<string>();
foreach (var f in Directory.Exists(root0 + "/src/overrides/Methods") ? Directory.GetFiles(root0 + "/src/overrides/Methods", "*.cs") : Array.Empty<string>())
{
    var r = CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse).GetCompilationUnitRoot();
    foreach (var m in r.DescendantNodes().OfType<BaseMethodDeclarationSyntax>()) hand[Rules.Id(m)] = (m, string.Join("\n", r.Usings.Select(u => u.ToString())));
}
var handUsed = new HashSet<string>();
if (hand.Count > 0)
    foreach (var t in comp.SyntaxTrees.ToList())
    {
        var r = t.GetCompilationUnitRoot(); var map = new Dictionary<SyntaxNode, SyntaxNode>(); var us = r.Usings.Select(u => u.ToString()).ToHashSet(); var add = new List<string>();
        foreach (var m in r.DescendantNodes().OfType<BaseMethodDeclarationSyntax>())
            if (hand.TryGetValue(Rules.Id(m), out var h)) { map[m] = h.m.WithLeadingTrivia(m.GetLeadingTrivia()); handUsed.Add(Rules.Id(m)); add.AddRange(h.file.Split('\n').Where(u => u != "" && us.Add(u))); }
        if (map.Count > 0) comp = comp.ReplaceSyntaxTree(t, CSharpSyntaxTree.ParseText(string.Join("\n", add) + "\n" + r.ReplaceNodes(map.Keys, (o, _) => map[o]).ToFullString(), parse, t.FilePath, Encoding.UTF8));
    }
// what has no counterpart is a new helper: keep it as another part of the (partial) class. A public one is probably a typo in the signature.
foreach (var k in hand.Keys.Except(handUsed)) if (hand[k].m.Modifiers.Any(SyntaxKind.PublicKeyword)) Console.WriteLine("HAND-PORT WITH NO MATCHING MEMBER: " + k);
foreach (var f in Directory.Exists(root0 + "/src/overrides/Methods") ? Directory.GetFiles(root0 + "/src/overrides/Methods", "*.cs") : Array.Empty<string>())
{
    var r = CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse).GetCompilationUnitRoot();
    var rest = r.RemoveNodes(r.DescendantNodes().OfType<BaseMethodDeclarationSyntax>().Where(m => handUsed.Contains(Rules.Id(m))), SyntaxRemoveOptions.KeepNoTrivia);
    if (rest.DescendantNodes().OfType<MemberDeclarationSyntax>().Any(m => m is BaseMethodDeclarationSyntax or FieldDeclarationSyntax or PropertyDeclarationSyntax))
        comp = comp.AddSyntaxTrees(CSharpSyntaxTree.ParseText(rest.ToFullString(), parse, Path.Combine(src, "WebPort", "Hand." + Path.GetFileName(f)), Encoding.UTF8));
}
Console.WriteLine($"hand-ported members: {handUsed.Count}");

{
    var res = comp.SyntaxTrees.AsParallel().Select(t => (t, Loops.Run(t.GetRoot()))).ToList();
    foreach (var (o, n) in res) if (n != null) comp = comp.ReplaceSyntaxTree(o, CSharpSyntaxTree.ParseText(n.ToFullString(), parse, o.FilePath, Encoding.UTF8));
    Console.WriteLine($"foreach loops rebuilt: {Loops.Fixed} (of them {Loops.Native} from shared native bodies), left alone: {Loops.Skipped}");
}
// ---- raw field reads: `((T*)((byte*)__addr(obj) + 0x18))[0]` back to `obj.field`, using the offsets on the declarations
{
    var off = new ConcurrentDictionary<string, Dictionary<int, string>>();
    Parallel.ForEach(comp.SyntaxTrees, t =>
    {
        foreach (var ty in t.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var d = new Dictionary<int, string>();
            foreach (var f in ty.Members.OfType<FieldDeclarationSyntax>())
                if (Regex.Match(f.GetTrailingTrivia().ToString(), @"^\s*// 0x([0-9a-f]+)") is { Success: true } mm) d[Convert.ToInt32(mm.Groups[1].Value, 16)] = f.Declaration.Variables[0].Identifier.Text;
            off[Rules.Id(ty)] = d;
        }
    });
    for (int pass = 0; pass < 6; pass++)
    {
        int fixedN = 0;
        var snapshot = comp;
        if (pass == 0) Parallel.ForEach(comp.SyntaxTrees, t => Rules.ReadSlots(t.GetRoot(), snapshot.GetSemanticModel(t)));
        var res = comp.SyntaxTrees.AsParallel().Select(t =>
        {
            var r = t.GetRoot(); var model = snapshot.GetSemanticModel(t); var map = new Dictionary<SyntaxNode, SyntaxNode>();
            foreach (var st in r.DescendantNodes().OfType<ExpressionStatementSyntax>())
                if (Rules.SplitWrite(st, model, off) is { } sw) map[st] = sw;
            foreach (var oc in r.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
                if (oc.ArgumentList != null && Rules.VDelegate(oc.ArgumentList.Arguments, 0, model) is { } vd) map[oc] = SyntaxFactory.ParseExpression($"new {oc.Type}({vd})");
            foreach (var iv in r.DescendantNodes().OfType<InvocationExpressionSyntax>().Reverse())   // innermost first; an outer call waits for the next pass
                if (!iv.DescendantNodes().Any(map.ContainsKey) && Rules4.Native(iv, model) is { } nat) map[iv] = nat;
            foreach (var iv in r.DescendantNodes().OfType<InvocationExpressionSyntax>())
                if (iv.DescendantNodesAndSelf().Any(map.ContainsKey)) continue; else
                if (iv.Parent is ExpressionStatementSyntax es && Regex.IsMatch(iv.Expression.ToString(), @"^sub_1803d83d0") && Rules.VDelegate(iv.ArgumentList.Arguments, 1, model) is { } vd2)
                {
                    var tgt = iv.ArgumentList.Arguments[0].ToString(); map[es] = SyntaxFactory.ParseStatement($"{tgt} = {vd2};");
                    if (iv.Ancestors().OfType<BaseMethodDeclarationSyntax>().FirstOrDefault()?.DescendantNodes().OfType<VariableDeclaratorSyntax>().FirstOrDefault(v => v.Identifier.Text == tgt)?.Initializer?.Value is ObjectCreationExpressionSyntax { ArgumentList.Arguments.Count: 0 } empty) map[empty] = SyntaxFactory.ParseExpression("null");
                }
                else if (!iv.Ancestors().Any(map.ContainsKey) && Rules.VCall(iv, model) is { } vc)
                {
                    if (vc.isVoid && iv.Ancestors().OfType<LocalDeclarationStatementSyntax>().FirstOrDefault() is { } ld && ld.Declaration.Variables[0].Initializer?.Value == iv) map[ld] = SyntaxFactory.ParseStatement(vc.text + ";");
                    else map[iv] = SyntaxFactory.ParseExpression(vc.text);
                    Interlocked.Increment(ref Rules2.VCalls);
                }
            foreach (var lit in r.DescendantNodes().OfType<LiteralExpressionSyntax>())
                if (!lit.Ancestors().Any(map.ContainsKey) && Rules.FloatBits(lit, model) is { } fb) { map[lit.Parent is PrefixUnaryExpressionSyntax pu ? pu : lit] = fb; Interlocked.Increment(ref Rules2.FloatBitsFixed); }
            foreach (var mem in r.DescendantNodes().Where(n => n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax)) Rules3.Member(mem, model, map);
            foreach (var ea in r.DescendantNodes().OfType<ElementAccessExpressionSyntax>())
                if (ea.Ancestors().Any(map.ContainsKey)) continue; else
                if (Rules3.Element(ea, model) is { } el) map[ea] = el; else
                if (ea.Parent is EqualsValueClauseSyntax { Parent.Parent: VariableDeclarationSyntax { Type: var ity } } && ity.ToString() == "int" && Regex.Match(ea.ToString(), @"^\(\(int\*\)\(\(byte\*\)__addr\((.+)\) \+ 0x([048])\)\)\[0\]$") is { Success: true } im0
                    && model.GetTypeInfo(ea.DescendantNodes().OfType<InvocationExpressionSyntax>().First().ArgumentList.Arguments[0].Expression).Type?.ToString() == "UnityEngine.Vector3")
                { map[ity] = SyntaxFactory.ParseTypeName("float"); map[ea] = SyntaxFactory.ParseExpression($"{im0.Groups[1].Value}.{"xyz"[im0.Groups[2].Value[0] / 4 - 12]}"); }   // a lane copied as int bits
                else if (Rules.Deref(ea, model, off) is { } e2 && !ea.Ancestors().Any(map.ContainsKey)) map[ea] = e2;
            // `object x = <typed expression>;` never written again: keep the real type, so its members and raw reads resolve
            foreach (var mem in r.DescendantNodes().Where(n => n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax))
            {
                var decls = mem.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Where(d => d.Declaration.Type.ToString() == "object" && d.Declaration.Variables.Count == 1 && d.Declaration.Variables[0].Initializer != null).ToList();
                if (decls.Count == 0) continue;
                var written = mem.DescendantNodes().OfType<AssignmentExpressionSyntax>().Select(w => w.Left.ToString())
                    .Concat(mem.DescendantNodes().OfType<PrefixUnaryExpressionSyntax>().Where(u => u.IsKind(SyntaxKind.AddressOfExpression)).Select(u => u.Operand.ToString()))
                    .Concat(mem.DescendantNodes().OfType<ArgumentSyntax>().Where(x => !x.RefKindKeyword.IsKind(SyntaxKind.None)).Select(x => x.Expression.ToString())).ToHashSet();
                foreach (var d in decls)
                {
                    var ini = d.Declaration.Variables[0].Initializer.Value;
                    if (written.Contains(d.Declaration.Variables[0].Identifier.Text) || ini is CastExpressionSyntax) continue;
                    var ty = model.GetTypeInfo(ini).Type;
                    if (ty == null || ty.SpecialType is SpecialType.System_Object or SpecialType.System_Void || ty.TypeKind is TypeKind.Error or TypeKind.Pointer or TypeKind.TypeParameter || ty.IsAnonymousType || ty.IsRefLikeType) continue;
                    if (ty is INamedTypeSymbol { IsGenericType: true } gt && gt.TypeArguments.Any(q => q.TypeKind == TypeKind.Error)) continue;
                    map[d.Declaration.Type] = SyntaxFactory.ParseTypeName("var");
                }
            }
            Interlocked.Add(ref fixedN, map.Count);
            return (t, map.Count == 0 ? null : CSharpSyntaxTree.ParseText(r.ReplaceNodes(map.Keys, (o, _) => map[o].WithTriviaFrom(o)).ToFullString(), parse, t.FilePath, Encoding.UTF8));
        }).ToList();
        foreach (var (o, n) in res) if (n != null) comp = comp.ReplaceSyntaxTree(o, n);
        Console.WriteLine($"raw field accesses resolved: {fixedN}, float constants decoded so far: {Rules2.FloatBitsFixed}, virtual calls: {Rules2.VCalls}");
        if (fixedN == 0) break;
    }
}
var errs = Errors(comp);
Hist("initial", errs);

// ---- pass 1: semantic renames of private engine fields to their public property
for (int pass = 0; pass < 8; pass++)
{
    int changed = 0;
    var byTree = errs.Where(e => e.Location.SourceTree != null).GroupBy(e => e.Location.SourceTree).ToList();
    var repl = new ConcurrentDictionary<SyntaxTree, SyntaxTree>();
    Parallel.ForEach(byTree, g =>
    {
        var model = comp.GetSemanticModel(g.Key);
        var root = g.Key.GetRoot();
        var map = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var e in g)
        {
            var node = root.FindNode(e.Location.SourceSpan, getInnermostNodeForTie: true);
            var r = Rules.Fix(e, node, model);
            if (r.old != null) map.TryAdd(r.old, r.neu);
        }
        if (map.Count == 0) return;
        Interlocked.Add(ref changed, map.Count);
        var nr = root.ReplaceNodes(map.Keys, (o, n) => map[o].WithTriviaFrom(o));
        repl[g.Key] = CSharpSyntaxTree.ParseText(nr.ToFullString(), parse, g.Key.FilePath, Encoding.UTF8);
    });
    foreach (var (o, n) in repl) comp = comp.ReplaceSyntaxTree(o, n);
    errs = Errors(comp);
    Console.WriteLine($"rename pass {pass}: {changed} edits");
    if (changed == 0) break;
}
{   // constants whose slot only became a float along the way
    var snap = comp;
    var res = comp.SyntaxTrees.AsParallel().Select(t =>
    {
        var r = t.GetRoot(); if (!Regex.IsMatch(r.ToString(), @"\b\d{7,10}\b")) return (t, null);
        var model = snap.GetSemanticModel(t); var map = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var lit in r.DescendantNodes().OfType<LiteralExpressionSyntax>())
            if (Rules.FloatBits(lit, model) is { } fb) { map[lit.Parent is PrefixUnaryExpressionSyntax pu ? pu : lit] = fb; Interlocked.Increment(ref Rules2.FloatBitsFixed); }
        return (t, map.Count == 0 ? null : CSharpSyntaxTree.ParseText(r.ReplaceNodes(map.Keys, (o, _) => map[o].WithTriviaFrom(o)).ToFullString(), parse, t.FilePath, Encoding.UTF8));
    }).ToList();
    foreach (var (o, n) in res) if (n != null) comp = comp.ReplaceSyntaxTree(o, n);
    errs = Errors(comp); Console.WriteLine($"raw field stage done, float constants decoded: {Rules2.FloatBitsFixed}, return buffers {Rules3.Hits}, lanes {Rules3.Lanes}, array elements {Rules3.Elements}, base calls {Rules3.BaseCalls}, natives {Rules4.Natives}");
}
Hist("after renames", errs, 40);
File.WriteAllLines(Path.Combine(rep, "errors.txt"), errs.Select(e => e.ToString().Replace(src, "")).OrderBy(x => x));
File.WriteAllLines(Path.Combine(rep, "messages.txt"), errs.GroupBy(e => e.Id + " " + e.GetMessage()).OrderByDescending(g => g.Count()).Select(g => $"{g.Count(),6} {g.Key}"));

if (args.FirstOrDefault(a => a.StartsWith("--raw=")) is { } rawArg)   // the code as it stands before stubbing, for tools/errctx.py
{
    string rawDir = rawArg[6..];
    Parallel.ForEach(comp.SyntaxTrees, t => { if (!t.FilePath.StartsWith(src)) return; var q = Path.Combine(rawDir, Path.GetRelativePath(src, t.FilePath)); Directory.CreateDirectory(Path.GetDirectoryName(q)); File.WriteAllText(q, t.ToString()); });
}

// ---- pass 2: stub whatever is left
var stubbed = new SortedDictionary<string, string>();
if (stub)
{
    for (int pass = 0; pass < 12 && errs.Count > 0; pass++)
    {
        int n = 0;
        if (pass == 0)
            foreach (var t in comp.SyntaxTrees.ToList())
            {
                var bad = t.GetRoot().DescendantNodes().OfType<ThrowStatementSyntax>().Where(x => x.ToString().Contains("Method body was not recovered")).Select(x => x.Ancestors().First(a => a is AccessorDeclarationSyntax or BaseMethodDeclarationSyntax)).Distinct().ToList();
                if (bad.Count == 0) continue;
                foreach (var b in bad) stubbed[Rules.Id(b)] = "LIFT decompiler could not lift this body";
                comp = comp.ReplaceSyntaxTree(t, CSharpSyntaxTree.ParseText(t.GetRoot().ReplaceNodes(bad, (o, _) => Rules.Stub(o, Rules.Id(o), false)).ToFullString(), parse, t.FilePath, Encoding.UTF8));
            }
        if (pass == 0) errs = Errors(comp);
        foreach (var g in errs.Where(e => e.Location.SourceTree != null).GroupBy(e => e.Location.SourceTree).ToList())
        {
            var root = g.Key.GetRoot();
            var ms = g.Select(e => (m: Member(e), e)).Where(x => x.m != null).GroupBy(x => x.m).ToList();
            if (ms.Count == 0) continue;
            var map = new Dictionary<SyntaxNode, SyntaxNode>();
            foreach (var m in ms)
            {
                string id = Rules.Id(m.Key);
                bool again = stubbed.ContainsKey(id);
                stubbed[id] = string.Join(" ;; ", m.Select(x => x.e.Id + " " + x.e.GetMessage()).Distinct().Take(4));
                var s = Rules.Stub(m.Key, id, again);
                if (s != null) { map[m.Key] = s; n++; }
            }
            var nr = root.ReplaceNodes(map.Keys, (o, _) => map[o]);
            comp = comp.ReplaceSyntaxTree(g.Key, CSharpSyntaxTree.ParseText(nr.ToFullString(), parse, g.Key.FilePath, Encoding.UTF8));
        }
        errs = Errors(comp);
        Console.WriteLine($"stub pass {pass}: {n} members, {errs.Count} errors left");
        if (n == 0) break;
    }
    if (errs.Count > 0) { Hist("LEFT", errs); foreach (var e in errs.Take(40)) Console.WriteLine("  " + e.ToString().Replace(src, "")); }
    int total = comp.SyntaxTrees.Sum(t => t.GetRoot().DescendantNodes().Count(n => (n is BaseMethodDeclarationSyntax b && b.Body != null) || (n is AccessorDeclarationSyntax a && a.Body != null)));
    var throwing = comp.SyntaxTrees.Where(t => !Path.GetFileName(t.FilePath).StartsWith("__") && Path.GetFileName(Path.GetDirectoryName(t.FilePath)) != "WebPort").SelectMany(t => t.GetRoot().DescendantNodes().Where(n => n is BaseMethodDeclarationSyntax { Body: not null } or AccessorDeclarationSyntax { Body: not null })).Where(n => Regex.IsMatch(n.ToString(), @"\b__addr\(|\bsub_[0-9a-f]{6,}\(")).Select(Rules.Id).OrderBy(x => x).ToList();
    File.WriteAllLines(Path.Combine(rep, "unresolved-native.txt"), throwing);
    Console.WriteLine($"stubbed {stubbed.Count} of {total} members with bodies; {throwing.Count} more compile but contain an unresolved native access that throws if reached");
    File.WriteAllLines(Path.Combine(rep, "stubbed.txt"), stubbed.Select(k => k.Key + "\t" + k.Value));
}
// ---- serialization: visibility and attributes come from AssetRipper's export (il2csharp made everything public)
string stubDir = args.FirstOrDefault(a => a.StartsWith("--decls="))?[8..];
if (stubDir != null)
{
    static string TN(TypeDeclarationSyntax t) => string.Join(".", t.AncestorsAndSelf().Select(a => a is TypeDeclarationSyntax x ? x.Identifier.Text + (x.TypeParameterList == null ? "" : "`" + x.TypeParameterList.Parameters.Count) : a is BaseNamespaceDeclarationSyntax n ? n.Name.ToString() : null).Where(x => x != null).Reverse());
    static bool Has(SyntaxList<AttributeListSyntax> l, string a) => l.SelectMany(x => x.Attributes).Any(x => x.Name.ToString().Split('.')[^1] == a);
    var keep = new HashSet<string> { "Serializable", "RequireComponent", "ExecuteInEditMode", "ExecuteAlways", "DefaultExecutionOrder", "DisallowMultipleComponent" };
    var decl = new ConcurrentDictionary<string, TypeDeclarationSyntax>();
    Parallel.ForEach(Directory.GetFiles(stubDir, "*.cs", SearchOption.AllDirectories), f => { foreach (var t in CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()) decl[TN(t)] = t; });
    int hidden = 0, shown = 0, unmatched = 0;
    var missing = new ConcurrentBag<string>();
    var done = comp.SyntaxTrees.AsParallel().Select(t =>
    {
        var root = t.GetRoot();
        var map = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var f in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
        {
            if (f.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword) || m.IsKind(SyntaxKind.ConstKeyword)) || f.Parent is not TypeDeclarationSyntax ot) continue;
            if (!decl.TryGetValue(TN(ot), out var st)) { Interlocked.Increment(ref unmatched); continue; }
            string n = f.Declaration.Variables[0].Identifier.Text;
            string add;
            if (n.StartsWith("__field_"))
            {
                var pr = st.Members.OfType<PropertyDeclarationSyntax>().FirstOrDefault(x => x.Identifier.Text == n[8..]);
                bool ser = pr != null && pr.AttributeLists.Any(a => a.Target?.Identifier.Text == "field" && a.ToString().Contains("SerializeField"));
                add = ser ? $"[global::UnityEngine.SerializeField, global::UnityEngine.Serialization.FormerlySerializedAs(\"<{n[8..]}>k__BackingField\")] " : "[global::System.NonSerialized] ";
            }
            else
            {
                var sf = st.Members.OfType<FieldDeclarationSyntax>().FirstOrDefault(x => x.Declaration.Variables.Any(v => v.Identifier.Text == n));
                bool ser = sf != null && !Has(sf.AttributeLists, "NonSerialized") && (sf.Modifiers.Any(SyntaxKind.PublicKeyword) || Has(sf.AttributeLists, "SerializeField"));
                if (sf == null) missing.Add(TN(ot) + "." + n);
                add = ser ? "" : "[global::System.NonSerialized] ";
                if (sf != null && Has(sf.AttributeLists, "SerializeReference")) add = "[global::UnityEngine.SerializeReference] ";
            }
            Interlocked.Increment(ref add.Contains("NonSerialized") ? ref hidden : ref shown);
            map[f] = SyntaxFactory.ParseMemberDeclaration(add + f.WithAttributeLists(default).WithoutTrivia().ToFullString()).WithTriviaFrom(f);
        }
        var r2 = root.ReplaceNodes(map.Keys, (o, _) => map[o]);
        r2 = r2.ReplaceNodes(r2.DescendantNodes().OfType<TypeDeclarationSyntax>(), (o, n) =>
        {
            if (!decl.TryGetValue(TN(o), out var st) || System.IO.Path.GetFileName(root.SyntaxTree.FilePath ?? "").StartsWith("Hand.")) return n;
            var want = st.AttributeLists.SelectMany(a => a.Attributes).Where(a => keep.Contains(a.Name.ToString().Split('.')[^1]) && !Has(n.AttributeLists, a.Name.ToString().Split('.')[^1])).Select(a => Regex.Replace(a.ToString(), @"^Serializable\b", "global::System.Serializable")).ToList();
            if (want.Count == 0) return n;
            var al = SyntaxFactory.ParseCompilationUnit("[" + string.Join(", ", want) + "] class X {}").Members[0].AttributeLists;
            return n.WithAttributeLists(n.AttributeLists.AddRange(al));
        });
        return (t, CSharpSyntaxTree.ParseText(r2.ToFullString(), parse, t.FilePath, Encoding.UTF8));
    }).ToList();
    foreach (var (o, n) in done) comp = comp.ReplaceSyntaxTree(o, n);
    errs = Errors(comp);
    File.WriteAllLines(Path.Combine(rep, "fields-not-in-export.txt"), missing.OrderBy(x => x));
    Console.WriteLine($"serialization: {shown} serialized, {hidden} hidden, {unmatched} in types without an export, {missing.Count} fields unknown to export; {errs.Count} errors");
    foreach (var e in errs.Take(30)) Console.WriteLine("  " + e.ToString().Replace(src, ""));
}
var skip = new[] { "EmbeddedAttribute.cs", "NullableAttribute.cs", "NullableContextAttribute.cs", "UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs" };
foreach (var t in comp.SyntaxTrees)
{
    if (skip.Contains(Path.GetFileName(t.FilePath))) continue;
    var p = Path.Combine(dst, Path.GetRelativePath(src, t.FilePath));
    Directory.CreateDirectory(Path.GetDirectoryName(p));
    var txt = t.GetText().ToString();
    if (!File.Exists(p) || File.ReadAllText(p) != txt) File.WriteAllText(p, txt);
}
return errs.Count == 0 ? 0 : 1;

static class Rules
{
    static readonly Regex RawRx = new(@"^\((?:\((\w+)\*\)\()?\(byte\*\)__addr\((.+)\) \+ 0x([0-9a-f]+)\)?\)$");
    static int Size(ITypeSymbol t) => t.TypeKind == TypeKind.Enum ? Size(((INamedTypeSymbol)t).EnumUnderlyingType) : t.SpecialType switch { SpecialType.System_Boolean or SpecialType.System_Byte or SpecialType.System_SByte => 1, SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Char => 2, SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single => 4, SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Double => 8, _ => t.IsReferenceType ? 8 : 0 };
    public static ExpressionSyntax Deref(ElementAccessExpressionSyntax ea, SemanticModel model, ConcurrentDictionary<string, Dictionary<int, string>> off)
    {
        if (ea.ArgumentList.Arguments.Count != 1 || ea.ArgumentList.Arguments[0].ToString() != "0") return null;
        var m = RawRx.Match(ea.Expression.ToString()); if (!m.Success) return null;
        var inv = ea.Expression.DescendantNodes().OfType<InvocationExpressionSyntax>().FirstOrDefault(i => i.Expression.ToString() == "__addr"); if (inv == null) return null;
        var target = inv.ArgumentList.Arguments[0].Expression; if (target.ToString() != m.Groups[2].Value) return null;
        var t = model.GetTypeInfo(target).Type; if (t == null) return null;
        int o = Convert.ToInt32(m.Groups[3].Value, 16); string pt = m.Groups[1].Value; string x = target is SimpleNameSyntax or MemberAccessExpressionSyntax or ThisExpressionSyntax or InvocationExpressionSyntax or ElementAccessExpressionSyntax ? target.ToString() : $"({target})";
        int ps = pt switch { "" => -1, "byte" or "sbyte" => 1, "short" or "ushort" => 2, "int" or "uint" or "float" => 4, _ => 8 };
        if (t.ToString() == "UnityEngine.Vector3" && ps is -1 or 4 && pt != "int") return o is 0 or 4 or 8 ? SyntaxFactory.ParseExpression($"{x}.{"xyz"[o / 4]}") : null;
        if (t is IArrayTypeSymbol && o == 0x18 && ps is -1 or 4) return t is IArrayTypeSymbol ? SyntaxFactory.ParseExpression($"{x}.Length") : null;
        if (t.SpecialType == SpecialType.System_String) return o == 0x10 ? SyntaxFactory.ParseExpression($"{x}.Length") : null;
        if (t is INamedTypeSymbol { Name: "List", Arity: 1 }) return o == 0x18 ? SyntaxFactory.ParseExpression($"global::WebPort.Raw.L({x})._size") : o == 0x10 ? SyntaxFactory.ParseExpression($"global::WebPort.Raw.L({x})._items") : null;
        foreach (var b in Chain(t))
            if (b.DeclaringSyntaxReferences.Select(d => d.GetSyntax()).OfType<ClassDeclarationSyntax>().FirstOrDefault() is { } cd && off.TryGetValue(Id(cd), out var map) && map.TryGetValue(o, out var fn)
                && b.GetMembers(fn).OfType<IFieldSymbol>().FirstOrDefault() is { } fs)
            {
                int sz = Size(fs.Type);
                if (ps != -1 && sz != 0 && sz != ps) return null;           // a merged or partial access, not this field
                if (ps != -1 && sz == 0) return null;
                if (pt == "float" != (fs.Type.SpecialType == SpecialType.System_Single) && ps == 4) return null;
                bool write = ea.Parent is AssignmentExpressionSyntax asg && asg.Left == ea;
                if (!write && fs.Type.SpecialType == SpecialType.System_Boolean && pt is "byte" or "sbyte") return SyntaxFactory.ParseExpression($"({x}.{fn} ? 1 : 0)");
                if (!write && fs.Type.TypeKind == TypeKind.Enum && pt != "") return SyntaxFactory.ParseExpression($"((int){x}.{fn})");
                return SyntaxFactory.ParseExpression($"{x}.{fn}");
            }
        if (ps == 4 && pt == "float") return Leaf(t, x, o, off) is { size: 4, isFloat: true } lf ? SyntaxFactory.ParseExpression(lf.path) : null;
        return null;
    }

    static readonly Dictionary<string, string> Lanes = new() { ["UnityEngine.Vector2"] = "xy", ["UnityEngine.Vector3"] = "xyz", ["UnityEngine.Vector4"] = "xyzw", ["UnityEngine.Quaternion"] = "xyzw", ["UnityEngine.Color"] = "rgba" };
    /// <summary>The primitive or reference stored at a byte offset of an object, looking inside vector fields.</summary>
    static (string path, int size, bool isFloat, ITypeSymbol type)? Leaf(ITypeSymbol t, string x, int o, ConcurrentDictionary<string, Dictionary<int, string>> off)
    {
        foreach (var b in Chain(t))
        {
            if (b.DeclaringSyntaxReferences.Select(d => d.GetSyntax()).OfType<ClassDeclarationSyntax>().FirstOrDefault() is not { } cd || !off.TryGetValue(Id(cd), out var map)) continue;
            foreach (var (fo, fn) in map)
            {
                if (fo > o || b.GetMembers(fn).OfType<IFieldSymbol>().FirstOrDefault() is not { IsStatic: false } fs) continue;
                if (fo == o && Size(fs.Type) is > 0 and var sz) return ($"{x}.{fn}", sz, fs.Type.SpecialType == SpecialType.System_Single, fs.Type);
                if (Lanes.TryGetValue(fs.Type.ToString(), out var l) && (o - fo) % 4 == 0 && (o - fo) / 4 < l.Length) return ($"{x}.{fn}.{l[(o - fo) / 4]}", 4, true, null);
            }
        }
        return null;
    }

    /// <summary>A constant stored over several neighbouring fields at once: one assignment per field.</summary>
    public static StatementSyntax SplitWrite(ExpressionStatementSyntax st, SemanticModel model, ConcurrentDictionary<string, Dictionary<int, string>> off)
    {
        if (st.Expression is not AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Left: ElementAccessExpressionSyntax ea, Right: var rhs }) return null;
        var m = RawRx.Match(ea.Expression.ToString()); if (!m.Success || ea.ArgumentList.Arguments.ToString() != "0") return null;
        int size = m.Groups[1].Value switch { "int" or "uint" or "float" => 4, "long" or "ulong" => 8, _ => 0 }; if (size == 0) return null;
        ulong bits; string rt = rhs.ToString();
        if (Regex.IsMatch(rt, @"^-?\d+$")) bits = rt[0] == '-' ? unchecked((ulong)long.Parse(rt)) : ulong.Parse(rt); else return null;
        var target = ea.Expression.DescendantNodes().OfType<InvocationExpressionSyntax>().FirstOrDefault(i => i.Expression.ToString() == "__addr")?.ArgumentList.Arguments[0].Expression;
        if (target == null || target.ToString() != m.Groups[2].Value || model.GetTypeInfo(target).Type is not { } t) return null;
        int o = Convert.ToInt32(m.Groups[3].Value, 16); var sb = new StringBuilder("{ "); bool any = false;
        for (int i = 0; i < size;)
        {
            if (Leaf(t, target.ToString(), o + i, off) is not { } lf) { if (((bits >> (8 * i)) & 0xff) != 0) return null; i++; continue; }   // padding
            if (i + lf.size > size) return null;
            ulong v = lf.size == 8 ? bits : (bits >> (8 * i)) & ((1ul << (8 * lf.size)) - 1); any = true;
            string lit = v == 0 ? "default" : lf.isFloat ? FloatLit((uint)v) : lf.type.SpecialType == SpecialType.System_Boolean ? "true" : lf.type.TypeKind == TypeKind.Enum ? $"({lf.type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}){v}" : lf.type.SpecialType == SpecialType.System_Int32 ? ((int)v).ToString() : lf.type.IsReferenceType ? null : v.ToString();
            if (lit == null) return null;
            sb.Append($"{lf.path} = {lit}; "); i += lf.size;
        }
        return any ? SyntaxFactory.ParseStatement(sb + "}").WithTriviaFrom(st) : null;
    }
    static readonly Regex V1 = new(@"^\(\(byte\*\)__addr\((?:\(\(byte\*\)__addr\((?<r>.+?)\) \+ 0x0\)\[0\]|(?<r>[\w.]+)\.GetType\(\))\) \+ 0x(?<o>[0-9a-f]+)\)\[0\]\(\)$");
    static readonly Regex V2 = new(@"/\*vtable slot (\d+)\*/");
    static readonly Regex MethodInfoArg = new(@"^\(\(byte\*\)__addr\(.+\) \+ 0x[0-9a-f]+\)\[0\]$");
    static string SymKey(IMethodSymbol m) { while (m.OverriddenMethod != null) m = m.OverriddenMethod; m = m.OriginalDefinition; return m.ToDisplayString(); }
    static readonly ConcurrentDictionary<string, int> slots = new();
    /// <summary>Slot numbers are noted on bodies only, so an abstract member learns its slot from any override.</summary>
    public static void ReadSlots(SyntaxNode root, SemanticModel model)
    {
        foreach (var d in root.DescendantNodes().Where(n => n is MethodDeclarationSyntax or AccessorDeclarationSyntax))
        {
            var tr = d.GetLeadingTrivia().ToString() + (d is AccessorDeclarationSyntax ? d.Parent.Parent.GetLeadingTrivia().ToString() : "");
            if (Regex.Match(tr, @"Slot: (\d+)\b") is { Success: true } m && model.GetDeclaredSymbol(d) is IMethodSymbol ms) slots[SymKey(ms)] = int.Parse(m.Groups[1].Value);
        }
    }
    static IMethodSymbol Slot(ITypeSymbol t, int slot) => Chain(t).SelectMany(b => b.GetMembers().OfType<IMethodSymbol>()).FirstOrDefault(m => !m.IsStatic && slots.TryGetValue(SymKey(m), out var n) && n == slot);
    static readonly Regex VInfo = new(@"^\(\(byte\*\)__addr\((?<r>[\w.]+)\.GetType\(\)\) \+ 0x(?<o>[0-9a-f]+)\)\[0\]$");
    /// <summary>A delegate over a virtual method: (target, method info out of the target's vtable).</summary>
    public static string VDelegate(SeparatedSyntaxList<ArgumentSyntax> a, int i, SemanticModel model)
    {
        if (a.Count < i + 2 || VInfo.Match(a[i + 1].ToString()) is not { Success: true } m || m.Groups["r"].Value != a[i].ToString()) return null;
        int o = Convert.ToInt32(m.Groups["o"].Value, 16) - 0x140; if (o < 0 || o % 16 != 0) return null;
        return model.GetTypeInfo(a[i].Expression).Type is { } t && Slot(t, o / 16) is { MethodKind: MethodKind.Ordinary } mem ? $"{a[i]}.{mem.Name}" : null;
    }
    /// <summary>`klass->vtable[n].method(obj, args, info)` back to `obj.Method(args)`, by the slot number noted on each declaration.</summary>
    public static (string text, bool isVoid)? VCall(InvocationExpressionSyntax iv, SemanticModel model)
    {
        var a = iv.ArgumentList.Arguments; if (a.Count < 1) return null;
        int slot; var recv = a[0].Expression; string rt = recv.ToString();
        if (V1.Match(iv.Expression.ToString()) is { Success: true } m1 && m1.Groups["r"].Value == rt) { int o = Convert.ToInt32(m1.Groups["o"].Value, 16) - 0x138; if (o < 0 || o % 16 != 0) return null; slot = o / 16; }
        else if (V2.Match(iv.GetLeadingTrivia().ToString()) is { Success: true } m2 && iv.Expression.ToString() == rt) slot = int.Parse(m2.Groups[1].Value);
        else return null;
        int end = a.Count; for (int i = 1; i < a.Count; i++) if (MethodInfoArg.IsMatch(a[i].ToString())) { end = i; break; }
        if (model.GetTypeInfo(recv).Type is not INamedTypeSymbol t || t.TypeKind == TypeKind.Error) return null;
        string args = string.Join(", ", a.Skip(1).Take(end - 1).Select(x => x.ToString()));
        if (Slot(t, slot) is { } mem)
        {
            if (mem.MethodKind == MethodKind.PropertyGet) return ($"{rt}.{mem.AssociatedSymbol.Name}", false);
            if (mem.MethodKind != MethodKind.Ordinary) return null;
            return ($"{rt}.{mem.Name}({string.Join(", ", a.Skip(1).Take(Math.Min(end - 1, mem.Parameters.Length)).Select(x => x.ToString()))})", mem.ReturnsVoid);
        }
        if (slot == 66 && a.Count > 1 && Chain(t).Any(x => x.Name == "TMP_Text")) return ($"{rt}.text = {a[1]}", true);
        if (slot == 3) return ($"{rt}.ToString()", false);
        if (slot == 2) return ($"{rt}.GetHashCode()", false);
        if (slot == 0 && end == 2) return ($"{rt}.Equals({args})", false);
        if (slot == 5 && Chain(t).Any(x => x.ToString() == "System.Exception")) return ($"{rt}.Message", false);
        return null;
    }
    public static string FloatLit(uint b)
    {
        float f = BitConverter.UInt32BitsToSingle(b);
        return float.IsPositiveInfinity(f) ? "float.PositiveInfinity" : float.IsNegativeInfinity(f) ? "float.NegativeInfinity" : float.IsNaN(f) ? "float.NaN" : f.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "f";
    }
    /// <summary>An integer literal that ends up in a float is that float's bit pattern (the compiler stores float constants as immediates).</summary>
    public static ExpressionSyntax FloatBits(LiteralExpressionSyntax lit, SemanticModel model)
    {
        if (!lit.IsKind(SyntaxKind.NumericLiteralExpression) || lit.Token.Value is not (int or uint or long)) return null;
        long v = Convert.ToInt64(lit.Token.Value); if (v < 0x00800000 || v > uint.MaxValue) return null;
        ExpressionSyntax whole = lit; if (lit.Parent is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression } neg) { whole = neg; v = -v; }
        var want = whole.Parent is AssignmentExpressionSyntax wa && wa.Right == whole ? model.GetTypeInfo(wa.Left).Type : model.GetTypeInfo(whole).ConvertedType;
        if (want == null || want.SpecialType != SpecialType.System_Single && !Lanes.ContainsKey(want.ToString())) return null;
        if (whole.Parent is CastExpressionSyntax || v < int.MinValue) return null;
        return SyntaxFactory.ParseExpression("(" + FloatLit(unchecked((uint)v)) + ")");
    }

    public static string Id(SyntaxNode m)
    {
        var types = string.Join(".", m.Ancestors().OfType<BaseTypeDeclarationSyntax>().Reverse().Select(t => t.Identifier.Text));
        var ns = string.Join(".", m.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(t => t.Name.ToString()));
        string P(BaseParameterListSyntax l) => "(" + string.Join(",", l.Parameters.Select(p => p.Type?.ToString())) + ")";
        string name = m switch
        {
            MethodDeclarationSyntax x => x.Identifier.Text + P(x.ParameterList),
            ConstructorDeclarationSyntax x => (x.Modifiers.Any(SyntaxKind.StaticKeyword) ? ".cctor" : ".ctor") + P(x.ParameterList),
            AccessorDeclarationSyntax x => x.Keyword.Text + "_" + (x.Parent.Parent switch { PropertyDeclarationSyntax p => p.Identifier.Text, EventDeclarationSyntax ev => ev.Identifier.Text, _ => "Item" }),
            PropertyDeclarationSyntax x => "get_" + x.Identifier.Text,
            OperatorDeclarationSyntax x => "op_" + x.OperatorToken.Text + P(x.ParameterList),
            BaseTypeDeclarationSyntax x => "<" + x.Identifier.Text + ">",
            _ => m.Kind().ToString()
        };
        return (ns == "" ? "" : ns + ".") + types + "." + name;
    }

    public static SyntaxNode Stub(SyntaxNode m, string id, bool again)
    {
        string esc = id.Replace("\\", "\\\\").Replace("\"", "\\\"");
        string hit = $"global::WebPort.NotPorted.Hit(\"{esc}\"); ";
        BlockSyntax Body(string t) => (BlockSyntax)SyntaxFactory.ParseStatement("{ " + t + "}").WithTrailingTrivia(SyntaxFactory.ElasticCarriageReturnLineFeed);
        string Outs(BaseParameterListSyntax l) => string.Concat(l.Parameters.Where(p => p.Modifiers.Any(SyntaxKind.OutKeyword)).Select(p => p.Identifier.Text + " = default; "));
        bool inStruct = m.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault() is StructDeclarationSyntax;
        switch (m)
        {
            case MethodDeclarationSyntax x:
                if (x.Body == null && x.ExpressionBody == null) return null;
                string ret = x.ReturnType is RefTypeSyntax ? "throw new global::System.NotImplementedException(); " : x.ReturnType.ToString() == "void" ? "" : "return default; ";
                return x.WithExpressionBody(null).WithSemicolonToken(default).WithBody(Body(Outs(x.ParameterList) + hit + ret));
            case ConstructorDeclarationSyntax x:
                var c = x.WithExpressionBody(null).WithSemicolonToken(default).WithBody(Body((inStruct && !x.Modifiers.Any(SyntaxKind.StaticKeyword) ? "this = default; " : "") + Outs(x.ParameterList) + hit));
                return again ? c.WithInitializer(null) : c;
            case OperatorDeclarationSyntax x: return x.WithExpressionBody(null).WithSemicolonToken(default).WithBody(Body(hit + "return default; "));
            case ConversionOperatorDeclarationSyntax x: return x.WithExpressionBody(null).WithSemicolonToken(default).WithBody(Body(hit + "return default; "));
            case DestructorDeclarationSyntax x: return x.WithBody(Body(""));
            case AccessorDeclarationSyntax x:
                if (x.Body == null && x.ExpressionBody == null) return null;
                return x.WithExpressionBody(null).WithSemicolonToken(default).WithBody(Body(hit + (x.Keyword.IsKind(SyntaxKind.GetKeyword) ? "return default; " : "")));
            case PropertyDeclarationSyntax x: return x.WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.ParseExpression("default")));
        }
        return null;
    }

    static bool IsNum(ITypeSymbol t) => t?.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_Double;
    static string Lane(ITypeSymbol t) => t?.ToString() switch { "UnityEngine.Vector2" or "UnityEngine.Vector3" or "UnityEngine.Vector4" or "UnityEngine.Quaternion" => "x", "UnityEngine.Color" => "r", _ => null };
    static ExpressionSyntax Take(ExpressionSyntax e, string lane) => SyntaxFactory.ParseExpression(e is SimpleNameSyntax or MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ParenthesizedExpressionSyntax ? $"{e}.{lane}" : $"({e}).{lane}");
    static (SyntaxNode, SyntaxNode) FromOwn(ConstructorInitializerSyntax ci, SemanticModel model)
    {
        var own = ((ConstructorDeclarationSyntax)ci.Parent).ParameterList.Parameters.Select(p => p.Identifier.Text).ToHashSet();
        var bt = (model.GetDeclaredSymbol(ci.Parent) as IMethodSymbol)?.ContainingType;
        if (ci.IsKind(SyntaxKind.BaseConstructorInitializer)) bt = bt?.BaseType;
        var c = bt?.InstanceConstructors.Where(k => k.Parameters.Length > 0).OrderByDescending(k => k.Parameters.Count(p => own.Contains(p.Name))).FirstOrDefault();
        if (c == null) return default;
        return (ci, ci.WithArgumentList(SyntaxFactory.ParseArgumentList("(" + string.Join(", ", c.Parameters.Select(p => own.Contains(p.Name) ? p.Name : "default")) + ")")));
    }
    public static IEnumerable<ITypeSymbol> Chain(ITypeSymbol t) { for (; t != null; t = t.BaseType) yield return t; }

    public static (SyntaxNode old, SyntaxNode neu) Fix(Diagnostic e, SyntaxNode node, SemanticModel model)
    {
        var lane3 = Rules3.ScalarLane(e, node, model); if (lane3.Item1 != null) return lane3;
        var early = Rules2.Fix(e, node, model); if (early.old != null) return early;
        var ctor3 = Rules3.InlinedCtor(e, node, model); if (ctor3.Item1 != null) return ctor3;
        if (e.Id == "CS0507" || e.Id == "CS0621")
        {
            var mm = node.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().First();
            var pub = mm.Modifiers.FirstOrDefault(x => x.IsKind(SyntaxKind.PublicKeyword));
            return pub == default ? default : (mm, mm.WithModifiers(mm.Modifiers.Replace(pub, SyntaxFactory.Token(SyntaxKind.ProtectedKeyword).WithTriviaFrom(pub))));
        }
        if (e.Id == "CS0214")
        {
            var mm = node.AncestorsAndSelf().OfType<MemberDeclarationSyntax>().First();
            return mm.Modifiers.Any(SyntaxKind.UnsafeKeyword) || mm is BaseTypeDeclarationSyntax ? default : (mm, mm.WithModifiers(mm.Modifiers.Add(SyntaxFactory.Token(SyntaxKind.UnsafeKeyword).WithTrailingTrivia(SyntaxFactory.Space))));
        }
        // A 4-byte read at offset 0 of a vector prints as the vector itself: take its first lane.
        if (e.Id == "CS0019" && node.AncestorsAndSelf().OfType<BinaryExpressionSyntax>().FirstOrDefault(b => b.Span == e.Location.SourceSpan) is { } bin)
        {
            var l = model.GetTypeInfo(bin.Left).Type; var r = model.GetTypeInfo(bin.Right).Type;
            if (Lane(l) is { } ll && (IsNum(r) || SymbolEqualityComparer.Default.Equals(l, r))) return (bin.Left, Take(bin.Left, ll));
            if (Lane(r) is { } rl && IsNum(l)) return (bin.Right, Take(bin.Right, rl));
            return default;
        }
        if (e.Id is "CS0029" or "CS1503" or "CS0266")
        {
            var ex = node.AncestorsAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(x => x.Span == e.Location.SourceSpan)
                  ?? (node as ArgumentSyntax)?.Expression;
            if (ex != null)
            {
                var ti = model.GetTypeInfo(ex); var from = ti.Type; var to = ti.ConvertedType;
                bool toFloat = IsNum(to) || e.GetMessage().Contains("to 'float'");
                if (Lane(from) is { } fl && toFloat) return (ex, Take(ex, fl));
                // the matching store: `vector = 1.0f` wrote only the first lane
                if (IsNum(from) && ex.Parent is AssignmentExpressionSyntax asg && asg.Right == ex && Lane(model.GetTypeInfo(asg.Left).Type) is { } al
                    && model.GetSymbolInfo(asg.Left).Symbol is IFieldSymbol or ILocalSymbol) return (asg.Left, Take(asg.Left, al));
                if (e.Id == "CS0266" && from != null && to != null && from.SpecialType != SpecialType.System_Object && to.TypeKind != TypeKind.Error && to is INamedTypeSymbol)
                    return (ex, SyntaxFactory.ParseExpression($"(({to.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)})({ex}))"));
            }
            return default;
        }
        if (e.Id == "CS7036")
        {
            if (node.AncestorsAndSelf().OfType<ConstructorInitializerSyntax>().FirstOrDefault() is { } ci && ci.ArgumentList.Arguments.Count == 0)
                return FromOwn(ci, model);
            if (node.AncestorsAndSelf().OfType<ConstructorDeclarationSyntax>().FirstOrDefault() is { } cd && cd.Initializer?.ArgumentList.Arguments.Count == 0 && node.AncestorsAndSelf().OfType<BlockSyntax>().FirstOrDefault() == null)
                return FromOwn(cd.Initializer, model);
            // fields are assigned right after, so the constructor arguments are only placeholders
            if (node.AncestorsAndSelf().OfType<ObjectCreationExpressionSyntax>().FirstOrDefault() is { } oc && oc.ArgumentList?.Arguments.Count == 0
                && oc.Type.ToString().Contains("_d__") && model.GetTypeInfo(oc).Type is INamedTypeSymbol nt && nt.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length > 0) is { } cc)
                return (oc, oc.WithArgumentList(SyntaxFactory.ParseArgumentList("(" + string.Join(", ", cc.Parameters.Select(_ => "default")) + ")")));
            return default;
        }
        if (e.Id is "CS1501" or "CS1729" && node.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault() is { } inv && inv.Expression is MemberAccessExpressionSyntax im)
        {
            // native call shape: Type.Method(this, args..., MethodInfo)
            var a = inv.ArgumentList.Arguments; string mn = im.Name.Identifier.Text;
            if (model.GetSymbolInfo(im.Expression).Symbol is INamedTypeSymbol ty)
            {
                foreach (var ms in ty.GetMembers(mn).OfType<IMethodSymbol>())
                {
                    int extra = a.Count - ms.Parameters.Length - (ms.IsStatic ? 0 : 1);
                    if (extra is 0 or 1 && a.Count > 0 && (extra == 0 || a[^1].ToString() == "0"))
                    {
                        var rest = a.Skip(ms.IsStatic ? 0 : 1).Take(ms.Parameters.Length);
                        return (inv, SyntaxFactory.ParseExpression((ms.IsStatic ? im.Expression.ToString() : $"({a[0]})") + "." + im.Name + "(" + string.Join(", ", rest) + ")"));
                    }
                }
            }
            else if (a.Count > 0 && a[^1].ToString() == "0") return (inv, inv.WithArgumentList(inv.ArgumentList.WithArguments(a.RemoveAt(a.Count - 1))));
            return default;
        }
        // leftover delegate call: `(&d + 0x18)[0]()(d.method_code, args..., d.Method)`
        if (e.Id == "CS0149" && node.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().LastOrDefault(i => i.ArgumentList.Arguments.Count > 0 && i.ArgumentList.Arguments[0].ToString().EndsWith(".method_code")) is { } dc)
        {
            string target = dc.ArgumentList.Arguments[0].ToString()[..^12];
            if (!dc.Expression.ToString().Contains("__addr(" + target + ") + 0x18")) return default;
            var tx = ((MemberAccessExpressionSyntax)dc.ArgumentList.Arguments[0].Expression).Expression;
            if ((model.GetTypeInfo(tx).Type as INamedTypeSymbol)?.DelegateInvokeMethod is not { } di || dc.ArgumentList.Arguments.Count - 1 < di.Parameters.Length) return default;
            string call = $"{target}.Invoke({string.Join(", ", dc.ArgumentList.Arguments.Skip(1).Take(di.Parameters.Length))})";
            if (dc.Parent is EqualsValueClauseSyntax { Parent.Parent.Parent: LocalDeclarationStatementSyntax ld } && di.ReturnsVoid)
                return (ld, SyntaxFactory.ParseStatement($"object {ld.Declaration.Variables[0].Identifier.Text} = null; ").WithTrailingTrivia(SyntaxFactory.Space) is var decl0
                    ? SyntaxFactory.ParseStatement(ld.Ancestors().OfType<BlockSyntax>().Last().DescendantTokens().Count(k => k.Text == ld.Declaration.Variables[0].Identifier.Text) > 1 ? $"object {ld.Declaration.Variables[0].Identifier.Text} = global::WebPort.Raw.Do(() => {call});" : call + ";") : null);
            return (dc, SyntaxFactory.ParseExpression(call));
        }
        var name = node as SimpleNameSyntax ?? (node as MemberAccessExpressionSyntax)?.Name;
        if (name == null) return default;
        if (e.Id is "CS0117" or "CS1061" or "CS0122" && name.Parent is MemberAccessExpressionSyntax ma && ma.Name == name)
        {
            var info = model.GetTypeInfo(ma.Expression);
            var t = info.Type ?? model.GetSymbolInfo(ma.Expression).Symbol as ITypeSymbol;
            if (t == null || t.TypeKind == TypeKind.Error) return default;
            string f = name.Identifier.Text;
            if (f is "_items" or "_size" or "_version" && t is INamedTypeSymbol { Name: "List" })
                return (ma.Expression, SyntaxFactory.ParseExpression($"global::WebPort.Raw.L({ma.Expression})"));
            foreach (var cand in Candidates(f))
                foreach (var b in Chain(t))
                    if (b.GetMembers(cand).FirstOrDefault(s => s is IPropertySymbol or IFieldSymbol && s.DeclaredAccessibility == Accessibility.Public) is ISymbol s)
                        return (name, SyntaxFactory.IdentifierName(s.Name));
        }
        return default;
    }

    static IEnumerable<string> Candidates(string f)
    {
        if (f.StartsWith("__field_")) { yield return f[8..]; f = f[8..]; }
        if (f.EndsWith("Vector")) yield return f[..^6];
        var bare = f.StartsWith("m_") ? f[2..] : f.TrimStart('_');
        if (bare.Length == 0) yield break;
        yield return char.ToLowerInvariant(bare[0]) + bare[1..];
        yield return char.ToUpperInvariant(bare[0]) + bare[1..];
    }
}
