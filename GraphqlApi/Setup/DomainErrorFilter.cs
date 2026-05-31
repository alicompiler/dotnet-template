using Domain.Exceptions;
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
            _ => error,
        };
    }
}
