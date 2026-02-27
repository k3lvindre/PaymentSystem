using FluentValidation;
using MediatR;
using PaymentSystem.Application.Common.Exceptions;
using PaymentSystem.Application.Common.Models;
using System.Diagnostics;

namespace PaymentSystem.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>
        (IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!validators.Any()) return await next();
            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                validators.Select(v =>
                    v.ValidateAsync(context, cancellationToken)));


            var failures = validationResults
                .Where(r => r.Errors.Count != 0)
                .SelectMany(r => r.Errors)
                .ToList();

           var errors = failures
               .GroupBy(e => e.PropertyName, e => e.ErrorMessage).ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());

            if (failures.Count != 0)
                throw new CustomValidationException(new ErrorResponseDto
                {
                    Message = "One or more validation errors occurred.",
                    Errors = errors,
                    ReferenceKey = Activity.Current!.RootId!
                });
            return await next();
        }
    }
}
