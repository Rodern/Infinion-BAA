using CampaignsApi.DTOs;
using FluentValidation;

namespace CampaignsApi.Validators
{
    public class CreateCampaignDtoValidator : AbstractValidator<CreateCampaignDto>
    {
        public CreateCampaignDtoValidator()
        {
                var validStatuses = new[] { "Draft", "Active", "Completed", "Cancelled" };

                RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(200);

                RuleFor(x => x.Description)
                    .MaximumLength(2000);

                RuleFor(x => x.StartDate)
                    .NotEmpty()
                    .LessThanOrEqualTo(x => x.EndDate)
                    .WithMessage("StartDate must be before or equal to EndDate");

                RuleFor(x => x.EndDate)
                    .NotEmpty();

                RuleFor(x => x.Budget)
                    .GreaterThan(0)
                    .WithMessage("Budget must be greater than 0");

                RuleFor(x => x.Status)
                    .Must(status => status == null || validStatuses.Contains(status))
                    .WithMessage($"Status must be one of: {string.Join(", ", validStatuses)}");
        }
    }

    public class UpdateCampaignDtoValidator : AbstractValidator<UpdateCampaignDto>
    {
        public UpdateCampaignDtoValidator()
        {
            When(x => x.Name != null, () => RuleFor(x => x.Name).NotEmpty().MaximumLength(200));
            When(x => x.Description != null, () => RuleFor(x => x.Description).MaximumLength(2000));
            When(x => x.StartDate.HasValue && x.EndDate.HasValue, () =>
                RuleFor(x => x.StartDate).LessThanOrEqualTo(x => x.EndDate).WithMessage("StartDate must be before or equal to EndDate")
            );
            When(x => x.Budget.HasValue, () => RuleFor(x => x.Budget).GreaterThanOrEqualTo(0));
            When(x => x.Status != null, () => RuleFor(x => x.Status).MaximumLength(100));
        }
    }
}
