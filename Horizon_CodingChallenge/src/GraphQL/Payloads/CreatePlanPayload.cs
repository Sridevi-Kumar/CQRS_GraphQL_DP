namespace Horizon_CodingChallenge.src.GraphQL.InputTypes
{
    public class CreatePlanPayload
    {
        public Guid PlanId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
