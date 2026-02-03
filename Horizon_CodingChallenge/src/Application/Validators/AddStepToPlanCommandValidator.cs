using FluentValidation;
using Horizon_CodingChallenge.src.Application.Commands;
using Horizon_CodingChallenge.src.Domain.Interfaces;

namespace Horizon_CodingChallenge.src.Application.Validators
{
    public class AddStepToPlanCommandValidator : AbstractValidator<AddStepToPlanCommand>
    {
        private readonly IPlanRepository _planRepository;
        public AddStepToPlanCommandValidator(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
            RuleFor(x => x.PlanId)
                .NotEmpty().WithMessage("Plan ID is required");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Step title/name is required")
                .MinimumLength(3).WithMessage("Step title/name must be atleast 3 characters")
                .MaximumLength(100).WithMessage("Step title/name cannot exceed 100 characters")
                .MustAsync(BeUniqueName)
                .WithMessage("A step with the same name already exists in this plan.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.Order)
                .GreaterThan(0).WithMessage("Order must be greater than 0");
        }

        private async Task<bool> BeUniqueName(AddStepToPlanCommand command, string title,CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(title))
                return true; // already handled by NotEmpty

            return !await _planRepository
                .ExistsByStepNameAsync(command.PlanId, title);
        }        
    }
}
