namespace Horizon_CodingChallenge.src.Domain.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException(string message)
            : base(message)
        {
        }

        public ValidationException(string propertyName, string errorMessage)
            : base($"Validation failed for '{propertyName}': {errorMessage}")
        {
            PropertyName = propertyName;
            ErrorMessage = errorMessage;
        }

        public string? PropertyName { get; }
        public string? ErrorMessage { get; }
    }
}
