using FluentValidation;
using Horizon_CodingChallenge.src.Application.Commands;
using Horizon_CodingChallenge.src.Domain.Interfaces;

namespace Horizon_CodingChallenge.src.Application.Validators
{
    public class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
    {
        private readonly IPlanRepository _planRepository;
        public CreatePlanCommandValidator(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Plan name is required")
                .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Plan name cannot contain only whitespace.")
                .MinimumLength(3).WithMessage("Plan name must be atleast 3 characters")
                .MaximumLength(100).WithMessage("Plan name cannot exceed 100 characters")
                .MustAsync(BeUniqueName)
                .WithMessage("A plan with the same name already exists.");


            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");
        }

        private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name))
                return true; // handled by other rules

            return !await _planRepository
                .ExistsByPlanNameAsync(name);
        }
    }
}
