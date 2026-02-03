using MediatR;
using Horizon_CodingChallenge.src.Application.Queries;
using Horizon_CodingChallenge.src.Domain.Entities;
using Horizon_CodingChallenge.src.Domain.Interfaces;
using Horizon_CodingChallenge.src.Domain.Exceptions;

namespace Horizon_CodingChallenge.src.Application.Handlers
{
    public class GetPlanWithStepsQueryHandler : IRequestHandler<GetPlanWithStepsQuery, Plan>
    {
        private readonly IPlanRepository _planRepository;

        public GetPlanWithStepsQueryHandler(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<Plan> Handle(GetPlanWithStepsQuery request, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetPlanByIdAsync(request.PlanId);
            
            if (plan == null)
            {
                throw new NotFoundException(nameof(Plan), request.PlanId);
            }

            return plan;
        }
    }
}
