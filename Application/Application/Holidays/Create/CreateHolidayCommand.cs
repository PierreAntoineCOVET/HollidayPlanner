using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Holiday.Create
{
    public record CreateHolidayCommand(string? Name, int? NbOfParticipant, DateTimeOffset? StartDate, DateTimeOffset? EndDate, Guid? CreatorId): IRequest<bool>;
}
