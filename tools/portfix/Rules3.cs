using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>Values the lifter printed under the wrong name: return buffers, caught exceptions, vector lanes, inline class checks.</summary>
static class Rules3
{
    static ExpressionSyntax E(string s) => SyntaxFactory.ParseExpression(s);
    static bool Num(ITypeSymbol t) => t?.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_Double;
    static string Vec(ITypeSymbol t) => t?.ToString() is "UnityEngine.Vector2" or "UnityEngine.Vector3" or "UnityEngine.Vector4" or "UnityEngine.Quaternion" or "UnityEngine.Color" ? t.ToString() : null;
    static readonly Regex Check = new(@"\b(?:long|var|object) (\w+) = (?:\(\(long\*\))?\(\(byte\*\)__addr\(((?:[\w.]+)(?:\.GetType\(\))?)\) \+ [^;\n]{1,200}?\*8 - 0x8\)\)?\[0\];");

    /// <summary>Text level, after Normalize: `long n = (hierarchy of T)[depth(X) - 1]; if (n != typeof(X))`.</summary>
    public static string Text(string t)
    {
        t = Check.Replace(t, m =>
        {
            var tail = t.Substring(m.Index + m.Length, System.Math.Min(700, t.Length - m.Index - m.Length));
            var c = Regex.Match(tail, @"\b" + m.Groups[1].Value + @" (?:!=|==) (typeof\([^()\n]+\))");
            if (!c.Success) return m.Value;
            string y = m.Groups[2].Value; if (!y.EndsWith(".GetType()")) y = $"(System.Type)(object)({y})";
            return $"System.Type {m.Groups[1].Value} = global::WebPort.Raw.HierAt({y}, {c.Groups[1].Value});";
        });
        t = Regex.Replace(t, @"\bIntPtr (\w+) = [\w.]+\.Method;", "IntPtr $1 = default;");
        // caught exception used through its virtual slots (5 = Message, 3 = ToString)
        t = Regex.Replace(t, @"(?m)^([ \t]*)catch\r?\n([ \t]*)\{", "$1catch (System.Exception __ex)\n$2{");
        return t;
    }

