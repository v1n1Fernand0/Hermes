using Hermes.Domain.Exceptions;
using Hermes.Domain.ValueObjects;

namespace Hermes.Tests.Domain.ValueObjects;

[TestClass]
public class EmailAddressTests
{
    [TestMethod]
    public void Constructor_Normalizes_Trim_And_Lower()
    {
        var email = new EmailAddress("  User@Example.COM  ");

        Assert.AreEqual("user@example.com", email.Value);
    }

    [TestMethod]
    public void Equality_Is_By_Value()
    {
        var a = new EmailAddress("User@Example.COM");
        var b = new EmailAddress("user@example.com");

        Assert.AreEqual(a, b);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_Throws_For_Empty(string value)
    {
        Assert.ThrowsExactly<DomainValidationException>(() => new EmailAddress(value!));
    }

    [TestMethod]
    [DataRow("no-at-symbol.com")]
    [DataRow("@example.com")]
    [DataRow("user@")]
    [DataRow("a@b@c.com")]
    public void Constructor_Throws_For_Invalid_Format(string value)
    {
        Assert.ThrowsExactly<DomainValidationException>(() => new EmailAddress(value));
    }
}
