namespace SMADX.Tests;

public sealed class TestHelpersTests
{
    [Fact]
    public async Task PowerShellRunnerRejectsUnapprovedShell()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            PowerShellRunner.RunAsync("untrusted-shell", "-Command", "Write-Output ok"));
    }
}
