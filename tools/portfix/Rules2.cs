using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>Repairs driven by a compiler error; run before Rules.Fix.</summary>
static class Rules2
{
    public static int FloatBitsFixed, VCalls;
    static readonly Regex Real = new(@"^real(\d+)$");
    static ExpressionSyntax E(string s) => SyntaxFactory.ParseExpression(s);
    static SyntaxNode Member(SyntaxNode n) => n.AncestorsAndSelf().FirstOrDefault(x => x is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax);
    static LocalDeclarationStatementSyntax Decl(ISymbol l) => l is ILocalSymbol { DeclaringSyntaxReferences.Length: 1 } && l.DeclaringSyntaxReferences[0].GetSyntax().Parent?.Parent is LocalDeclarationStatementSyntax d && d.Declaration.Variables.Count == 1 ? d : null;

    public static (SyntaxNode old, SyntaxNode neu) Fix(Diagnostic e, SyntaxNode node, SemanticModel model)
    {
        string msg = e.GetMessage();
        var ex = node.AncestorsAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(x => x.Span == e.Location.SourceSpan) ?? (node as ArgumentSyntax)?.Expression;

        // float bits kept in an int-typed stack slot: the slot is a float. (A real conversion prints as a range check.)
        if (e.Id == "CS0266" && msg.Contains("type 'float' to 'int'") && ex != null)
        {
            if (ex.Parent is AssignmentExpressionSyntax { Left: IdentifierNameSyntax il } ia && ia.Right == ex && Decl(model.GetSymbolInfo(il).Symbol) is { } idl && idl.Declaration.Type.ToString() == "int")
                return (idl.Declaration.Type, SyntaxFactory.ParseTypeName("float"));
            if (ex.Parent is EqualsValueClauseSyntax { Parent.Parent: VariableDeclarationSyntax vd0 } && vd0.Type.ToString() == "int") return (vd0.Type, SyntaxFactory.ParseTypeName("float"));
        }
        if (e.Id is "CS1503" or "CS0029" or "CS0266" && ex != null)
        {
            var ft = model.GetTypeInfo(ex).Type; var tt0 = e.Id == "CS1503" ? null : model.GetTypeInfo(ex).ConvertedType;
            if (e.Id == "CS1503" && ex.Parent is ArgumentSyntax ca && ca.RefKindKeyword.IsKind(SyntaxKind.None) && ca.Parent.Parent is ExpressionSyntax call0)
            {   // the parameter type: from the only candidate, or the only overload/indexer with this many arguments
                var si = model.GetSymbolInfo(call0); int ix = ((BaseArgumentListSyntax)ca.Parent).Arguments.IndexOf(ca), cnt = ((BaseArgumentListSyntax)ca.Parent).Arguments.Count;
                var cs = si.CandidateSymbols.Where(c => c is IMethodSymbol m0 && m0.Parameters.Length == cnt || c is IPropertySymbol p0 && p0.Parameters.Length == cnt).ToList();
                if (cs.Count == 1) tt0 = cs[0] is IMethodSymbol m1 ? m1.Parameters[ix].Type : ((IPropertySymbol)cs[0]).Parameters[ix].Type;
            }
            if (ft != null && tt0 != null)
            {
                string full = tt0.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                if (tt0.TypeKind == TypeKind.Enum && ft.SpecialType is SpecialType.System_Int32 or SpecialType.System_Byte or SpecialType.System_Int64 or SpecialType.System_UInt32) return (ex, E($"(({full})({ex}))"));
                if (tt0.SpecialType == SpecialType.System_Boolean && ft.SpecialType is SpecialType.System_Byte or SpecialType.System_Int32 && ex is not LiteralExpressionSyntax) return (ex, E($"(({ex}) != 0)"));
                if (tt0.SpecialType == SpecialType.System_Byte && ft.SpecialType == SpecialType.System_Boolean) return (ex, E($"(({ex}) ? (byte)1 : (byte)0)"));
                if (tt0.IsReferenceType && ex is LiteralExpressionSyntax { Token.Text: "0" or "0L" or "0f" }) return (ex, E("null"));
                // the enumerator's `_current` lane printed as the enumerator
                if (ft.Name == "Enumerator" && ft.GetMembers("Current").OfType<IPropertySymbol>().FirstOrDefault(q => q.ExplicitInterfaceImplementations.Length == 0) is { } cp && SymbolEqualityComparer.Default.Equals(cp.Type, tt0))
                {
                    if (ex is IdentifierNameSyntax en && Member(node) is { } em && em.DescendantNodes().OfType<VariableDeclaratorSyntax>().FirstOrDefault(v => v.Initializer?.Value.ToString() == en.ToString() && v.Parent.Parent is LocalDeclarationStatementSyntax) is { } al2) return (ex, E(al2.Identifier.Text + ".Current"));
                    return (ex, E($"{ex}.Current"));
                }
            }
        }
        // `reference == 0`
        if (e.Id == "CS0019" && node.AncestorsAndSelf().OfType<BinaryExpressionSyntax>().FirstOrDefault(b => b.Span == e.Location.SourceSpan) is { RawKind: (int)SyntaxKind.EqualsExpression or (int)SyntaxKind.NotEqualsExpression } cmp && cmp.Right.ToString() is "0" or "0L" && model.GetTypeInfo(((BinaryExpressionSyntax)node.AncestorsAndSelf().OfType<BinaryExpressionSyntax>().First(b => b.Span == e.Location.SourceSpan)).Left).Type is { } lt0)
        {
            var c1 = node.AncestorsAndSelf().OfType<BinaryExpressionSyntax>().First(b => b.Span == e.Location.SourceSpan);
            if (lt0.IsReferenceType) return (c1.Right, E("null"));
            if (lt0.SpecialType == SpecialType.System_Boolean) return (c1.Right, E("false"));
        }
        // an argument whose value the lifter lost (`_`): the float computed just before and never used
        if (e.Id == "CS0103" && msg.Contains("'_'") && node.FirstAncestorOrSelf<StatementSyntax>() is { Parent: BlockSyntax ub } us && Member(node) is { } um)
        {
            foreach (var p in ub.Statements.Take(ub.Statements.IndexOf(us)).Reverse().Take(4))
                if (p is LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } pv } pd && pd.Declaration.Type.ToString() == "float")
                    return um.DescendantNodes().OfType<IdentifierNameSyntax>().Any(i => i.Identifier.Text == pv[0].Identifier.Text) ? default : (node, E(pv[0].Identifier.Text));
        }
        if (e.Id is "CS1503" or "CS0029" && ex is IdentifierNameSyntax vi && Regex.IsMatch(msg, "from '(object|float)' to 'UnityEngine.Vector3'") && ex.FirstAncestorOrSelf<StatementSyntax>() is { } vs && Member(node) is { } vm)
        {
            // `&v` seen as an object: `object o = v;` or `object o = v.x;` with the other two lanes copied unchanged
            if (Decl(model.GetSymbolInfo(vi).Symbol) is { } vod && vod.Declaration.Type.ToString() is "object" or "var" && vod.Declaration.Variables[0].Initializer?.Value is { } oi)
            {
                if (model.GetTypeInfo(oi).Type?.ToString() == "UnityEngine.Vector3" && oi is IdentifierNameSyntax) return (ex, E(oi.ToString()));
                if (oi is MemberAccessExpressionSyntax { Name.Identifier.Text: "x" } vma && model.GetTypeInfo(vma.Expression).Type?.ToString() == "UnityEngine.Vector3")
                {
                    string between = string.Join("\n", vm.DescendantNodes().OfType<StatementSyntax>().Where(x => x is LocalDeclarationStatementSyntax or ExpressionStatementSyntax && x.SpanStart > vod.Parent.SpanStart && x.SpanStart < vs.SpanStart).Select(x => x.ToString()));
                    string w = Regex.Escape(vma.Expression.ToString());
                    if (Regex.IsMatch(between, w + @"\.y\b") && Regex.IsMatch(between, w + @"\.z\b") && !Regex.IsMatch(between, @"= -?0(\.0)?f?;")) return (ex, E(vma.Expression.ToString()));
                }
            }
            // three neighbouring float slots written just before the call
            if (Real.Match(vi.Identifier.Text) is { Success: true } rm && vs.Parent is BlockSyntax rb)
            {
                int n = int.Parse(rm.Groups[1].Value); string ry = "real" + (n + 1), rz = "real" + (n + 2);
                var prev = rb.Statements.Take(rb.Statements.IndexOf(vs)).Reverse().Take(14).Select(x => x.ToString()).ToList();
                bool W(string v) => prev.Any(x => Regex.IsMatch(x, @"^(float )?" + v + " = "));
                if (W(vi.Identifier.Text) && W(ry) && W(rz) && model.LookupSymbols(vi.SpanStart, name: ry).Length > 0 && model.LookupSymbols(vi.SpanStart, name: rz).Length > 0)
                    return (ex, E($"new Vector3({vi.Identifier.Text}, {ry}, {rz})"));
            }
        }
        // `long x = 0; F(out x)`: the lifter types every out slot as long
        if (e.Id == "CS1503" && node.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault() is { RefKindKeyword.RawKind: (int)SyntaxKind.OutKeyword, Expression: IdentifierNameSyntax ox } && Regex.Match(e.GetMessage(), @"from 'out ([^']+)' to 'out ([^']+)'") is { Success: true } om
            && model.GetSymbolInfo(ox).Symbol is ILocalSymbol ol && ol.DeclaringSyntaxReferences[0].GetSyntax().Parent.Parent is LocalDeclarationStatementSyntax od && od.Declaration.Variables.Count == 1
            && (od.Declaration.Variables[0].Initializer == null || od.Declaration.Variables[0].Initializer.Value.ToString() is "0" or "0L" or "null" or "0f"))
            return (od, SyntaxFactory.ParseStatement($"{om.Groups[2].Value} {ol.Name} = default;"));
        // zeroing a struct slot
        if (e.Id == "CS0029" && Regex.IsMatch(e.GetMessage(), @"from '(float|int|long)' to '") && node.AncestorsAndSelf().OfType<ExpressionSyntax>().LastOrDefault(x => x.Span == node.Span) is LiteralExpressionSyntax { Token.Text: "0f" or "0" or "0L" or "0.0f" } z)
            return (z, SyntaxFactory.ParseExpression("default"));
        if (e.Id is "CS1503" or "CS0029" && Regex.IsMatch(e.GetMessage(), "from 'int' to 'bool'") && node.AncestorsAndSelf().OfType<LiteralExpressionSyntax>().FirstOrDefault() is { Token.Text: "0" or "1" } bl)
            return (bl, SyntaxFactory.ParseExpression(bl.Token.Text == "1" ? "true" : "false"));
        // `sub_x(target, args..., Type<T>.Method)`: generic virtual/interface call thunk, the last argument names the method
        if (e.Id == "CS1503" && e.GetMessage().Contains("from 'method group' to 'object'") && node.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().FirstOrDefault(i => i.Expression is IdentifierNameSyntax f && f.Identifier.Text.StartsWith("sub_")) is { } th
            && th.ArgumentList.Arguments.Count >= 2 && th.ArgumentList.Arguments[^1].Expression is MemberAccessExpressionSyntax { Name: var mnm } && !th.ArgumentList.Arguments.Any(x => x.ToString().StartsWith("&")))
        {
            var ar = th.ArgumentList.Arguments; string n1 = mnm.ToString(), tg = ar[0].ToString(), rs = string.Join(", ", ar.Skip(1).Take(ar.Count - 2));
            var tt = model.GetTypeInfo(ar[0].Expression).Type; if (tt == null) return default;
            string call = n1 == "get_Item" ? $"{tg}[{rs}]" : n1.StartsWith("get_") ? $"{tg}.{n1[4..]}" : $"{tg}.{n1}({rs})";
            bool isVoid = Rules.Chain(tt).Concat(tt.AllInterfaces).SelectMany(q => q.GetMembers(n1)).OfType<IMethodSymbol>().FirstOrDefault(q => q.Parameters.Length == ar.Count - 2)?.ReturnsVoid ?? false;
            if (isVoid && th.FirstAncestorOrSelf<LocalDeclarationStatementSyntax>() is { } vd && vd.Declaration.Variables.Count == 1)
                return (vd, SyntaxFactory.ParseStatement($"object {vd.Declaration.Variables[0].Identifier.Text} = global::WebPort.Raw.Do(() => {call});"));
            return (th, SyntaxFactory.ParseExpression(call));
        }
        return default;
    }
}
