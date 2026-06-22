using MediatR;

namespace Application.Holiday.Create
{
    public class CreateHolidayCommandHandler : IRequestHandler<CreateHolidayCommand, bool>
    {
        public Task<bool> Handle(CreateHolidayCommand request, CancellationToken cancellationToken)
        {

            return Task.FromResult(true);
        }
    }
}
