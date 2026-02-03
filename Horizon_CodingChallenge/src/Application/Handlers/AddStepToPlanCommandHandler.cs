using MediatR;
using Horizon_CodingChallenge.src.Application.Commands;
using Horizon_CodingChallenge.src.Domain.Entities;
using Horizon_CodingChallenge.src.Domain.Interfaces;
using Horizon_CodingChallenge.src.Domain.Exceptions;

namespace Horizon_CodingChallenge.src.Application.Handlers
{
    public class AddStepToPlanCommandHandler : IRequestHandler<AddStepToPlanCommand, Guid>
    {
        private readonly IPlanRepository _planRepository;

        public AddStepToPlanCommandHandler(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<Guid> Handle(AddStepToPlanCommand request, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetPlanByIdAsync(request.PlanId);
            
            if (plan == null)
            {
                throw new NotFoundException(nameof(Plan), request.PlanId);
            }

            var step = new Step
            {
                Id = Guid.NewGuid(),
                PlanId = request.PlanId,
                Title = request.Title,
                Description = request.Description,
                Order = request.Order,
                IsCompleted = false
            };

            await _planRepository.AddStepAsync(step);

            return step.Id;
        }
    }
}
