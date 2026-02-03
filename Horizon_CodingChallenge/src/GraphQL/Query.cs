using MediatR;
using Horizon_CodingChallenge.src.Application.Queries;
using Horizon_CodingChallenge.src.Domain.Entities;
using Horizon_CodingChallenge.src.Domain.Interfaces;

namespace Horizon_CodingChallenge.src.GraphQL
{
    public class Query
    {
        /// <summary>
        /// Get a specific plan by ID with all its steps
        /// </summary>
        public async Task<Plan?> GetPlan(
            Guid id,
            [Service] IMediator mediator)
        {
            var query = new GetPlanWithStepsQuery { PlanId = id };
            return await mediator.Send(query);
        }

        /// <summary>
        /// Get all plans with their steps
        /// </summary>
        public async Task<List<Plan>> GetPlans(
            [Service] IPlanRepository planRepository)
        {
            return await planRepository.GetAllPlansAsync();
        }
    }
}
