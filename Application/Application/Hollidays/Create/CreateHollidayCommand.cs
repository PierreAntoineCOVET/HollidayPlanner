using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Hollidays.Create
{
    public record CreateHollidayCommand(string? Name, int? NbOfParticipant, DateTimeOffset? StartDate, DateTimeOffset? EndDate, Guid? CreatorId): IRequest<bool>;
}
