using Application.User.Login;
using Application.User.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator Mediator;

        public UserController(IMediator mediator)
        {
            Mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginQuery loginUserQuery)
        {
            var token = await Mediator.Send(loginUserQuery);

            if (string.IsNullOrWhiteSpace(token))
            {
                return Unauthorized();
            }

            return Ok(new { AccessToken = token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCommand registerCommand)
        {
            var registrationResponse = await Mediator.Send(registerCommand);

            if (registrationResponse.Success)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { RegistrationErrors = registrationResponse.ErrorMessage });
            }

        }
    }
}
