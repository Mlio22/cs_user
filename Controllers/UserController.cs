using DTOs;
using Microsoft.AspNetCore.Mvc;
using Models;
using Services;
using Utils;
using Utils.Validators;

namespace Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        // use DI to inject service into controller
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            return Ok(_userService.GetUsers());
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                return Ok(_userService.GetUserById(id));
            }
            catch (ApiException ex)
            {
                return StatusCode(ex.StatusCode, new { code = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        code = "internal_server_error",
                        message = "An unexpected error occurred.",
                    }
                );
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult InsertUser([FromBody] UserDTO user)
        {
            // use validators to check user data before inserting data
            var errors = UserValidator.Validate(user);
            if (errors.Count > 0)
            {
                return BadRequest(new ValidationProblemDetails(errors));
            }

            try
            {
                _userService.Insert(user);
                return Created($"/api/users/{user.Email}", user);
            }
            catch (ApiException ex)
            {
                return StatusCode(ex.StatusCode, new { code = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        code = "internal_server_error",
                        message = "An unexpected error occurred.",
                    }
                );
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult UpdateUser(int id, [FromBody] UserDTO user)
        {
            // use validators to check user data before updating data
            var errors = UserValidator.Validate(user);
            if (errors.Count > 0)
            {
                return BadRequest(new ValidationProblemDetails(errors));
            }

            try
            {
                _userService.UpdateUser(id, user);
                return NoContent();
            }
            catch (ApiException ex)
            {
                return StatusCode(ex.StatusCode, new { code = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        code = "internal_server_error",
                        message = "An unexpected error occurred.",
                    }
                );
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                _userService.DeleteUser(id);
                return NoContent();
            }
            catch (ApiException ex)
            {
                return StatusCode(ex.StatusCode, new { code = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        code = "internal_server_error",
                        message = "An unexpected error occurred.",
                    }
                );
            }
        }
    }
}
