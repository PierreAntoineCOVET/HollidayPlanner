using Application.Holiday.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HolidaysController : ControllerBase
    {
        private readonly IMediator Mediator;

        public HolidaysController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPut]
        public async Task<IActionResult> Create(CreateHolidayCommand createHolidayCommand)
        {
            bool success = await Mediator.Send(createHolidayCommand);

            if (!success)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError);
            }

            return Created();
        }
    }
}
