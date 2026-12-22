using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Rebuilds foreach loops. IL2CPP keeps an enumerator and its `_current` in one stack struct, and the lifter shows
/// each lane as a separate copy: `E e2 = e1; object cur = e1;`. `cur` never changes after that, so the loop would
/// compile and see one stale item. Every read of such a lane becomes `e2.Current` (or .Key / .Value).
/// </summary>
static class Loops
{
    public static int Fixed, Native, Skipped;
    static readonly Regex Temp = new(@"^(obj|num|real|text|flag)\d+$");
    static ExpressionSyntax E(string s) => SyntaxFactory.ParseExpression(s);

    static (string name, ExpressionSyntax rhs) Assign(StatementSyntax s) => s switch
    {
        LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } v } when v[0].Initializer != null => (v[0].Identifier.Text, v[0].Initializer.Value),
        ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax { Left: IdentifierNameSyntax l } a } => (l.Identifier.Text, a.Right),
        _ => (null, null)
    };

    public static SyntaxNode Run(SyntaxNode root)
    {
        var map = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var m in root.DescendantNodes().Where(n => n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax)) Method(m, map);
        // drop replacements nested in a replaced node
        foreach (var k in map.Keys.ToList()) if (k.Ancestors().Any(map.ContainsKey)) map.Remove(k);
        return map.Count == 0 ? null : root.ReplaceNodes(map.Keys, (o, _) => map[o].WithTriviaFrom(o));
    }

    static void Method(SyntaxNode m, Dictionary<SyntaxNode, SyntaxNode> map)
    {
        var ids = m.DescendantNodes().OfType<IdentifierNameSyntax>().Where(i => !(i.Parent is MemberAccessExpressionSyntax p && p.Name == i)).ToList();
        var declared = m.DescendantNodes().Select(n => n switch { VariableDeclaratorSyntax v => v.Identifier.Text, ParameterSyntax p => p.Identifier.Text, SingleVariableDesignationSyntax d => d.Identifier.Text, _ => null }).Where(x => x != null).ToHashSet();
        var moved = m.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(i => i.Expression is MemberAccessExpressionSyntax { Name.Identifier.Text: "MoveNext", Expression: IdentifierNameSyntax }).Select(i => ((MemberAccessExpressionSyntax)i.Expression).Expression.ToString()).ToHashSet();
        int serial = 0;
        foreach (var s in m.DescendantNodes().OfType<StatementSyntax>().ToList())
        {
            if (s.Parent is not BlockSyntax block) continue;
            var (a, rhs) = Assign(s); if (a == null) continue;
            var rest = block.Statements.Skip(block.Statements.IndexOf(s) + 1).ToList();
            var setup = rest.TakeWhile(x => x is not (TryStatementSyntax or WhileStatementSyntax)).ToList();
            var loop = rest.Skip(setup.Count).FirstOrDefault(); if (loop == null) continue;

            string e = null, cur = null, val = null; bool isDict = false; var aliases = new List<StatementSyntax>();
            if (s is LocalDeclarationStatementSyntax ld && Regex.IsMatch(ld.Declaration.Type.ToString(), @"\.Enumerator$") && rhs is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "GetEnumerator" } })
            {
                foreach (var x in setup)
                {
                    var (t, r) = Assign(x); if (t == null || r.ToString() != a) continue;
                    if (moved.Contains(t)) e = t; else aliases.Add(x);
                }
                e ??= moved.Contains(a) ? a : null; if (e == null) continue;
                isDict = Regex.IsMatch(ld.Declaration.Type.ToString(), @"^(?:[\w.]+\.)?Dictionary<.*>\.Enumerator$") && !ld.Declaration.Type.ToString().EndsWith("Collection.Enumerator");
            }
            else if (rhs is InvocationExpressionSyntax { Expression: IdentifierNameSyntax nf } nat && nat.ArgumentList.Arguments.Count == 1 && nat.ArgumentList.Arguments[0].ToString().StartsWith("&"))
            {
                // shared generic bodies: ValueCollection / KeyCollection / List<enum> .GetEnumerator(out ret); the receiver is lost in the lift
                string fn = nf.Identifier.Text, ret = nat.ArgumentList.Arguments[0].ToString()[1..], coll = null;
                if (fn is not ("sub_180aebe00" or "sub_180aebe40" or "sub_18115dc70")) continue;
                var guard = s.Ancestors().OfType<IfStatementSyntax>().Select(i => i.Condition).OfType<BinaryExpressionSyntax>().FirstOrDefault(b => b.Right.ToString() == "null")?.Left.ToString();
                if (guard == null) { Skipped++; continue; }
                if (fn == "sub_18115dc70") coll = guard;
                else
                {
                    string get = fn == "sub_180aebe00" ? "sub_180d51320" : "sub_180d51280";
                    var src = m.DescendantNodes().OfType<StatementSyntax>().Where(x => x.SpanStart < s.SpanStart).Select(Assign).LastOrDefault(x => x.name == guard);
                    if (src.rhs is InvocationExpressionSyntax gi && gi.Expression.ToString() == get) coll = gi.ArgumentList.Arguments[0] + (fn == "sub_180aebe00" ? ".Values" : ".Keys");
                    else if (src.rhs != null && Regex.IsMatch(src.rhs.ToString(), @"\.(Values|Keys)$")) coll = src.rhs.ToString();
                }
                if (coll == null) { Skipped++; continue; }
                e = $"__e{s.SpanStart}_{serial++}"; string slot = null;
                foreach (var x in setup)
                {
                    var (t, r) = Assign(x); if (t == null) continue;
                    if (r.ToString() == ret && slot == null) { slot = t; map[x] = SyntaxFactory.EmptyStatement(); }
                    else if (r is IdentifierNameSyntax u && Temp.IsMatch(u.ToString()) && !declared.Contains(u.ToString())) aliases.Add(x);
                }
                if (slot == null) { Skipped++; continue; }
                map[s] = SyntaxFactory.ParseStatement($"var {e} = {coll}.GetEnumerator();");
                foreach (var c in loop.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(c => c.Expression is IdentifierNameSyntax f && f.Identifier.Text.StartsWith("sub_") && c.ArgumentList.Arguments.Count == 1 && c.ArgumentList.Arguments[0].ToString() == "&" + slot))
                    map[c] = E($"{e}.MoveNext()");
                Native++;
            }
            else continue;

            cur = isDict ? $"{e}.Current.Key" : $"{e}.Current"; val = isDict ? $"{e}.Current.Value" : null;
            foreach (var x in aliases)
            {
                string d = Assign(x).name;
                var writes = m.DescendantNodes().OfType<AssignmentExpressionSyntax>().Where(w => w.Left.ToString() == d && w.SpanStart > x.Span.End).Select(w => w.SpanStart).ToList();
                if (writes.Any(w => loop.Span.Contains(w))) { Skipped++; continue; }
                int end = writes.Count == 0 ? int.MaxValue : writes.Min();
                foreach (var i in ids.Where(i => i.Identifier.Text == d && i.SpanStart > x.Span.End && i.SpanStart < end)) map.TryAdd(i, E(cur));
                bool later = writes.Count > 0 && x is LocalDeclarationStatementSyntax;
                map[x] = later ? SyntaxFactory.ParseStatement($"{((LocalDeclarationStatementSyntax)x).Declaration.Type} {d};") : SyntaxFactory.EmptyStatement();
            }
            var inLoop = ids.Where(i => loop.Span.Contains(i.SpanStart)).ToList();
            if (a != e && aliases.Count == 0) foreach (var i in inLoop.Where(i => i.Identifier.Text == a)) map.TryAdd(i, E(cur));
            var undeclared = inLoop.Where(i => Temp.IsMatch(i.Identifier.Text) && !declared.Contains(i.Identifier.Text)).ToList();
            if (undeclared.Select(i => i.Identifier.Text).Distinct().Count() == 1 && (val != null || aliases.Count == 0))
                foreach (var i in undeclared) map.TryAdd(i, E(val ?? cur));
            Fixed++;
        }
        // the exception funclet: `object p = &e; ... catch { p.Dispose(); if (n != 0) throw; }`
        foreach (var x in m.DescendantNodes().OfType<StatementSyntax>().ToList())
        {
            var (p, r) = Assign(x);
            if (p == null || r is not PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } ad || ad.Operand is not IdentifierNameSyntax) continue;
            var calls = m.DescendantNodes().OfType<ExpressionStatementSyntax>().Where(c => c.ToString() == p + ".Dispose();").ToList();
            if (calls.Count == 0 && ids.Any(i => i.Identifier.Text == p && i.SpanStart > x.Span.End)) continue;
            foreach (var c in calls) map.TryAdd(c, SyntaxFactory.EmptyStatement());
            if (x is LocalDeclarationStatementSyntax) map.TryAdd(x, SyntaxFactory.ParseStatement($"object {p} = null;")); else map.TryAdd(x, SyntaxFactory.EmptyStatement());
        }
    }
}
