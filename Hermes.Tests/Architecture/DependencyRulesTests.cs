using Hermes.Domain.Entities;

namespace Hermes.Tests.Architecture;

[TestClass]
public class DependencyRulesTests
{
    [TestMethod]
    public void Domain_Should_Not_Reference_Infrastructure()
    {
        var referenced = typeof(EmailRequest).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToList();

        Assert.IsFalse(referenced.Any(n => n != null && n.StartsWith("Hermes.Infrastructure")));
    }
}
