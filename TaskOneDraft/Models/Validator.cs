
using FluentValidation;
using TaskOneDraft.Models;

public class Validator : AbstractValidator<Claims>
{
    public Validator()
    {
        RuleFor(c => c.HoursWorked)
    .LessThanOrEqualTo(45)
    .WithMessage("Maximum working hours reached");
        RuleFor(c => c.OvertimeHours)
    .LessThanOrEqualTo(10)
    .When(c => c.OvertimeHours.HasValue)
    .WithMessage("Maximum overtime hours reached.");

    }
}
