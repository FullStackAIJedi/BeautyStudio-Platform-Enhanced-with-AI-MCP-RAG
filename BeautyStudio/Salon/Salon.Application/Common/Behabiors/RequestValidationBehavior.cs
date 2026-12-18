namespace Salon.Application.Common.Behabiors
{ 
    using FluentValidation;
    using MediatR;
    using Salon.Application.Common.Exceptions;
    using System.Text.Json;

    public class RequestValidationBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> validators;

        public RequestValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
            => this.validators = validators;

        public Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!this.validators.Any())
                return next();

            var context = new ValidationContext<TRequest>(request);

            var errors = this.validators
                .Select(v => v.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(f => f != null)
                .ToList();

            if (errors.Count != 0)
            {
                Console.WriteLine(JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine(string.Join("; ", errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")));
                throw new ModelValidationException(errors);
            }

            return next();
        }
    }
}
