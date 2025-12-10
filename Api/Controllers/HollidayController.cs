using Application.Holliday.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HollidayController : ControllerBase
    {
        private readonly IMediator Mediator;

        public HollidayController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPut("create")]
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
