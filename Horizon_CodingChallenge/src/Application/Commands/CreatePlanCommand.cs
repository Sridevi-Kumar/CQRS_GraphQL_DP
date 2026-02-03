using MediatR;

namespace Horizon_CodingChallenge.src.Application.Commands
{
    public class CreatePlanCommand : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
