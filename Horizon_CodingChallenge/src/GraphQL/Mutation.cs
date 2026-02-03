using MediatR;
using HotChocolate.Subscriptions;
using Horizon_CodingChallenge.src.Application.Commands;
using Horizon_CodingChallenge.src.GraphQL.InputTypes;
using Horizon_CodingChallenge.src.Domain.Interfaces;

namespace Horizon_CodingChallenge.src.GraphQL
{
    public class Mutation
    {
        /// <summary>
        /// Create a new plan
        /// </summary>
        public async Task<CreatePlanPayload> CreatePlan(
            CreatePlanInput input,
            [Service] IMediator mediator,
            [Service] ITopicEventSender eventSender,
            [Service] IPlanRepository planRepository)
        {
            try
            {
                var command = new CreatePlanCommand
                {
                    Name = input.Name,
                    Description = input.Description
                };

                var planId = await mediator.Send(command);

                // Publish event for subscription (real-time update)
                var plan = await planRepository.GetPlanByIdAsync(planId);
                if (plan != null)
                {
                    await eventSender.SendAsync($"PlanUpdated_{planId}", plan);
                }

                return new CreatePlanPayload
                {
                    PlanId = planId,
                    Success = true,
                    Message = "Plan created successfully"
                };
            }
            catch (Exception ex)
            {
                return new CreatePlanPayload
                {
                    Success = false,
                    Message = $"Failed to create plan: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Add a step to an existing plan
        /// </summary>
        public async Task<AddStepPayload> AddStepToPlan(
            AddStepInput input,
            [Service] IMediator mediator,
            [Service] ITopicEventSender eventSender,
            [Service] IPlanRepository planRepository)
        {
            try
            {
                var command = new AddStepToPlanCommand
                {
                    PlanId = input.PlanId,
                    Title = input.Title,
                    Description = input.Description,
                    Order = input.Order
                };

                var stepId = await mediator.Send(command);

                // Publish event for subscription (real-time update)
                var plan = await planRepository.GetPlanByIdAsync(input.PlanId);
                if (plan != null)
                {
                    await eventSender.SendAsync($"PlanUpdated_{input.PlanId}", plan);
                }

                return new AddStepPayload
                {
                    StepId = stepId,
                    Success = true,
                    Message = "Step added successfully"
                };
            }
            catch (Exception ex)
            {
                return new AddStepPayload
                {
                    Success = false,
                    Message = $"Failed to add step: {ex.Message}"
                };
            }
        }
    }
}
