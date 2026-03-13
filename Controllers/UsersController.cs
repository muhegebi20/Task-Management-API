using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.UserDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles="Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task< IActionResult> GetUserById( [FromRoute] int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });
            return Ok(user);
        }

        [HttpPost]
        [Authorize]
        public async Task< IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        {
            var user = await _userService.CreateUserAsync(userDto);
            if (user == null) return BadRequest("Kullanici olusturulamadi");
            return Ok(user);
        }

        [HttpPut("{userId}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto userDto, [FromRoute] int userId)
        {
            var user = await _userService.UpdateUserAsync(userDto, userId);
            if (user == null) return BadRequest("Kullanici bilgisi guncellenemedi.");
            return Ok(user);
        }

        [HttpDelete("{userId}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser([FromRoute] int userId)
        {
            var userDeleted = await _userService.DeleteUserAsync(userId);
            if (!userDeleted) return BadRequest("Kullanici bulunamadi.");
            return NoContent();
        }

        [HttpPatch("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdatePartially([FromRoute] int id, [FromBody] JsonPatchDocument<UpdateUserDto> userDoc)
        {
            var user = await _userService.UpdateUserPartiallyAsync(id, userDoc);
            if (user == null) return BadRequest("Girdiginiz bilgilerin dogru oldugundan emin olunuz");
            return Ok(user);
        }
    }
}
