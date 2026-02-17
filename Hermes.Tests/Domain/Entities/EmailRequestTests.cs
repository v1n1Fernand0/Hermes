using Hermes.Domain.Entities;
using Hermes.Domain.Enums;
using Hermes.Domain.Exceptions;
using Hermes.Domain.ValueObjects;

namespace Hermes.Tests.Domain.Entities;

[TestClass]
public class EmailRequestTests
{
    [TestMethod]
    public void Create_Sets_Defaults()
    {
        var now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var req = EmailRequest.Create(
            clientId: Guid.NewGuid(),
            fromProfile: "noreply",
            to: new[] { new EmailAddress("a@b.com") },
            subject: "Hello",
            nowUtc: now);

        Assert.AreEqual(EmailStatus.Queued, req.Status);
        Assert.AreEqual(0, req.AttemptCount);
        Assert.AreEqual(now, req.CreatedAtUtc);
    }

    [TestMethod]
    public void Create_Deduplicates_Recipients()
    {
        var now = DateTimeOffset.UtcNow;
        var clientId = Guid.NewGuid();

        var req = EmailRequest.Create(
            clientId,
            "noreply",
            new[] { new EmailAddress("a@b.com"), new EmailAddress("A@B.com") },
            "Hello",
            now);

        Assert.AreEqual(1, req.To.Count);
        Assert.AreEqual("a@b.com", req.To[0].Value);
    }

    [TestMethod]
    public void Create_Throws_When_To_Is_Empty()
    {
        Assert.ThrowsExactly<DomainValidationException>(() =>
        {
            _ = EmailRequest.Create(
                Guid.NewGuid(),
                "noreply",
                Array.Empty<EmailAddress>(),
                "Hello",
                DateTimeOffset.UtcNow);
        });
    }

    [TestMethod]
    public void State_Transitions_Work()
    {
        var req = EmailRequest.Create(
            Guid.NewGuid(),
            "noreply",
            new[] { new EmailAddress("a@b.com") },
            "Hello",
            DateTimeOffset.UtcNow);

        req.MarkProcessing();
        Assert.AreEqual(EmailStatus.Processing, req.Status);

        req.MarkSubmitted();
        Assert.AreEqual(EmailStatus.Submitted, req.Status);
        Assert.IsNull(req.LastError);
    }

    [TestMethod]
    public void MarkFailed_Increments_Attempt_And_Sets_Error()
    {
        var req = EmailRequest.Create(
            Guid.NewGuid(),
            "noreply",
            new[] { new EmailAddress("a@b.com") },
            "Hello",
            DateTimeOffset.UtcNow);

        req.MarkProcessing();
        req.MarkFailed("Graph throttling");

        Assert.AreEqual(EmailStatus.Failed, req.Status);
        Assert.AreEqual(1, req.AttemptCount);
        Assert.AreEqual("Graph throttling", req.LastError);
    }

    [TestMethod]
    public void MarkSubmitted_Throws_If_Not_Processing()
    {
        var req = EmailRequest.Create(
            Guid.NewGuid(),
            "noreply",
            new[] { new EmailAddress("a@b.com") },
            "Hello",
            DateTimeOffset.UtcNow);

        Assert.ThrowsExactly<InvalidStateTransitionException>(() => req.MarkSubmitted());
    }
}
