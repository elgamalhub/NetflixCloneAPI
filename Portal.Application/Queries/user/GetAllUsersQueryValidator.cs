using FluentValidation;

namespace Portal.Application.Queries.Admin;

public class GetAllUsersQueryValidator : AbstractValidator<GetAllUsersQuery>
{
    public GetAllUsersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.Size).InclusiveBetween(1, 100);
        When(x => !string.IsNullOrWhiteSpace(x.Status), () =>
        {
            RuleFor(x => x.Status).Must(s => s == "active" || s == "suspended")
                .WithMessage("Status must be either 'active' or 'suspended'.");
        });
    }
}