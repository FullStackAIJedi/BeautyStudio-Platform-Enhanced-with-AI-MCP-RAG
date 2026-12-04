namespace SharedKernel.Results
{
    public class Result
    {
        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public IReadOnlyList<Error> Errors { get; }

        public static Result Success() => new(true, Array.Empty<Error>());
        public static Result Failure(params Error[] errors) => new(false, CreateErrorList(errors));

        protected static IReadOnlyList<Error> CreateErrorList(Error[] errors)
        {
            ArgumentNullException.ThrowIfNull(errors);
            if (errors.Length == 0) throw new ArgumentException("At least one error is required.", nameof(errors));
            if (errors.Any(error => error is null)) throw new ArgumentException("Errors cannot contain null values.", nameof(errors));
            var errorType = errors[0].Type;
            if (errors.Any(error => error.Type != errorType)) throw new ArgumentException("All errors must have the same ErrorType.", nameof(errors));
            return Array.AsReadOnly(errors.ToArray());
        }
    }
}
