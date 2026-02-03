using HotChocolate;
using Horizon_CodingChallenge.src.Domain.Exceptions;

namespace Horizon_CodingChallenge.src.GraphQL.Errors
{
    public class GraphQLErrorFilter : IErrorFilter
    {
        public IError OnError(IError error)
        {
            // Handle custom domain exceptions
            if (error.Exception is NotFoundException notFoundEx)
            {
                return ErrorBuilder.FromError(error)
                    .SetMessage(notFoundEx.Message)
                    .SetCode("NOT_FOUND")
                    .ClearExtensions()
                    .Build();
            }

            if (error.Exception is ValidationException validationEx)
            {
                return ErrorBuilder.FromError(error)
                    .SetMessage(validationEx.Message)
                    .SetCode("VALIDATION_ERROR")
                    .ClearExtensions()
                    .Build();
            }

            // For unexpected errors, log and return generic message
            // In production, you'd log to a logging service here
            return ErrorBuilder.FromError(error)
                .SetMessage("An unexpected error occurred.")
                .SetCode("INTERNAL_SERVER_ERROR")
                .Build();
        }
    }
}
