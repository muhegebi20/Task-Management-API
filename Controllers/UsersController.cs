using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.UserDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;

namespace Task_Management_API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TaskContext _context;
        public UsersController(TaskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => u.ToUserDto())
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task< IActionResult> GetUserById( [FromRoute] int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=>u.Id == id);
            if (user == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });
            return Ok(user.ToUserDto());
        }

        [HttpPost]
        public async Task< IActionResult> CreateUser([FromBody] CreateUserDto user)
        {
            if (user == null) return BadRequest();
            var newUser = new User
            {
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                Role = Roles.Member,
            };
            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser.ToUserDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto user, [FromRoute] int id)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existingUser == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });
            existingUser.Name = user.Name;
            existingUser.Email = user.Email;

            await _context.SaveChangesAsync();
            return StatusCode(200, existingUser.ToUserDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u=>u.Id == id);
            if (user == null) return BadRequest();
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatePartially([FromRoute] int id, [FromBody] JsonPatchDocument<UpdateUserDto> userDoc)
        {
            if (userDoc == null) return BadRequest();

            var existingUserEntity = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existingUserEntity == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });

            // map entity -> DTO
            UpdateUserDto userToPatch = new() { Email = existingUserEntity.Email, Name= existingUserEntity.Name};

            // apply patch to DTO
            userDoc.ApplyTo(userToPatch, ModelState);

            // validate patched DTO
            if (!TryValidateModel(userToPatch))
                return ValidationProblem(ModelState);

            // map DTO -> entity
            existingUserEntity.Name = userToPatch.Name;
            existingUserEntity.Email = userToPatch.Email;

             await _context.SaveChangesAsync();

            return Ok(existingUserEntity.ToUserDto());
        }
    }
}
