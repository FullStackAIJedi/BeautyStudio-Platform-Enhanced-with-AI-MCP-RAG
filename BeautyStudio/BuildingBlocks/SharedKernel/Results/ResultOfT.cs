namespace SharedKernel.Results
{
    public sealed class Result<T> : Result
    {
        private readonly T _value;

        private Result(bool isSuccess, T value, IReadOnlyList<Error> errors) : base(isSuccess, errors) => _value = value;

        public T Value => IsSuccess ? _value : throw new InvalidOperationException("Cannot access Value of a failed result.");

        public static Result<T> Success(T value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return new Result<T>(true, value, Array.Empty<Error>());
        }

        public new static Result<T> Failure(params Error[] errors) => new(false, default!, CreateErrorList(errors));

        public Result<TResult> Map<TResult>(Func<T, TResult> mapper)
        {
            ArgumentNullException.ThrowIfNull(mapper);
            if (IsFailure) return Result<TResult>.Failure(Errors.ToArray());
            return Result<TResult>.Success(mapper(Value));
        }

        public Result<TResult> Bind<TResult>(Func<T, Result<TResult>> binder)
        {
            ArgumentNullException.ThrowIfNull(binder);
            if (IsFailure) return Result<TResult>.Failure(Errors.ToArray());
            return binder(Value) ?? throw new InvalidOperationException("Binder returned a null result.");
        }
    }
}
