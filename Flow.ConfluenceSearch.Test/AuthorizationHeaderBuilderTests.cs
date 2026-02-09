using System.Text;
using Flow.ConfluenceSearch.Auth;
using Shouldly;

namespace Flow.ConfluenceSearch.Test;

public class AuthorizationHeaderBuilderTests
{
    [Fact]
    public void Build_WhenTokenMissing_ReturnsNull()
    {
        var result = AuthorizationHeaderBuilder.Build("user@example.com", "");

        result.ShouldBeNull();
    }

    [Fact]
    public void Build_WithEmailAndToken_ReturnsBasicHeader()
    {
        var result = AuthorizationHeaderBuilder.Build("user@example.com", "token-123");

        result.ShouldNotBeNull();
        result.Scheme.ShouldBe("Basic");
        result.Parameter.ShouldBe(Encode("user@example.com:token-123"));
    }

    [Fact]
    public void Build_WithCompositeToken_PreservesLegacyBehavior()
    {
        var result = AuthorizationHeaderBuilder.Build(null, "user@example.com:token-123");

        result.ShouldNotBeNull();
        result.Scheme.ShouldBe("Basic");
        result.Parameter.ShouldBe(Encode("user@example.com:token-123"));
    }

    [Fact]
    public void Build_WithoutEmail_UsesTokenAsLegacyBasicValue()
    {
        var result = AuthorizationHeaderBuilder.Build(null, "token-123");

        result.ShouldNotBeNull();
        result.Scheme.ShouldBe("Basic");
        result.Parameter.ShouldBe(Encode("token-123"));
    }

    private static string Encode(string value) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
}
