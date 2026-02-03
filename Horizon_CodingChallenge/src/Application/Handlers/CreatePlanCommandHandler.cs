using MediatR;
using Horizon_CodingChallenge.src.Application.Commands;
using Horizon_CodingChallenge.src.Domain.Entities;
using Horizon_CodingChallenge.src.Domain.Interfaces;

namespace Horizon_CodingChallenge.src.Application.Handlers
{
    public class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, Guid>
    {
        private readonly IPlanRepository _planRepository;

        public CreatePlanCommandHandler(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<Guid> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
        {
            var plan = new Plan
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                CreatedDate = DateTime.UtcNow,
                Steps = new List<Step>()
            };

            await _planRepository.AddPlanAsync(plan);

            return plan.Id;
        }
    }
}
