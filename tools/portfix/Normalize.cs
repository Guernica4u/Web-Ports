// Syntax-only rewrites: each one replaces an IL2CPP runtime idiom with the C# it came from.
// Addresses are for Megabonk's GameAssembly.dll and were identified by disassembly.
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

static class Pre
{
    const string RAW = "global::WebPort.Raw.";
    static readonly (Regex, string)[] R =
    {
        // class-init flag: the runtime runs static constructors itself
        (new(@"typeof\([^()]*(?:\([^()]*\)[^()]*)*\)\.initialized\b"), "1"),
        // castclass / isinst on the class hierarchy table
        (new(@"\(\(long\*\)\(\(byte\*\)__addr\(([\w.]+)\.typeHierarchy\) \+ (?:unchecked\(\(byte\)\()?(typeof\([^()]*\))\.typeHierarchyDepth\)?\)?\*8 - 0x8\)\)\[0\]"), RAW + "HierAt($1, $2)"),
        (new(@"\(\(byte\*\)__addr\(([\w.]+)\.typeHierarchy\) \+ (?:unchecked\(\(byte\)\()?(typeof\([^()]*\))\.typeHierarchyDepth\)?\)?\*8 - 0x8\)\[0\]"), RAW + "HierAt($1, $2)"),
        (new(@"\blong (\w+ = global::WebPort\.Raw\.HierAt)"), "System.Type $1"),
        (new(@"\bobject (\w+ = [\w.]+\.getClass\(\)\.typeHierarchy;)"), "System.Type $1"),
        (new(@"\.getClass\(\)"), ".GetType()"),
        (new(@"(typeof\([^()]*\)|[\w.]+(?:\(\))?)\.typeHierarchyDepth\b"), RAW + "Depth($1)"),
        (new(@"\.typeHierarchy\b"), ""),
        // unbox: element_class compare, then a read of the payload
        (new(@"\(\(byte\*\)__addr\(\(\(byte\*\)__addr\((\w+)\) \+ 0x0\)\[0\]\) \+ 0x40\)\[0\]"), RAW + "ElemClass($1)"),
        (new(@"\(\(byte\*\)__addr\((\w+)\.GetType\(\)\) \+ 0x40\)\[0\]"), RAW + "ElemClass($1)"),
        (new(@"\(\(byte\*\)(typeof\([^()]*\)) \+ 0x40\)\[0\]"), RAW + "ElemClass($1)"),
        (new(@"\bil2cpp_object_unbox\("), "(object)("),
        // array covariance check on store
        (new(@"\bobject (\w+) = sub_180268b40\(([\w.]+), [^;]*\);"), "object $1 = $2;"),
        (new(@"\bthrow;\s*throw \w+;"), "throw new System.ArrayTypeMismatchException();"),
        // delegate invocation through invoke_impl
        (new(@"(?:object \w+ = )?\(\(byte\*\)__addr\(([\w.]+)\) \+ 0x18\)\[0\]\(\)\(\1\.method_code(?:, (.*?))?, \1\.Method(?:, [^;]*)?\);"), "$1.Invoke($2);"),
        (new(@"\bobject (\w+) = (?:List|Dictionary|Queue|Stack|HashSet|LinkedList)<[^;()]*>\.\w+;"), "object $1 = null;"),
        // Enumerable.ToList(dictionary.Values / .Keys)
        (new(@"IEnumerable<TSource> (\w+) = \(IEnumerable<TSource>\)sub_180d51320(?:/\*[^*]*\*/)?\(([\w.]+)\);"), "var $1 = $2.Values;"),
        (new(@"IEnumerable<TSource> (\w+) = \(IEnumerable<TSource>\)sub_180d51280(?:/\*[^*]*\*/)?\(([\w.]+)\);"), "var $1 = $2.Keys;"),
        (new(@"List<Int32Enum> (\w+) = Enumerable\.ToList<Int32Enum>\("), "var $1 = Enumerable.ToList("),
        (new(@"\bEnumerable\.ToList<[\w.]+>\((enumerable\d+)\)"), "Enumerable.ToList($1)"),
        (new(@"\bobject (\w+) = \((\w+) = global::WebPort\.Raw\.Normalized"), "Vector3 $1 = ($2 = global::WebPort.Raw.Normalized"),
        (new(@"\.AddWithResize\("), ".Add("),                       // the grow path of an inlined List.Add
        (new(@"\bil2cpp_value_box\([^,()]*(?:\([^()]*\))?[^,()]*, &(\w+)\)"), "(object)($1)"),
        (new(@"(?m)^\s*data_[0-9a-f]+ = 1;"), ""),                 // "metadata initialised" flags
        (new(@"\bdata_18317[12][0-9a-f]{3} == 0\b"), "false"),
        (new(@"\bdata_18317[12][0-9a-f]{3} != 0\b"), "true"),
        (new(@"\bdata_18317[12][0-9a-f]{3} (==|!=) (flag\d+)\b"), "true $1 $2"),
        (new(@"\bsub_1803311c0\((?:0|null)?\)"), "SaveManager.__field_Instance"),
        (new(@"\(\((\(?\w+\)?)\) & -256\)"), "0"),              // a bool returned in al, upper bits left over
        // class check through the hierarchy table
        (new(@"\blong (num\d+) = \(\(long\*\)\(\(byte\*\)__addr\((.+?)\) \+ \(global::WebPort\.Raw\.Depth\((typeof\([^()]*\))\)\)\*8 - 0x8\)\)\[0\];"), "Type $1 = global::WebPort.Raw.IsA($2, $3);"),
        // `object b = (a = Normalized(v))`: a is the hidden return buffer
        (new(@"(?:object|Vector3) (\w+) = \((obj\d+) = (global::WebPort\.Raw\.Normalized\([^;]*)\);"), "Vector3 $1 = $3; $2 = $1;"),
        (new(@"\bReInput\.iDoaxepFyYCUwmDGjxXRIVvgLboF\b"), "ReInput.isReady"),
        (new(@"\(Int32Enum\)\("), "(int)("),
        (new(@"\bQuaternion\.identityQuaternion\b"), "Quaternion.identity"),
        // exception funclets always rethrow; the lifter guards them with its own "was an exception stored" slot
        (new(@"if \(num\d+ != 0L?\)\s*\{\s*throw;\s*\}"), "throw;"),
        // RaycastHit copied field by field
        (new(@"\bint (\w+) = (\w+)\.m_Collider;"), "int $1 = $2.colliderInstanceID;"),
        (new(@"\b\w+\.m_UV\b"), "default(Vector2)"),
        (new(@"using Rewired\.Utils\.Platforms[\w.]*;"), ""),
        (new(@"/\*shared body, \d+ candidates\*/"), ""),
        (new(@"\bQuaternion\.Internal_FromEulerRad\("), RAW + "FromEulerRad("),
        (new(@"\bQuaternion\.Internal_ToEulerRad\("), RAW + "ToEulerRad("),
        (new(@"\bdata_18262ed70\b"), "Color.white"),
        (new(@"\bdata_18262ed40\b"), "Color.red"),
        (new(@"\bdata_18262ed50\b"), "Color.green"),
        (new(@"\bdata_18262ed30\b"), "Color.black"),
        (new(@"\.add_(\w+)\(([^;]*)\);"), ".$1 += $2;"),
        (new(@"\.remove_(\w+)\(([^;]*)\);"), ".$1 -= $2;"),
    };
    public static string Text(string t)
    {
        foreach (var (rx, to) in R) t = rx.Replace(t, to);
        // the buffer is usually not declared anywhere else
t = Regex.Replace(t, @"(Vector3 (\w+) = global::WebPort\.Raw\.Normalized\([^;]*;) (obj\d+) = \2;", "$1");
        t = Rules3.Text(t);
        return t;
    }

