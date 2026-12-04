namespace Identity.Api.Controllers
{
    using Microsoft.AspNetCore.Antiforgery;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    using MediatR;

    using Identity.Application.Commands.AssignRole;
    using Identity.Application.Commands.ChangePassword; 
    using Identity.Application.Commands.EditProfile;
    using Identity.Application.Commands.LoginUser;
    using Identity.Application.Commands.RegisterClient;
    using Identity.Application.Commands.RegisterEmployee;
    using Identity.Application.Commands.RemoveRole;
    using Identity.Application.Commands.VerifyEmail;
    using Identity.Application.Commands.VerifyPhone;

    using Identity.Application.Queries.GetCurrentUser;
    using Identity.Application.Queries.GetEmployeeById;
    using Identity.Application.Queries.GetListQuery;
    using Identity.Application.Queries.GetUserById;
    using Identity.Application.Queries.GetUsersList;
 
    using SharedKernel.Security;

    [Route("api/[controller]")]
    public class IdentityController : BaseApiController
    {
        private readonly IMediator mediator;
        private readonly IAntiforgery antiforgery;
        private readonly IWebHostEnvironment environment;
        private readonly ICurrentUser currentUser;
        private readonly ILogger<IdentityController> logger;

        public IdentityController(
            IMediator mediator, 
            IAntiforgery antiforgery, 
            IWebHostEnvironment environment,
            ICurrentUser currentUser,
            ILogger<IdentityController> _logger)
        {
            this.mediator = mediator;
            this.antiforgery = antiforgery;
            this.environment = environment;
            this.currentUser = currentUser;
            this.logger = _logger;
        }

        [HttpGet("users")]
        [Authorize]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersListQuery query)
            => HandleResult(await mediator.Send(query));


        [HttpGet("users/{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetUserById(int id)
            => HandleResult(await mediator.Send(new GetUserByIdQuery { UserId = id }));

        [HttpGet("employee/{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetEmployeeById(int id)
            => HandleResult(await mediator.Send(new GetEmployeeByIdQuery { UserId = id }));

        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetList([FromQuery] GetListQuery query)
            => HandleResult(await mediator.Send(query));

        [HttpPost("register-client")]
        [AllowAnonymous]
        //[IgnoreAntiforgeryToken]
        public async Task<IActionResult> RegisterClient([FromBody] RegisterClientCommand command)
            => HandleResult(await mediator.Send(command));
            

        [HttpPost("register-employee")]
        [Authorize(Roles = "Boss")]
        public async Task<IActionResult> RegisterEmployee([FromBody] RegisterEmployeeCommand command)
            => HandleResult(await mediator.Send(command));

        [HttpPost("login")]
        [AllowAnonymous]
        //[IgnoreAntiforgeryToken]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await mediator.Send(command);
            if (result.IsFailure) 
                return HandleResult(result); 

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !environment.IsDevelopment(),
                SameSite = environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(8),
                Path = "/"
            };

            Response.Cookies.Append("access_token", result.Value.Token, cookieOptions);

            var tokens = this.antiforgery.GetAndStoreTokens(this.HttpContext);
            Response.Cookies.Append("XSRF-TOKEN", tokens.RequestToken!, new CookieOptions
            {
                HttpOnly = false,
                Secure = !environment.IsDevelopment(),
                SameSite = environment.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
                Path = "/"
            }); 
            return HandleResult(result);
        }

        [HttpPost("logout")]
        [Authorize]
        //[ValidateAntiForgeryToken]
        public IActionResult Logout()
        {  
            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("XSRF-TOKEN");

            logger.LogInformation("User logged out. UserId: {UserId}", currentUser.UserId);
            return Ok();
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
            => HandleResult(await mediator.Send(new GetCurrentUserQuery()));

        [HttpPut("edit-profile")]
        [Authorize]
        public async Task<IActionResult> EditProfile([FromBody] EditProfileCommand command)
            => HandleResult(await mediator.Send(command));

        [HttpPost("assign-role")]
        [Authorize(Roles = "Boss")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleCommand command)
            => HandleResult(await mediator.Send(command));

        [HttpPost("change-password")]
        [Authorize]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
            => HandleResult(await mediator.Send(command));

        [HttpDelete("remove-role")]
        [Authorize(Roles = "Boss")]
        public async Task<IActionResult> RemoveRole([FromBody] RemoveRoleCommand command)
            => HandleResult(await mediator.Send(command));

        [HttpPut("verify-email/{userId:int}")]
        [Authorize(Roles = "Boss")]
        public async Task<IActionResult> VerifyEmail(int userId)
            => HandleResult(await mediator.Send(
                new VerifyEmailCommand { UserId = userId }));


        [HttpPut("verify-phone/{userId:int}")]
        [Authorize(Roles = "Boss")]
        public async Task<IActionResult> VerifyPhone(int userId)
            => HandleResult(await mediator.Send(
                new VerifyPhoneCommand { UserId = userId }));
    }
}