namespace Horizon_CodingChallenge.src.GraphQL.InputTypes
{
    public class AddStepPayload
    {
        public Guid StepId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
