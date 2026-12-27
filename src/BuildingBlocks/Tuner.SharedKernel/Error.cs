namespace Tuner.SharedKernel
{
#pragma warning disable CA1716 // Identifiers should not match keywords
    public sealed record Error(ErrorKind Kind, string Code, string Message, IReadOnlyList<FieldError>? FieldErrors = null);
#pragma warning restore CA1716 // Identifiers should not match keywords
}
