using FluentValidation;
using MediatR;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Behaviors;

/// <summary>
/// Pipeline behavior for validating commands/queries before handling
/// Implements cross-cutting concern following SOLID principles
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errors = failures.Select(f => f.ErrorMessage).ToList();
            
            // Use reflection to create appropriate Result type
            var resultType = typeof(TResponse);
            if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var dataType = resultType.GetGenericArguments()[0];
                var failureMethod = typeof(Result<>)
                    .MakeGenericType(dataType)
                    .GetMethod(nameof(Result<object>.Failure), new[] { typeof(List<string>) });
                
                return (TResponse)failureMethod!.Invoke(null, new object[] { errors })!;
            }
            else if (resultType == typeof(Result))
            {
                return (TResponse)(object)Result.Failure(errors);
            }
        }

        return await next();
    }
}
