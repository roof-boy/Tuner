namespace Tuner.SharedKernel
{
#pragma warning disable CA1716 // Identifiers should not match keywords
    public class Error
#pragma warning restore CA1716 // Identifiers should not match keywords
    {
        public ErrorKind Kind { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public IReadOnlyList<FieldError>? FieldErrors { get; set; }

        public Error(ErrorKind kind, string code, string message, FieldError[]? fieldErrors)
        {
            Kind = kind;
            Code = code;
            Message = message;
            FieldErrors = fieldErrors;
        }
    }
}
