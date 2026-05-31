using Domain.Exceptions;
using FluentValidation;
using HotChocolate.Execution;

namespace GraphqlApi.Setup;

public sealed class DomainErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        return error.Exception switch
        {
            EntityNotFoundException => error
                .WithCode("NOT_FOUND")
                .WithMessage(error.Exception.Message),
            ValidationException validationException => error
                .WithCode("VALIDATION_ERROR")
                .WithMessage(validationException.Message),
            _ => error,
        };
    }
}
