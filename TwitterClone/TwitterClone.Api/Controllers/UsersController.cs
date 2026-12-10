using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Attributes;
using TwitterClone.Api.Extensions;
using TwitterClone.Application.DTOs;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Constants;


namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        // GET /api/users/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(ResponseUserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMe()
        {
            var user = _userService.GetUserById(User.GetUserId());
            return user is null ? NotFound() : Ok(user);
        }


        // PUT /api/users/me
        [HttpPut("me")]
        [ProducesResponseType(typeof(ResponseUserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateMe([FromBody] UpdateUserDto updateUserDto)
        {
            var user = _userService.UpdateUser(User.GetUserId(), updateUserDto);
            return user is null ? NotFound() : Ok(user);
        }


        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userService.GetUsers();
            if (users.Count == 0)
            {
                return NotFound("No users found.");
            }
            return Ok(users);
        }

        [HttpGet("userId:{userId}")]
        public IActionResult GetUserById([FromRoute] Guid userId)
        {
            var userFound = _userService.GetUserById(userId);

            if (userFound == null)
            {
                return NotFound($"User not found: {userId}");
            }

            return Ok(userFound);
        }

        [HttpPost]

        public IActionResult CreateUser([FromBody] CreateUserDto createUserDto)
        {


            var userCreated = _userService.CreateUser(createUserDto);
            if (userCreated == null)
            {
                return BadRequest("User creation failed. Please check the provided data.");
            }

            return Ok(userCreated);
        }


        [HttpPut("userId:{userId}")]
        public IActionResult UpdateUser([FromRoute] Guid userId, [FromBody] UpdateUserDto updateUserDto)
        {
            var updatedUser = _userService.UpdateUser(userId, updateUserDto);
            if (updatedUser == null)
            {
                return BadRequest("User update failed. Please check the provided data.");
            }
            return Ok(updatedUser);
        }

        [HttpPatch("userId:{userId}")]

        //public IActionResult PatchUser(
        //    [FromRoute] Guid userId,
        //    [FromBody] PatchUpdateUserDto patchUpdateUserDto)
        //{

        //    var user = _userService.PatchUser(userId, patchUpdateUserDto);

        //    if (user == null)
        //    {
        //        return NotFound($"User not found: {userId}");
        //    }

        //    return Ok(user);
        //}

        [HttpDelete("userId:{userId}")]
        public IActionResult DeleteUser([FromRoute] Guid userId)
        {
            var deletedUser = _userService.DeleteUser(userId);

            if (!deletedUser)
            {
                return NotFound($"User not found: {userId}");
            }

            return Ok($"User successfully deleted: {userId}");
        }

        // PUT /api/users/{id}/roles   body: { "roles": ["Moderator"] }
        [HttpPut("{id}/roles")]
        [HasPermission(PermissionNames.RolesManage)]
        [ProducesResponseType(typeof(ResponseUserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult SetRoles([FromRoute] Guid id, [FromBody] SetUsersRoleDto setUserRolesDto)
        {
            var result = _userService.SetRoles(
                User.GetUserId(),
                User.IsInRole(RoleNames.SuperAdmin),
                id,
                setUserRolesDto.Roles);

            return result.Status switch
            {
                SetRolesStatus.Ok => Ok(result.User),
                SetRolesStatus.NotFound => NotFound(),
                SetRolesStatus.InvalidRole => BadRequest(new { field = "roles", message = result.Error }),
                _ => StatusCode(StatusCodes.Status403Forbidden, new { field = "roles", message = result.Error }),
            };
        }




    }
}
