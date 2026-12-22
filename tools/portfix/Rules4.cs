using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>`sub_ADDR(...)`: native bodies shared by several managed owners, or compiler copies of small library functions. The receiver's type picks the owner.</summary>
static class Rules4
{
    public static int Natives;
    static string A(ArgumentSyntax a) => a.Expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } p ? p.Operand.ToString() : a.Expression.ToString();
    static ITypeSymbol T(ArgumentSyntax a, SemanticModel m) => m.GetTypeInfo(a.Expression is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } p ? p.Operand : a.Expression).Type;
    static bool Is(ITypeSymbol t, params string[] names) { for (var q = t; q != null; q = q.BaseType) if (names.Contains(q.Name)) return true; return false; }

    public static ExpressionSyntax Native(InvocationExpressionSyntax iv, SemanticModel model)
    {
        if (iv.Expression is not IdentifierNameSyntax id || !id.Identifier.Text.StartsWith("sub_18")) return null;
        var ar = iv.ArgumentList.Arguments; var a = ar.Select(A).ToArray(); int n = a.Length;
        var t0 = n > 0 ? T(ar[0], model) : null; bool stmt = iv.Parent is ExpressionStatementSyntax;
        string cast = iv.Parent is CastExpressionSyntax ce ? ce.Type.ToString() : null;
        bool list = Is(t0, "List"), dict = Is(t0, "Dictionary"), set = Is(t0, "HashSet"), queue = Is(t0, "Queue");
        // an enum-keyed collection is handed plain ints
        string Key(int i) { if (t0 is INamedTypeSymbol { TypeArguments: { Length: > 0 } ta } && ta[0].TypeKind == TypeKind.Enum && !SymbolEqualityComparer.Default.Equals(T(ar[i], model), ta[0])) return $"({ta[0].ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)})({a[i]})"; return a[i]; }
        string s = (id.Identifier.Text[4..], n) switch
        {
            ("18119c2c0" or "1811308b0" or "18114add0" or "18113de40" or "18117dc40" or "18115ace0", >= 2) when list && stmt => $"{a[0]}.Add({Key(1)})",
            ("181169710" or "18112eb40", >= 2) when list => $"{a[0]}[{a[1]}]",
            ("18112dd10", >= 1) when list => $"{a[0]}.ToArray()",
            ("181129410", >= 2) when list && stmt => $"{a[0]}.RemoveAt({a[1]})",
            ("1811a1670", >= 1) when list && stmt => $"{a[0]}.Sort()",
            ("181069740", >= 2) when set => $"{a[0]}.Add({Key(1)})",
            ("18106c020", >= 2) when set => $"{a[0]}.Contains({Key(1)})",
            ("18107af10", >= 2) when set => $"{a[0]}.Remove({Key(1)})",
            ("181059a20", >= 1) when set && stmt => $"{a[0]}.Clear()",
            ("180dbf020", >= 2) when dict => $"{a[0]}[{Key(1)}]",
            ("180dac740", >= 2) when dict => $"{a[0]}.ContainsKey({Key(1)})",
            ("180d51320", >= 1) when dict => $"{a[0]}.Values",
            ("180d51280", >= 1) when dict => $"{a[0]}.Keys",
            ("180d560e0", >= 1) when dict => $"{a[0]}.Count",
            ("180d4c550", >= 1) when dict && stmt => $"{a[0]}.Clear()",
            ("1808fede0", >= 1) when queue => $"{a[0]}.Dequeue()",
            ("1808ffd50", >= 1) when queue => $"{a[0]}.Peek()",
            ("1808fd080", >= 1) when queue && stmt => $"{a[0]}.Clear()",
            ("1808ff220", >= 2) when queue && stmt => $"{a[0]}.Enqueue({Key(1)})",
            ("1814f2150", >= 1) when t0 is IArrayTypeSymbol || Is(t0, "Array") => $"{a[0]}.Length",
            ("180005d10", >= 3) when t0 is IArrayTypeSymbol { Rank: 2 } => $"{a[0]}[{a[1]}, {a[2]}]",
            ("180383d90", >= 2) => $"(((int)({a[0]}) & (int)({a[1]})) != 0)",
            ("180383d80", >= 2) => $"(((int)({a[0]}) & (int)({a[1]})) == (int)({a[1]}))",
            ("1803c2b50", >= 1) => $"global::Assets.Scripts.Utility.MyColorUtility.GetHexToColor({a[0]})",
            ("181c957e0", >= 1) when Is(t0, "StringTableEntry") => $"{a[0]}.Value",
            ("1822873e0", >= 1) when Is(t0, "Renderer") => $"{a[0]}.sharedMaterials",
            ("182287800", >= 3) when Is(t0, "Renderer") && stmt => $"{a[0]}.SetPropertyBlock({a[1]}, {a[2]})",
            ("1822871f0", >= 3) when Is(t0, "Renderer") && stmt => $"{a[0]}.GetPropertyBlock({a[1]}, {a[2]})",
            ("1825c88e0", >= 2) when Is(t0, "ScrollRect") && stmt => $"{a[0]}.verticalNormalizedPosition = {a[1]}",
            ("1822d87a0", >= 1) when Is(t0, "Transform") => $"{a[0]}.root",
            ("1822a72b0", >= 1) when Is(t0, "ComputeBuffer") && stmt => $"{a[0]}.Release()",
            ("1822681e0", 1) when Is(t0, "RaycastHit") => $"{a[0]}.point",
            ("182268200", 1) when Is(t0, "RaycastHit") => $"{a[0]}.normal",
            ("18152c460", _) => "System.AppDomain.CurrentDomain",
            ("1822baa40", _) => "UnityEngine.SystemInfo.graphicsDeviceType",
            ("1822baab0", _) => "UnityEngine.SystemInfo.graphicsShaderLevel",
            ("1822bac90", _) => "UnityEngine.SystemInfo.systemMemorySize",
            ("1822672f0", _) => "UnityEngine.Application.isEditor",
            ("180403ff0", >= 1) when Is(t0, "MyAchievement") => $"{a[0]}.GetUnlockRequirement()",
            ("180341860", >= 2) when Is(t0, "PlayerMovement") && stmt && T(ar[1], model)?.Name == "Vector3" => $"{a[0]}.PushPlayer({a[1]})",
            ("18044a6e0", 0) => "global::Assets.Scripts.Inventory__Items__Pickups.Pickups.PowerupConstants.GetRageTime()",
            ("18044a6a0", 0) => "global::Assets.Scripts.Inventory__Items__Pickups.Pickups.PowerupConstants.GetStonksMultiplier()",
            ("18042d2c0", >= 1) => $"global::Assets.Scripts.Inventory__Items__Pickups.Rarity.GetUpgradeOfferRarity({a[0]})",
            ("18054ea30", >= 1) when Is(t0, "LevelupScreen") && stmt => $"{a[0]}.CloseLevelupScreen()",
            ("1804ad730", >= 1) when Is(t0, "Enemy") => $"{a[0]}.__field_meshHeight",
            ("1804ad470", >= 1) when Is(t0, "Enemy") => $"{a[0]}.GetExtraKnockback()",
            ("180445910", >= 1) when Is(t0, "PlayerStatsNew") && stmt => $"{a[0]}.Tick()",
            ("180522a00", >= 1) when Is(t0, "RotateObjectRandomly") && stmt => $"{a[0]}.FindNewRotation()",
            ("181eb1590", >= 1) when Is(t0, "LocalizeStringEvent") && stmt => $"{a[0]}.RefreshString()",
            ("180578be0", >= 1) when Is(t0, "SelectionArrow") && stmt => $"{a[0]}.Refresh()",
            ("180359310", >= 1) when Is(t0, "MusicController") && stmt => $"{a[0]}.RefreshFilter()",
            ("180439050", >= 1) => $"((object)({a[0]}) is global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemBeacon __b{iv.SpanStart} ? __b{iv.SpanStart}.GetExtraShrines() : ((global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemPumpkin)(object)({a[0]})).GetExtraPotsSmall())",
            ("180462d90", >= 1) => $"((object)({a[0]}) is global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemPumpkin __p{iv.SpanStart} ? __p{iv.SpanStart}.GetRewardMultiplier() : ((global::Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations.ItemWrench)(object)({a[0]})).GetChargeRewardMultiplier())",
            ("18034a740", _) => "global::Assets.Scripts.Managers.MapController.index",
            ("18034a790", _) => "global::Assets.Scripts.Managers.MapController.__field_currentMap",
            ("18034a7e0", _) => "global::Assets.Scripts.Managers.MapController.__field_currentStage",
            ("1804203c0", _) => "4",
            ("18043bb80", _) => "20",
            ("1815336b0", 1) => a[0],
            ("180331010", >= 1) when Num(t0) => $"UnityEngine.Mathf.FloorToInt({a[0]})",
            ("180363690", >= 1) when Num(t0) => $"UnityEngine.Mathf.CeilToInt({a[0]})",
            ("180002c50", >= 1) when Num(t0) => $"UnityEngine.Mathf.Round({a[0]})",
            ("180436390", >= 2) when Num(t0) => $"((float)System.Math.Round((double)({a[0]}), {a[1]}))",
            ("180418b20", >= 1) => $"System.Math.Abs((int)({a[0]}))",
            ("1814de520", >= 2) => $"System.Math.Min({a[0]}, {a[1]})",
            ("1802ffee0", >= 2) when Num(t0) && Num(T(ar[1], model)) => $"(({a[0]}) % ({a[1]}))",
            ("181565c70", 1) when Is(t0, "ParticleSystem") && cast != null && Regex.Match(cast, @"ParticleSystem\.(\w+)Module$") is { Success: true } pm => $"{a[0]}.{char.ToLower(pm.Groups[1].Value[0])}{pm.Groups[1].Value[1..]}",
            _ => null
        };
        if (s == null) return null;
        System.Threading.Interlocked.Increment(ref Natives);
        return SyntaxFactory.ParseExpression(stmt || s.StartsWith("(") ? s : $"({s})");
    }
    static bool Num(ITypeSymbol t) => t?.SpecialType is >= SpecialType.System_SByte and <= SpecialType.System_Double;
}
