using Horizon_CodingChallenge.src.Domain.Entities;

namespace Horizon_CodingChallenge.src.Domain.Interfaces
{
    public interface IPlanRepository
    {
        Task<List<Plan>> GetAllPlansAsync();
        Task<Plan?> GetPlanByIdAsync(Guid id);
        Task<Plan> AddPlanAsync(Plan plan);
        Task<Step> AddStepAsync(Step step);
        Task<Plan> UpdatePlanAsync(Plan plan);
        Task DeletePlanAsync(Guid id);
        Task<bool> ExistsByPlanNameAsync(string name);
        Task<bool> ExistsByStepNameAsync(Guid planId, string stepName);
    }
}
