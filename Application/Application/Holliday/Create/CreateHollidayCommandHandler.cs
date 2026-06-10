using Application.User.Register;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Holliday.Create
{
    public class CreateHollidayCommandHandler : IRequestHandler<CreateHollidayCommand, bool>
    {
        public Task<bool> Handle(CreateHollidayCommand request, CancellationToken cancellationToken)
        {

            return Task.FromResult(true);
        }
    }
}
