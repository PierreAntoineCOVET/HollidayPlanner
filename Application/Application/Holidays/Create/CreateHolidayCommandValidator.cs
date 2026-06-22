using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Holiday.Create
{
    public class CreateHolidayCommandValidator: AbstractValidator<CreateHolidayCommand>
    {
        public const string MissingName = "Name is mandatory";
        public const string MissingNbParticipant = "Number of participants is mandatory";
        public const string InvalidNbParticipant = "Number of participants must be between 2 and 100";
        public const string MissingStartDate = "Start date is mandatory";
        public const string InvalidStartDate = "Start date must be in the future";
        public const string MissingEndDate = "End date is mandatory";
        public const string InvalidEndDate = "End date must be greather than start date";
        public const string MissingCreatorId = "Creator id is mandatory";

        public CreateHolidayCommandValidator()
        {
            RuleFor(query => query.Name)
                .NotEmpty().WithMessage(MissingName);

            RuleFor(query => query.NbOfParticipant)
                .NotEmpty().WithMessage(MissingNbParticipant)
                .Must(nbOfParticipant => 2 <= nbOfParticipant && nbOfParticipant <= 100).WithMessage(InvalidNbParticipant);

            RuleFor(query => query.StartDate)
                .NotEmpty().WithMessage(MissingStartDate)
                .Must(startDate => startDate != null && startDate.Value.Date > DateTimeOffset.Now.Date).WithMessage(InvalidStartDate);

            RuleFor(query => query.EndDate)
                .NotEmpty().WithMessage(MissingEndDate)
                .Must((command, endDate) => command.StartDate != null && endDate != null && endDate.Value.Date > command.StartDate.Value.Date).WithMessage(InvalidEndDate);

            RuleFor(query => query.CreatorId)
                .NotEmpty().WithMessage(MissingCreatorId);
        }
    }
}
