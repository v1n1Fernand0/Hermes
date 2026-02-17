using Hermes.Domain.Exceptions;

namespace Hermes.Domain.ValueObjects;

public sealed record EmailAddress
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        value = (value ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException("Email não pode ser vazio.");

        var at = value.IndexOf('@');
        if (at <= 0 || at != value.LastIndexOf('@') || at == value.Length - 1)
            throw new DomainValidationException("Email inválido.");

        Value = value.ToLowerInvariant();
    }

    public override string ToString() => Value;
}
