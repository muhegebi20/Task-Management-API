using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Task_Management_API.Data;
using Task_Management_API.Dtos.AuthDTO;
using Task_Management_API.Dtos.UserDTO;
using Task_Management_API.Mapper;
using Task_Management_API.Models;
using Task_Management_API.Services.Interfaces;

namespace Task_Management_API.Services
{
    public class UserService : IUserService
    {
        private readonly TaskContext _context;
        private readonly ICurrentUserService _currentUserService;
        public UserService(TaskContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }
        public async Task<UserDto> CreateUserAsync(CreateUserDto userDto)
        {
            var hashPassword = new PasswordHasher<CreateUserDto>().HashPassword(userDto, userDto.Password);
            if (userDto == null) return null;
            var newUser = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Password = hashPassword,
                Role = Roles.Member,
            };
            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return  newUser.ToUserDto();
        }
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UserDto> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;
            return user.ToUserDto();
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            var users = await _context.Users
                .Select(u => u.ToUserDto())
                .ToListAsync();

            return users;
        }

        public async Task<UserDto> UpdateUserAsync(UpdateUserDto userDto, int userId)
        {
            if (userDto == null) throw new Exception("Bos alanlari doldurunuz!");
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (existingUser == null) throw new Exception("Kullanici bulunamadi!");
            if (_currentUserService.UserId != existingUser.Id.ToString()) throw new Exception("Bu bilgi guncellemeye yetkiniz yok!");
            existingUser.Name = userDto.Name;
            existingUser.Email = userDto?.Email;

            await _context.SaveChangesAsync();
            return existingUser.ToUserDto();
        }

        public async Task<UserDto> UpdateUserPartiallyAsync(int userId, JsonPatchDocument<UpdateUserDto> userDoc)
        {
            if (userDoc == null) return null;

            var existingUserEntity = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (existingUserEntity == null) return null;

            // map entity -> DTO
            UpdateUserDto userToPatch = new() { Email = existingUserEntity.Email, Name = existingUserEntity.Name };

            // apply patch to DTO
            userDoc.ApplyTo(userToPatch);

            // map DTO -> entity
            existingUserEntity.Name = userToPatch.Name;
            existingUserEntity.Email = userToPatch.Email;

            await _context.SaveChangesAsync();

            return existingUserEntity.ToUserDto();
        }
    }
}