    public static SyntaxNode Syntax(SyntaxNode root) => Throws(new Rw().Visit(root));

    /// <summary>`goto L;` where L only throws becomes the throw; dead stores in front of a null-check throw go away.</summary>
    static SyntaxNode Throws(SyntaxNode root)
    {
        root = CSharpSyntaxTree.ParseText(root.ToFullString(), CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp9)).GetRoot();
        var map = new Dictionary<SyntaxNode, SyntaxNode>();
        foreach (var m in root.DescendantNodes().Where(n => n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax))
        {
            var target = new Dictionary<string, ThrowStatementSyntax>();
            foreach (var l in m.DescendantNodes().OfType<LabeledStatementSyntax>())
            {
                StatementSyntax st = l.Statement; while (st is LabeledStatementSyntax l2) st = l2.Statement;
                if (st is ThrowStatementSyntax { Expression: not null } th) target[l.Identifier.Text] = th;
            }
            foreach (var g in m.DescendantNodes().OfType<GotoStatementSyntax>())
                if (g.Expression != null && target.TryGetValue(g.Expression.ToString(), out var th)) map[g] = th.WithoutTrivia().WithTriviaFrom(g);
        }
        if (map.Count > 0) root = root.ReplaceNodes(map.Keys, (o, _) => map[o]);
        var dead = root.DescendantNodes().OfType<BlockSyntax>().Where(b => b.Parent is IfStatementSyntax or ElseClauseSyntax && b.Statements.Count is > 1 and < 8 && b.Statements[^1] is ThrowStatementSyntax t && t.ToString() == "throw new NullReferenceException();"
            && b.Statements.Take(b.Statements.Count - 1).All(x => x is LocalDeclarationStatementSyntax d && d.Declaration.Variables.All(v => v.Initializer == null || Pure(v.Initializer.Value)) || x is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax { Left: IdentifierNameSyntax } a } && Pure(a.Right))).ToList();
        return dead.Count == 0 ? root : root.ReplaceNodes(dead, (o, _) => o.WithStatements(SyntaxFactory.SingletonList(o.Statements[^1])));
    }
    static bool Pure(ExpressionSyntax e) => e is IdentifierNameSyntax or LiteralExpressionSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax };

    static ExpressionSyntax E(string s) => ParseExpression(s);

    class Rw : CSharpSyntaxRewriter
    {
        static bool IsAbsMask(ExpressionSyntax e) => e.ToString() is "data_18262ed80" or "(float2)(float.NaN, float.NaN)";
        static ExpressionSyntax Strip(ExpressionSyntax e) { while (e is ParenthesizedExpressionSyntax p) e = p.Expression; return e; }

        public override SyntaxNode VisitBinaryExpression(BinaryExpressionSyntax n)
        {
            var r = (BinaryExpressionSyntax)base.VisitBinaryExpression(n);
            if (r.IsKind(SyntaxKind.BitwiseAndExpression) && IsAbsMask(Strip(r.Right))) return E($"{RAW}Abs({r.Left})").WithTriviaFrom(n);
            if (r.IsKind(SyntaxKind.BitwiseAndExpression) && IsAbsMask(Strip(r.Left))) return E($"{RAW}Abs({r.Right})").WithTriviaFrom(n);
            if (r.IsKind(SyntaxKind.ExclusiveOrExpression) && Strip(r.Right).ToString() is "-0.0f" or "-0.0d" or "-0f" or "(float2)(-0.0f, -0.0f)") return E($"(-({r.Left}))").WithTriviaFrom(n);
            return r;
        }

        // address-taken argument, or null for the literal 0
        static string A(ArgumentSyntax a) => a.Expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } p ? p.Operand.ToString() : a.ToString() == "0" ? "null" : a.ToString();

        static string Call(string f, string[] a) => (f, a.Length) switch
        {
            ("sub_1803321e0" or "sub_1822a5c00", _) => "null",
            ("sub_1822d9e90", >= 2) => $"{RAW}SetParent({a[0]}, {a[1]})",
            ("sub_1822d86c0", >= 1) => $"((Transform)(object)({a[0]})).parent",
            ("sub_182287be0", >= 2) => $"((Renderer)(object)({a[0]})).material = (Material)(object)({a[1]})",
            ("sub_182287ac0", >= 2) => $"((Renderer)(object)({a[0]})).materials = (Material[])(object)({a[1]})",
            ("sub_182287900", >= 2) => $"((Renderer)(object)({a[0]})).SetPropertyBlock((MaterialPropertyBlock)(object)({a[1]}))",
            ("sub_1822872d0", >= 2) => $"((Renderer)(object)({a[0]})).GetPropertyBlock((MaterialPropertyBlock)(object)({a[1]}))",
            ("sub_1822874a0", >= 1) => $"((Renderer)(object)({a[0]})).sharedMaterial",
            ("sub_182287150", >= 1) => $"((Renderer)(object)({a[0]})).material",
            ("sub_1822af4f0", >= 2) => $"((MonoBehaviour)(object)({a[0]})).StartCoroutine((System.Collections.IEnumerator)(object)({a[1]}))",
            ("sub_1814478a0", >= 1) => $"({a[0]}).ToString()",
            ("sub_18133a6a0", >= 2) => $"string.Equals({a[0]}, {a[1]})",
            ("sub_1813ebae0", >= 2) => $"ReferenceEquals({a[0]}, {a[1]})",
            ("sub_180001ff0" or "sub_18119c2c0", >= 2) when a[^1].Contains(".Add") => $"{RAW}Add({a[0]}, {a[1]})",
            ("sub_180331070", >= 1) => $"Mathf.RoundToInt({a[0]})",
            ("sub_1802fe2b0", >= 1) => $"System.Math.Floor({a[0]})",
            ("sub_1802fdd20", >= 1) => $"System.Math.Ceiling({a[0]})",
            ("sub_1800021f0", >= 1) => $"System.Math.Round({a[0]})",
            ("sub_180331860", >= 1) => $"{RAW}Magnitude({a[0]})",
            ("sub_1803312c0", >= 2) => $"{RAW}Angle({a[0]}, {a[1]})",
            ("sub_180331420", >= 2) => $"{RAW}Distance({a[0]}, {a[1]})",
            ("sub_180331950", >= 2) => $"{a[0]} = {RAW}Normalized({a[1]})",
            _ => null
        };

        public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax n)
        {
            var r = (InvocationExpressionSyntax)base.VisitInvocationExpression(n);
            if (r.Expression is IdentifierNameSyntax id && id.Identifier.Text.StartsWith("sub_"))
            {
                var c = Call(id.Identifier.Text, r.ArgumentList.Arguments.Select(A).ToArray());
                if (c == null) return r;
                bool stmt = n.Parent is ExpressionStatementSyntax;
                return E(stmt && c != "null" ? c : c == "null" ? c : $"({c})").WithTriviaFrom(n);
            }
            if (r.Expression is MemberAccessExpressionSyntax g)
            {
                var a = r.ArgumentList.Arguments; string gn = g.Name.Identifier.Text; bool stmt = n.Parent is ExpressionStatementSyntax;
                if (gn == "get_Item" && a.Count >= 1) return E($"{g.Expression}[{a[0]}]").WithTriviaFrom(n);
                if (gn == "set_Item" && a.Count >= 2 && stmt) return E($"{g.Expression}[{a[0]}] = {a[1]}").WithTriviaFrom(n);
                if (gn.StartsWith("get_") && a.Count == 0) return E($"{g.Expression}.{gn[4..]}").WithTriviaFrom(n);
                if (gn.StartsWith("set_") && a.Count >= 1 && stmt) return E($"{g.Expression}.{gn[4..]} = {a[0]}").WithTriviaFrom(n);
            }
            if (r.Expression is MemberAccessExpressionSyntax m && m.Name.Identifier.Text.StartsWith("op_"))
            {
                var a = r.ArgumentList.Arguments;
                string op = m.Name.Identifier.Text[3..];
                string sym = op switch { "Equality" => "==", "Inequality" => "!=", "Addition" => "+", "Subtraction" => "-", "Multiply" => "*", "Division" => "/", "LessThan" => "<", "GreaterThan" => ">", "LessThanOrEqual" => "<=", "GreaterThanOrEqual" => ">=", "BitwiseOr" => "|", "BitwiseAnd" => "&", _ => null };
                if (sym != null && a.Count >= 2) return E($"(({a[0]}) {sym} ({a[1]}))").WithTriviaFrom(n);
                if (op == "UnaryNegation" && a.Count >= 1) return E($"(-({a[0]}))").WithTriviaFrom(n);
                if (op == "Implicit" && a.Count >= 1)
                {
                    string t = m.Expression.ToString();
                    // LayerMask/Color/Vector conversions go either way; let the target decide, except LayerMask -> int
                    return E(t.EndsWith("LayerMask") ? $"((int)({a[0]}))" : $"({a[0]})").WithTriviaFrom(n);
                }
            }
            return r;
        }

        public override SyntaxNode VisitExpressionStatement(ExpressionStatementSyntax n)
        {
            var r = (ExpressionStatementSyntax)base.VisitExpressionStatement(n);
            return r.Expression.IsKind(SyntaxKind.NullLiteralExpression) ? Block().WithTriviaFrom(n) : r;
        }

        // `T v = new T(); ctor(v, args);` is how an un-inlined constructor call comes out
        public override SyntaxNode VisitBlock(BlockSyntax n)
        {
            var b = (BlockSyntax)base.VisitBlock(n);
            var s = b.Statements;
            // `T v = new T(); sub_x(v);` is a shared parameterless constructor body: `new` already ran it
            for (int i = 0; i + 1 < s.Count; i++)
                if (s[i] is LocalDeclarationStatementSyntax d0 && d0.Declaration.Variables.Count == 1 && d0.Declaration.Variables[0].Initializer?.Value is ObjectCreationExpressionSyntax o0 && o0.ArgumentList?.Arguments.Count == 0
                    && s[i + 1] is ExpressionStatementSyntax { Expression: InvocationExpressionSyntax { Expression: IdentifierNameSyntax f0 } v0 } && f0.Identifier.Text.StartsWith("sub_")
                    && v0.ArgumentList.Arguments.Count == 1 && v0.ArgumentList.Arguments[0].ToString() == d0.Declaration.Variables[0].Identifier.Text)
                    s = s.RemoveAt(i + 1);
            for (int i = 0; i + 1 < s.Count; i++)
            {
                if (s[i] is not LocalDeclarationStatementSyntax d || d.Declaration.Variables.Count != 1) continue;
                var v = d.Declaration.Variables[0];
                if (v.Initializer?.Value is not ObjectCreationExpressionSyntax oc || oc.ArgumentList?.Arguments.Count != 0) continue;
                if (s[i + 1] is not ExpressionStatementSyntax { Expression: InvocationExpressionSyntax inv }) continue;
                var args = inv.ArgumentList.Arguments; IEnumerable<ArgumentSyntax> pass = null;
                if (inv.Expression is IdentifierNameSyntax f && f.Identifier.Text.StartsWith("sub_") && args.Count >= 2 && args[0].ToString() == v.Identifier.Text) pass = args.Skip(1);
                else if (inv.Expression is MemberAccessExpressionSyntax { Name.Identifier.Text: "ctor" } ma && ma.Expression.ToString() == v.Identifier.Text) pass = args;
                if (pass == null) continue;
                s = s.Replace(s[i], d.ReplaceNode(oc, oc.WithArgumentList(ArgumentList(SeparatedList(pass))))).RemoveAt(i + 1);
            }
            return b.WithStatements(s);
        }
    }
}
