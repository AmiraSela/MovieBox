using Xunit;

namespace MovieBox.Tests;

public class CiFailureDemoTests
{
    [Fact]
    public void DemonstratesIntentionalGitHubActionsFailure()
    {
        Assert.Fail("Intentional failure for the CI demonstration.");
    }
}
