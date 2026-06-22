using Application.Users.Delete;
using Application.Users.List;
using Application.Users.Login;
using Application.Users.Register;
using Domain.Authorizations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator Mediator;
        private readonly UserManager<User> UserManager;
        private readonly IWebHostEnvironment WebHostEnvironment;

        public UsersController(IMediator mediator, UserManager<User> userManager, IWebHostEnvironment webHostEnvironment)
        {
            Mediator = mediator;
            UserManager = userManager;
            WebHostEnvironment = webHostEnvironment;
        }

        [HttpPut]
        public async Task<IActionResult> Register(RegisterCommand registerCommand)
        {
            var registrationResponse = await Mediator.Send(registerCommand);

            if (registrationResponse.Success)
            {
                return Created();
            }
            else
            {
                return BadRequest(new { RegistrationErrors = registrationResponse.ErrorMessage });
            }
        }

        [HttpDelete("{email}")]
        [Authorize]
        public async Task<IActionResult> DeleteOne(string email)
        {
            var user = await UserManager.GetUserAsync(User);

            if (user is null)
            {
                return Unauthorized();
            }

            var roles = await UserManager.GetRolesAsync(user);

            if (!roles.Contains(Role.Administrator) 
                && !(user.Email == email))
            {
                return Unauthorized();
            }

            var deleteCommand = new DeleteCommand(email);
            var registrationResponse = await Mediator.Send(deleteCommand);

            if (registrationResponse)
            {
                return NoContent();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        [Authorize(Roles = Role.Administrator)]
        public async Task<IActionResult> DeleteAll()
        {
            if (!WebHostEnvironment.IsDevelopment())
            {
                return NotFound();
            }

            var user = await UserManager.GetUserAsync(User);

            if (user is null)
            {
                return Unauthorized();
            }

            var deleteCommand = new DeleteCommand(null);

            var registrationResponse = await Mediator.Send(deleteCommand);

            if (registrationResponse)
            {
                return NoContent();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("session")]
        public async Task<IActionResult> LogIn([FromQuery] LoginQuery loginUserQuery)
        {
            var token = await Mediator.Send(loginUserQuery);

            if (string.IsNullOrWhiteSpace(token))
            {
                return Unauthorized();
            }

            return Ok(new { AccessToken = token });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> List()
        {
            var users = await Mediator.Send(new ListUsersQuery());

            return Ok(users);
        }
    }
}
