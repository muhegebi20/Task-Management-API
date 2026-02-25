using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Task_Management_API.Data;
using Task_Management_API.Dtos;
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
        public IActionResult GetUsers()
        {
            var users = _context.Users.Select(u=>u.ToUserDto());
            return StatusCode(200, users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById( [FromRoute] int id)
        {
            var user = _context.Users.FirstOrDefault(u=>u.Id == id);
            if (user == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });
            return Ok(user.ToUserDto());
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDto user)
        {
            if (user == null) return BadRequest();
            var newUser = new User
            {
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                Role = Roles.Member,
            };
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Ok(newUser.ToUserDto());
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser([FromBody] UpdateUserDto user, [FromRoute] int id)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });
            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;

            _context.SaveChanges();
            return StatusCode(200, existingUser.ToUserDto());
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            var user = _context.Users.FirstOrDefault(u=>u.Id == id);
            if (user == null) return BadRequest();
            _context.Users.Remove(user);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPatch("{id}")]
        public IActionResult UpdatePartially([FromRoute] int id, [FromBody] JsonPatchDocument<UpdateUserDto> userDoc)
        {
            if (userDoc == null) return BadRequest();

            var existingUserEntity = _context.Users.FirstOrDefault(u => u.Id == id);
            if (existingUserEntity == null) return NotFound(new { StatusCode = 404, message = "User Not Found" });

            // map entity -> DTO
            var userToPatch = new UpdateUserDto
            {
                Name = existingUserEntity.Name,
                Email = existingUserEntity.Email,
                Role = existingUserEntity.Role
            };

            // apply patch to DTO
            userDoc.ApplyTo(userToPatch, ModelState);

            // validate patched DTO
            if (!TryValidateModel(userToPatch))
                return ValidationProblem(ModelState);

            // map DTO -> entity
            existingUserEntity.Name = userToPatch.Name;
            existingUserEntity.Email = userToPatch.Email;
            existingUserEntity.Role = userToPatch.Role;

            _context.SaveChanges();

            return Ok(existingUserEntity.ToUserDto());
        }
    }
}
