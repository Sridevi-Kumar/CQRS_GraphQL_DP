using HotChocolate;
using HotChocolate.Execution;
using HotChocolate.Subscriptions;
using Horizon_CodingChallenge.src.Domain.Entities;

namespace Horizon_CodingChallenge.src.GraphQL
{
    public class Subscription
    {
        /// <summary>
        /// Subscribe to real-time updates for a specific plan
        /// When a plan is created or updated (steps added), subscribers receive the updated plan
        /// </summary>
        [Subscribe]
        [Topic("PlanUpdated_{planId}")]
        public Plan OnPlanUpdated(
            Guid planId,
            [EventMessage] Plan plan)
        {
            return plan;
        }
    }
}