    static readonly Regex ExCall = new(@"^\(\(byte\*\)__addr\(\(\(byte\*\)__addr\((obj\d+|mem_\w+|text\d+|\w+)\) \+ 0x0\)\[0\]\) \+ 0x(188|168)\)\[0\]\(\)\(\1, ");
    /// <summary>Per member: caught exceptions and hidden return buffers.</summary>
    public static void Member(SyntaxNode mem, SemanticModel model, Dictionary<SyntaxNode, SyntaxNode> map)
    {
        foreach (var iv in mem.DescendantNodes().OfType<InvocationExpressionSyntax>())
            if (ExCall.Match(iv.ToString()) is { Success: true } m && iv.Ancestors().OfType<CatchClauseSyntax>().FirstOrDefault() is { Declaration.Identifier.Text: "__ex" } && !iv.Ancestors().Any(map.ContainsKey))
            {
                var recv = iv.ArgumentList.Arguments[0].Expression; var rt = model.GetTypeInfo(recv).Type;
                if (rt == null || rt.TypeKind == TypeKind.Error || rt.SpecialType is SpecialType.System_Object or SpecialType.System_String)
                    map[iv] = E(m.Groups[2].Value == "188" ? "__ex.Message" : "__ex.ToString()");
            }
        // `base.M()` inside an override (or a hiding method) prints as `this.M()`: endless recursion
        if (mem is MethodDeclarationSyntax md && model.GetDeclaredSymbol(md) is { IsStatic: false } self)
            foreach (var iv in mem.DescendantNodes().OfType<InvocationExpressionSyntax>())
                if (iv.Expression is MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax th } && !iv.Ancestors().Any(map.ContainsKey) && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(iv).Symbol, self))
                    for (var bt = self.ContainingType.BaseType; bt != null; bt = bt.BaseType)
                        if (bt.GetMembers(self.Name).OfType<IMethodSymbol>().Any(q => !q.IsAbstract && q.Parameters.Length == self.Parameters.Length && q.Parameters.Zip(self.Parameters).All(z => SymbolEqualityComparer.Default.Equals(z.First.Type, z.Second.Type))))
                            { map[th] = SyntaxFactory.BaseExpression(); BaseCalls++; break; }
        // undeclared objN: the return buffer of the struct-returning call just before
        HashSet<string> declared = null;
        foreach (var id in mem.DescendantNodes().OfType<IdentifierNameSyntax>().Where(i => Regex.IsMatch(i.Identifier.Text, @"^(obj|ray|num|real)\d+$")))
        {
            declared ??= mem.DescendantNodes().OfType<VariableDeclaratorSyntax>().Select(v => v.Identifier.Text).Concat(mem.DescendantNodes().OfType<ParameterSyntax>().Select(v => v.Identifier.Text)).ToHashSet();
            if (declared.Contains(id.Identifier.Text) || id.Ancestors().Any(map.ContainsKey) || id.Parent is PrefixUnaryExpressionSyntax) continue;
            string n = id.Identifier.Text; var par = id.Parent; ITypeSymbol want = null; bool any = false;
            if (par is AssignmentExpressionSyntax a && a.Right == id) want = model.GetTypeInfo(a.Left).Type;
            else if (par is EqualsValueClauseSyntax { Parent.Parent: VariableDeclarationSyntax vd }) { if (vd.Type.ToString() is "object" or "var") any = true; else want = model.GetTypeInfo(vd.Type).Type; }
            else if (par is ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax ci } ar && model.GetSymbolInfo(ci) is var si && (si.Symbol ?? si.CandidateSymbols.FirstOrDefault()) is IMethodSymbol ms && ci.ArgumentList.Arguments.IndexOf(ar) is var ix && ix < ms.Parameters.Length) want = ms.Parameters[ix].Type;
            else continue;
            if (!any && Vec(want) == null && want?.SpecialType != SpecialType.System_Single && !(want is { IsValueType: true, TypeKind: TypeKind.Struct } && !Num(want))) continue;
            if (id.FirstAncestorOrSelf<StatementSyntax>() is not { Parent: BlockSyntax b } st) continue;
            int at = b.Statements.IndexOf(st);
            for (int k = at - 1, seen = 0; k >= 0 && seen < 12; k--, seen++)
            {
                var p = b.Statements[k]; ExpressionSyntax rhs = null; string v = null;
                if (p is LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } pv } && pv[0].Initializer != null) { rhs = pv[0].Initializer.Value; v = pv[0].Identifier.Text; }
                else if (p is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax pa }) { rhs = pa.Right; v = pa.Left.ToString(); if (v.StartsWith(n)) break; }
                else if (p is IfStatementSyntax or BlockSyntax && !p.ToString().Contains(n) && !Regex.IsMatch(p.ToString(), @"^if \([\w.]+ == null\)\s*\{\s*(throw|goto)")) break;
                else if (p is LabeledStatementSyntax or WhileStatementSyntax or ForStatementSyntax or DoStatementSyntax) break;
                if (rhs == null) continue;
                var core = rhs is CastExpressionSyntax ce ? ce.Expression : rhs;
                bool call = core is InvocationExpressionSyntax || core is MemberAccessExpressionSyntax && model.GetSymbolInfo(core).Symbol is IPropertySymbol ps && !(ps.IsStatic && ps.ContainingType.ToString() == ps.Type.ToString());   // Vector3.zero etc. are plain reads
                if (!call) continue;
                var rt = model.GetTypeInfo(rhs).Type; if (rt is not { TypeKind: TypeKind.Struct } || Num(rt) || rt.SpecialType == SpecialType.System_Boolean) continue;
                if (any || SymbolEqualityComparer.Default.Equals(rt, want)) { map[id] = E(v); Hits++; }
                else if (want?.SpecialType == SpecialType.System_Single && Vec(rt) is { } vt) { map[id] = E($"{v}.{(vt.EndsWith("Color") ? "r" : "x")}"); Hits++; }
                break;
            }
        }
    }
    public static int BaseCalls, Hits, Lanes, Elements;

    static readonly Regex Elem = new(@"^\((?:\((\w+)\*\)\()?\(byte\*\)__addr\((.+?)\) \+ (.+)\*([1248]) \+ 0x20\)?\)$");
    /// <summary>`((T*)((byte*)__addr(array) + i*8 + 0x20))[0]` is `array[i]`.</summary>
    public static ExpressionSyntax Element(ElementAccessExpressionSyntax ea, SemanticModel model)
    {
        if (ea.ArgumentList.Arguments.Count != 1 || ea.ArgumentList.Arguments[0].ToString() != "0") return null;
        var m = Elem.Match(ea.Expression.ToString()); if (!m.Success) return null;
        var inv = ea.Expression.DescendantNodes().OfType<InvocationExpressionSyntax>().FirstOrDefault(i => i.Expression.ToString() == "__addr"); if (inv == null) return null;
        var target = inv.ArgumentList.Arguments[0].Expression; if (target.ToString() != m.Groups[2].Value) return null;
        if (model.GetTypeInfo(target).Type is not IArrayTypeSymbol { Rank: 1 } at) return null;
        int size = int.Parse(m.Groups[4].Value), have = at.ElementType.IsReferenceType ? 8 : at.ElementType.SpecialType switch { SpecialType.System_Int32 or SpecialType.System_Single or SpecialType.System_UInt32 => 4, SpecialType.System_Boolean or SpecialType.System_Byte => 1, SpecialType.System_Int64 or SpecialType.System_Double => 8, _ => at.ElementType.TypeKind == TypeKind.Enum ? 4 : 0 };
        if (size != have) return null;
        Elements++; return E($"{target}[{m.Groups[3].Value}]");
    }

    static bool IsV3(ITypeSymbol t) => Vec(t) is { } v && !v.EndsWith("Quaternion");
    /// <summary>`a * b.x` where b is a float: the lane belongs to the whole printed expression.</summary>
    public static (SyntaxNode, SyntaxNode) ScalarLane(Diagnostic e, SyntaxNode node, SemanticModel model)
    {
        if (e.Id == "CS0029" && e.GetMessage().Contains("'System.Reflection.MethodInfo' to 'System.IntPtr'") && node.AncestorsAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(x => x.Span == e.Location.SourceSpan) is { } mi) return (mi, E("default"));
        if (e.Id is "CS1503" or "CS0029" && node.AncestorsAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(x => x.Span == e.Location.SourceSpan) is { } bad)
        {
            if (e.GetMessage().Contains("from 'long' to") || e.GetMessage().Contains("type 'long' to"))
                { if (bad is ElementAccessExpressionSyntax be && Element(be, model) is { } fixedEl) return (bad, fixedEl); }
            else if (Regex.Match(e.GetMessage(), "'float' to '(UnityEngine.(?:Vector3|Color))'") is { Success: true } vm3)
            {
                if (bad is IdentifierNameSyntax bi && Source(bi, vm3.Groups[1].Value, model) is { } src) { Lanes++; return (bad, E(src)); }
                // `v = c; v.y = c; v.z = c;`
                if (bad.Parent is AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax { Parent: BlockSyntax ab } asg } aa && aa.Right == bad && vm3.Groups[1].Value.EndsWith("Vector3"))
                {
                    var next = ab.Statements.Skip(ab.Statements.IndexOf(asg) + 1).Take(4).Select(x => x.ToString()).ToList();
                    if (next.Any(x => x.StartsWith(aa.Left + ".y =")) && next.Any(x => x.StartsWith(aa.Left + ".z ="))) return (aa.Left, E(aa.Left + ".x"));
                }
            }
        }
        if (e.Id != "CS1061" || node.FirstAncestorOrSelf<MemberAccessExpressionSyntax>(x => x.Name.Span == e.Location.SourceSpan) is not { } ma || ma.Name.ToString() is not ("x" or "y" or "z" or "r" or "g" or "b" or "a")) return default;
        if (model.GetTypeInfo(ma.Expression).Type?.SpecialType != SpecialType.System_Single) return default;
        string lane = ma.Name.ToString();
        SyntaxNode top = null; ExpressionSyntax cur = ma; bool vec = false; string text = ma.Expression.ToString();
        for (; ; )
        {
            var par = cur.Parent; var q = par as BinaryExpressionSyntax;
            if (q == null || q.Right != cur) break;
            var lt = model.GetTypeInfo(q.Left).Type; bool lv = IsV3(lt), ln = lt?.SpecialType == SpecialType.System_Single;
            var k = q.Kind();
            if (!lv && !ln) break;
            if (k is SyntaxKind.AddExpression or SyntaxKind.SubtractExpression && lv != vec) break;
            if (k is not (SyntaxKind.AddExpression or SyntaxKind.SubtractExpression or SyntaxKind.MultiplyExpression or SyntaxKind.DivideExpression) || lv && vec) break;
            text = $"{q.Left} {q.OperatorToken.Text} {text}"; cur = q; vec |= lv;
            if (vec) top = q;
        }
        if (top != null) { Lanes++; var r = Rebuild((ExpressionSyntax)top, ma); return (top, E($"({r}).{lane}")); }
        // no vector anywhere: a scalar register is its own first lane
        if (lane is "x" or "r") { Lanes++; return (ma, ma.Expression); }
        return default;
    }
    /// <summary>The one vector whose first lane every definition of this float copies, if it is not written in between.</summary>
    static string Source(IdentifierNameSyntax use, string type, SemanticModel model)
    {
        var mem = use.Ancestors().FirstOrDefault(n => n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax); if (mem == null) return null;
        string lane = type.EndsWith("Color") ? "r" : "x", found = null; int at = 0; var seen = new HashSet<string>(); var todo = new Queue<string>(); todo.Enqueue(use.Identifier.Text);
        while (todo.Count > 0)
        {
            string n = todo.Dequeue(); if (!seen.Add(n)) continue; if (seen.Count > 5) return null;
            var defs = mem.DescendantNodes().OfType<VariableDeclaratorSyntax>().Where(v => v.Identifier.Text == n && v.Initializer != null).Select(v => v.Initializer.Value)
                .Concat(mem.DescendantNodes().OfType<AssignmentExpressionSyntax>().Where(a => a.Left.ToString() == n).Select(a => a.IsKind(SyntaxKind.SimpleAssignmentExpression) ? a.Right : null)).ToList();
            if (defs.Count == 0) return null;
            foreach (var d in defs)
            {
                if (d is IdentifierNameSyntax di) { todo.Enqueue(di.Identifier.Text); continue; }
                if (d is not MemberAccessExpressionSyntax ma || ma.Name.ToString() != lane || model.GetTypeInfo(ma.Expression).Type?.ToString() != type) return null;
                if (found != null && found != ma.Expression.ToString()) return null;
                found = ma.Expression.ToString(); at = System.Math.Max(at, ma.SpanStart);
            }
        }
        if (found == null || at > use.SpanStart || !Regex.IsMatch(found, @"^\w+$")) return null;
        if (mem.DescendantNodes().OfType<AssignmentExpressionSyntax>().Any(a => a.SpanStart > at && a.SpanStart < use.SpanStart && Regex.IsMatch(a.Left.ToString(), "^" + found + @"\b"))) return null;
        return model.LookupSymbols(use.SpanStart, name: found).Length > 0 ? found : null;
    }
    static string Rebuild(ExpressionSyntax top, MemberAccessExpressionSyntax ma) => top.ReplaceNode(ma, ma.Expression.WithTriviaFrom(ma)).ToString();

    /// <summary>`new T()` for a class whose constructor was inlined: the fields are assigned right after.</summary>
    public static (SyntaxNode, SyntaxNode) InlinedCtor(Diagnostic e, SyntaxNode node, SemanticModel model)
    {
        if (e.Id != "CS7036" || node.FirstAncestorOrSelf<ObjectCreationExpressionSyntax>() is not { ArgumentList.Arguments.Count: 0 } oc) return default;
        if (oc.Parent is not EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax v } || v.Parent.Parent is not LocalDeclarationStatementSyntax { Parent: BlockSyntax b } st) return default;
        int i = b.Statements.IndexOf(st); string n = v.Identifier.Text;
        if (!b.Statements.Skip(i + 1).Take(3).Any(s => s.ToString().StartsWith(n + ".") && s is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax })) return default;
        if (model.GetTypeInfo(oc).Type is not INamedTypeSymbol { IsReferenceType: true } nt || nt.DeclaringSyntaxReferences.Length == 0) return default;
        string t = nt.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        return (oc, E($"({t})System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof({t}))"));
    }
}
