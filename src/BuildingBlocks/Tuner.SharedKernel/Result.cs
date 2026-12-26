namespace Tuner.SharedKernel
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure { get; }
        public Error? Error { get; }

        protected Result(bool isSuccess, Error? error)
        {
            IsSuccess = isSuccess;
            IsFailure = !isSuccess;
            Error = error;
        }

        public static Result Success()
        {
            return new Result(true, null);
        }

        public static Result Failure(Error error)
        {
            return new Result(false, error);
        }
    }

    public class Result<T> : Result
    {
        public T? Value
        {
            get => IsSuccess ? field : throw new InvalidOperationException("You cannot access the value of a failed result.");
        }

        protected Result(bool isSuccess, T? value, Error? error) : base(isSuccess, error)
        {
            Value = value;
        }

        public static implicit operator Result<T>(T value) => new(true, value, null);
        public static implicit operator Result<T>(Error error) => new(false, default, error);
    }
}
