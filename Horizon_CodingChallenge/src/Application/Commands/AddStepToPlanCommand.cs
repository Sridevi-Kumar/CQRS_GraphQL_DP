using MediatR;

namespace Horizon_CodingChallenge.src.Application.Commands
{
    public class AddStepToPlanCommand : IRequest<Guid>
    {
        public Guid PlanId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Order { get; set; }        
    }
}
