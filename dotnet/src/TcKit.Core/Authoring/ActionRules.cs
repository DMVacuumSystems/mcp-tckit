using TcKit.Core.Models;

namespace TcKit.Core.Authoring;

/// <summary>
/// TwinCAT's constraints on POU actions, shared by both writer backends so an invalid AddAction
/// fails with the same wording whichever backend is selected.
/// </summary>
public static class ActionRules
{
    public static void EnsureOwnerAcceptsActions(PouType? ownerType, string pouName)
    {
        if (ownerType is not (PouType.FunctionBlock or PouType.Program))
        {
            throw new InvalidOperationException(
                $"POU '{pouName}' cannot hold actions: only FUNCTION_BLOCK and PROGRAM POUs take actions.");
        }
    }

    /// <summary>
    /// An action stores only an implementation: it has no header and cannot declare locals
    /// (it works on its owner's variables), so a declaration half in the code is refused.
    /// </summary>
    public static void EnsureBodyOnly(string code, string actionName)
    {
        var (declaration, _) = StCode.Split(code);
        if (!string.IsNullOrEmpty(declaration))
        {
            throw new ArgumentException(
                $"Action '{actionName}' takes ST statements only: no ACTION header and no VAR blocks "
                + "(declare variables on the owning POU instead).");
        }
    }
}
