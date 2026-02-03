using MediatR;
using Horizon_CodingChallenge.src.Domain.Entities;

namespace Horizon_CodingChallenge.src.Application.Queries
{
    public class GetPlanWithStepsQuery : IRequest<Plan>
    {
        public Guid PlanId { get; set; }
    }
}
