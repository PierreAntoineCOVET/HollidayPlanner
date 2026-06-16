using Application.Hollidays.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HollidaysController : ControllerBase
    {
        private readonly IMediator Mediator;

        public HollidaysController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPut]
        public async Task<IActionResult> Create(CreateHollidayCommand createHollidayCommand)
        {
            bool success = await Mediator.Send(createHollidayCommand);

            if (!success)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }

            return Created();
        }
    }
}
