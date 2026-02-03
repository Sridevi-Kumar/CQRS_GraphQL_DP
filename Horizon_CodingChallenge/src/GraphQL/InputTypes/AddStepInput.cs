namespace Horizon_CodingChallenge.src.GraphQL.InputTypes
{
    public class AddStepInput
    {
        public Guid PlanId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
