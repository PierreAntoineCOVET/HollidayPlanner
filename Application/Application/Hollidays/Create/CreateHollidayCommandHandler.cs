using MediatR;

namespace Application.Hollidays.Create
{
    public class CreateHollidayCommandHandler : IRequestHandler<CreateHollidayCommand, bool>
    {
        public Task<bool> Handle(CreateHollidayCommand request, CancellationToken cancellationToken)
        {

            return Task.FromResult(true);
        }
    }
}
