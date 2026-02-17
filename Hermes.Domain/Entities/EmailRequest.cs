using Hermes.Domain.Enums;
using Hermes.Domain.Exceptions;
using Hermes.Domain.ValueObjects;

namespace Hermes.Domain.Entities;

public class EmailRequest
{
    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }

    public string FromProfile { get; private set; } = default!;
    public IReadOnlyList<EmailAddress> To { get; private set; } = Array.Empty<EmailAddress>();
    public string Subject { get; private set; } = default!;

    public EmailStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public string? LastError { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private EmailRequest() { }

    public static EmailRequest Create(
        Guid clientId,
        string fromProfile,
        IEnumerable<EmailAddress> to,
        string subject,
        DateTimeOffset nowUtc)
    {
        if (clientId == Guid.Empty)
            throw new DomainValidationException("ClientId inválido.");

        fromProfile = (fromProfile ?? string.Empty).Trim();
        if (fromProfile.Length == 0)
            throw new DomainValidationException("FromProfile é obrigatório.");

        var toList = (to ?? Enumerable.Empty<EmailAddress>())
            .Distinct()
            .ToList();

        if (toList.Count == 0)
            throw new DomainValidationException("Pelo menos um destinatário (To) é obrigatório.");

        subject = (subject ?? string.Empty).Trim();
        if (subject.Length == 0)
            throw new DomainValidationException("Assunto é obrigatório.");
        if (subject.Length > 200)
            throw new DomainValidationException("Assunto excede 200 caracteres.");

        return new EmailRequest
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            FromProfile = fromProfile,
            To = toList,
            Subject = subject,
            Status = EmailStatus.Queued,
            CreatedAtUtc = nowUtc
        };
    }

    public void MarkProcessing()
    {
        if (Status != EmailStatus.Queued)
            throw new InvalidStateTransitionException($"Não pode ir para Processing a partir de {Status}.");

        Status = EmailStatus.Processing;
    }

    public void MarkSubmitted()
    {
        if (Status != EmailStatus.Processing)
            throw new InvalidStateTransitionException($"Não pode ir para Submitted a partir de {Status}.");

        Status = EmailStatus.Submitted;
        LastError = null;
    }

    public void MarkFailed(string error)
    {
        if (Status != EmailStatus.Processing)
            throw new InvalidStateTransitionException($"Não pode falhar a partir de {Status}.");

        AttemptCount++;
        LastError = string.IsNullOrWhiteSpace(error) ? "Erro desconhecido" : error.Trim();
        Status = EmailStatus.Failed;
    }
}
