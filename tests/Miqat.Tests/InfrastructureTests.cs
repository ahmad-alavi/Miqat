using System.Reflection;

namespace Miqat.Tests;

public class InfrastructureTests
{
    [Fact]
    public void TestHostCanLoadCoreAssembly()
    {
        var core = Assembly.Load("Miqat.Core");

        Assert.Equal("Miqat.Core", core.GetName().Name);
    }
}
