namespace BudgetBuddy.Api.Tests;

public class ProgramTests
{
    [Fact]
    public void Api_assembly_is_named_BudgetBuddy_Api()
    {
        Assert.Equal("BudgetBuddy.Api", typeof(Program).Assembly.GetName().Name);
    }
}
