namespace Horizon_CodingChallenge.src.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, Guid id)
            : base($"{entityName} with ID '{id}' was not found.")
        {
            EntityName = entityName;
            EntityId = id;
        }

        public string EntityName { get; }
        public Guid EntityId { get; }
    }
}
