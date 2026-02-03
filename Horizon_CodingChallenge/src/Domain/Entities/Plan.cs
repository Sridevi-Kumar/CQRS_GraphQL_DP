namespace Horizon_CodingChallenge.src.Domain.Entities
{
    public class Plan
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public List<Step> Steps { get; set; } = new List<Step>();
    }
}
