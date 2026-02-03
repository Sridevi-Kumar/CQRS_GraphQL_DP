using Microsoft.EntityFrameworkCore;
using Horizon_CodingChallenge.src.Domain.Entities;
using Horizon_CodingChallenge.src.Domain.Interfaces;
using Horizon_CodingChallenge.src.Infrastructure.Persistence;

namespace Horizon_CodingChallenge.src.Infrastructure.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public PlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Plan>> GetAllPlansAsync()
        {
            return await _context.Plans
                .Include(p => p.Steps)
                .ToListAsync();
        }

        public async Task<Plan?> GetPlanByIdAsync(Guid id)
        {
            return await _context.Plans
                .Include(p => p.Steps)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Plan> AddPlanAsync(Plan plan)
        {
            await _context.Plans.AddAsync(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task<Step> AddStepAsync(Step step)
        {
            await _context.Steps.AddAsync(step);
            await _context.SaveChangesAsync();
            return step;
        }

        public async Task<Plan> UpdatePlanAsync(Plan plan)
        {
            _context.Plans.Update(plan);
            await _context.SaveChangesAsync();
            return plan;
        }

        public async Task DeletePlanAsync(Guid id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan != null)
            {
                _context.Plans.Remove(plan);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsByPlanNameAsync(string name)
        {
            var normalizedName = name.Trim().ToLower();

            return await _context.Plans
                .AnyAsync(p => p.Name.ToLower() == normalizedName);
        }

        public async Task<bool> ExistsByStepNameAsync(Guid planId, string stepName)
        {
            var normalizedName = stepName.Trim().ToLower();

            return await _context.Steps.AnyAsync(x => x.PlanId == planId && x.Title.ToLower() == normalizedName);
        }
    }
}
