using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.AuthDTO;
using Task_Management_API.Dtos.UserDTO;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class AuthServices: IAuthService
    {
        private readonly TaskContext _context;
        private readonly PasswordHasher<User> _paswordHasher;
        private readonly TokenServices _tokenServices;
        public AuthServices(TaskContext contex, TokenServices tokenServices)
        {
            _context = contex;
            _tokenServices = tokenServices;
            _paswordHasher = new PasswordHasher<User>();
        }

        public async Task<string> Login(LoginDto dto)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u=>u.Email==dto.Email);
            if (existingUser == null) return null;
            if(_paswordHasher.VerifyHashedPassword(existingUser, existingUser.Password, dto.Password) == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid Credentials.");
            }

            return _tokenServices.CreateToken(new()
            {
                Id = existingUser.Id,
                Email = existingUser.Email,
                Role = existingUser.Role,
            });
        }

        public async Task<string> Register(RegisterDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u=>u.Email == dto.Email);
            if (userExists) return null;
            var user = new User
            {
                Email = dto.Email,
                Role = Roles.Member
            };
            var passswordHash = _paswordHasher.HashPassword(user, dto.Password);
            user.Password = passswordHash;
            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
            return _tokenServices.CreateToken(new()
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
            });
        }
    }
}
