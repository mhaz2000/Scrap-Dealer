using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrapDealer.Application.Commands.Users;
using ScrapDealer.Application.DTO;
using ScrapDealer.Application.Queries.Users;
using ScrapDealer.Infrastructure;
using ScrapDealer.Shared.Abstractions.Commands;
using ScrapDealer.Shared.Abstractions.Queries;
using ScrapDealer.Shared.Models;
using ScrapDealer.Shared.SystemPermissions;

namespace ScrapDealer.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public UsersController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Post([FromBody] CreateUserCommand command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return BaseOk();
        }

        //[HasPermission(Permissions.Users.ViewAll)]
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<UserDto>>> Get([FromQuery] GetUsersQuery query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return OkOrNotFound(result);
        }

        [HttpGet("Profile")]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            var result = await _queryDispatcher.QueryAsync(new GetUserProfileQuery(UserId));
            return OkOrNotFound(result);
        }

        [HttpGet("State")]
        public async Task<ActionResult<UserStateDto>> GetUserState()
        {
            var result = await _queryDispatcher.QueryAsync(new GetUserStateQuery(UserId));
            return OkOrNotFound(result);
        }

        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            await _commandDispatcher.DispatchAsync(command with { UserId = UserId });
            return BaseOk();
        }

        [Authorize(Roles = "Admin,Support")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            await _commandDispatcher.DispatchAsync(new RemoveUserCommand(id));
            return BaseOk();
        }
    }
}
