using System.Text.RegularExpressions;
using TcKit.Core.Models;

namespace TcKit.Core.Authoring;

/// <summary>
/// TwinCAT's constraints on property edits, shared by both writer backends so they accept the same
/// input and fail with the same wording. A property node holds only its header; the code lives in
/// its Get / Set accessors.
/// </summary>
public static partial class PropertyRules
{
    /// <summary>The accessors to rewrite, validated: at least one, and none carrying a PROPERTY header.</summary>
    public static IReadOnlyList<(PropertyAccessor Accessor, string Code)> AccessorUpdates(
        string propertyName, string? getterCode, string? setterCode)
    {
        var updates = new List<(PropertyAccessor Accessor, string Code)>();
        if (!string.IsNullOrEmpty(getterCode))
        {
            updates.Add((PropertyAccessor.Get, getterCode));
        }

        if (!string.IsNullOrEmpty(setterCode))
        {
            updates.Add((PropertyAccessor.Set, setterCode));
        }

        if (updates.Count == 0)
        {
            throw new ArgumentException("At least one of getterCode or setterCode must be supplied.");
        }

        // StCode.Split would move a header into the accessor's declaration, where it does not belong.
        if (updates.Any(update => PropertyHeader().IsMatch(update.Code)))
        {
            throw new ArgumentException(
                $"Accessor code for property '{propertyName}' takes no PROPERTY header: "
                + "pass the accessor body, optionally preceded by a local VAR block.");
        }

        return updates;
    }

    /// <summary>
    /// Patch whichever half holds the anchor. The halves are never joined and re-split, because an
    /// accessor declaration without a VAR block (bare "PUBLIC") would end up in the body.
    /// </summary>
    public static (string Declaration, string Implementation) PatchAccessor(
        string declaration, string implementation, string oldString, string newString, string where)
    {
        // Run on the joined text first so an anchor present in both halves counts as ambiguous.
        PatchText.ApplyPatch($"{declaration}\n{implementation}", oldString, newString, where);

        if (declaration.Contains(oldString, StringComparison.Ordinal))
        {
            return (PatchText.ApplyPatch(declaration, oldString, newString, where), implementation);
        }

        if (implementation.Contains(oldString, StringComparison.Ordinal))
        {
            return (declaration, PatchText.ApplyPatch(implementation, oldString, newString, where));
        }

        throw new InvalidOperationException(
            $"OldString spans the declaration and body of {where}; patch them separately.");
    }

    public static InvalidOperationException PropertyNotFound(string pouName, string propertyName)
        => new($"Property '{propertyName}' not found under POU '{pouName}'.");

    public static InvalidOperationException AccessorNotFound(
        string pouName, string propertyName, PropertyAccessor accessor)
        => new($"Property '{propertyName}' on POU '{pouName}' has no {accessor} accessor.");

    public static InvalidOperationException InterfacePropertyHasNoBody(string pouName, string propertyName)
        => new($"Property '{propertyName}' belongs to interface '{pouName}'; its accessors have no body to update.");

    [GeneratedRegex(@"^[ \t]*PROPERTY\b", RegexOptions.Multiline)]
    private static partial Regex PropertyHeader();
}
