using TcKit.Core.Authoring;

namespace TcKit.Tests;

public class PropertyRulesTests
{
    [Fact]
    public void AccessorUpdates_NoCode_Throws()
        => Assert.Throws<ArgumentException>(() => PropertyRules.AccessorUpdates("P", null, ""));

    [Fact]
    public void AccessorUpdates_PropertyHeader_Throws()
    {
        var error = Assert.Throws<ArgumentException>(
            () => PropertyRules.AccessorUpdates("P", "PROPERTY PUBLIC P : INT\nP := 1;", null));
        Assert.Contains("no PROPERTY header", error.Message);
    }

    [Fact]
    public void PatchAccessor_DeclarationWithoutVarBlock_StaysOutOfTheBody()
        => Assert.Equal(
            ("PUBLIC", "P := 2;"),
            PropertyRules.PatchAccessor("PUBLIC", "P := 1;", "1", "2", "FB_X.P.Get"));

    [Fact]
    public void PatchAccessor_AnchorInDeclaration_PatchesLocals()
        => Assert.Equal(
            ("VAR\n  n : DINT;\nEND_VAR", "P := n;"),
            PropertyRules.PatchAccessor("VAR\n  n : INT;\nEND_VAR", "P := n;", ": INT", ": DINT", "FB_X.P.Get"));

    [Fact]
    public void PatchAccessor_ReplacingWholeBodyWithNothing_ClearsIt()
        => Assert.Equal(
            ("PUBLIC", ""),
            PropertyRules.PatchAccessor("PUBLIC", "P := 1;", "P := 1;", "", "FB_X.P.Get"));

    [Theory]
    [InlineData("nope", "not found")]
    [InlineData("n", "appears 2 times")]
    [InlineData("END_VAR\nP", "spans the declaration and body")]
    public void PatchAccessor_UnusableAnchor_Throws(string anchor, string expectedMessage)
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => PropertyRules.PatchAccessor("VAR n : INT;\nEND_VAR", "P := n;", anchor, "x", "FB_X.P.Get"));
        Assert.Contains(expectedMessage, error.Message);
    }
}
