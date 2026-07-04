using IdentityService.Data;
using IdentityService.DTOs;
using IdentityService.Models;
using IdentityService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IdentityService.Services
{
    public class UserService : IUserService
    {
        private readonly IdentityDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly ILogger<UserService> _logger;
        private readonly IConfiguration _configuration;

        public UserService(IdentityDbContext context, ITokenService tokenService, ILogger<UserService> logger, IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> Authenticate(string userName, string password)
        {
            _logger.LogInformation("Post/ authenticate called for userName {UserName}", userName);
            var user = await _context.Users.SingleOrDefaultAsync(x => x.UserName == userName && x.Password == HashPassword(password));

            if (user == null)
            {
                _logger.LogWarning("Login attempt failed: User not found for userName {UserName}", userName);
                return null;
            }

            var token = _tokenService.GenerateToken(user.Id, user.Email, user.UserName, user.Role);
            var expiryMinutes = _configuration.GetValue<int>("JwtSettings:ExpiryMinutes", 60);

            _logger.LogInformation("User {UserId} authenticated successfully", user.Id);

            return new LoginResponseDto
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiryMinutes * 60,
                User = MapToResponseDto(user)
            };
        }

        public async Task<UserResponseDto> AddUser(UserCreateDto createDto)
        {
            _logger.LogInformation("Post/ add user called");
            if (await _context.Users.AnyAsync(x => x.UserName == createDto.UserName))
            {
                _logger.LogWarning("User registration failed: UserName already exists {UserName}", createDto.UserName);
                throw new ArgumentException($"user {createDto.UserName} is already registered.");
            }

            var user = new User
            {
                Id = createDto.Id,
                FullName = createDto.FullName,
                UserName = createDto.UserName,
                Email = createDto.Email,
                Password = HashPassword(createDto.Password),
                PhoneNumber = createDto.PhoneNumber,
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User created with ID: {UserId}", user.Id);
            return MapToResponseDto(user);
        }

        public async Task<bool> DeleteUser(string id)
        {
            _logger.LogInformation("Delete/ delete user called");
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == id);
            if (user == null) return false;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAll()
        {
            _logger.LogInformation("Get/ get all users called");
            var users = await _context.Users.ToListAsync();
            return users.Select(MapToResponseDto);
        }

        public async Task<UserResponseDto> GetById(string id)
        {
            _logger.LogInformation("Get/ get user by id: {userId}", id);
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == id);
            return user != null ? MapToResponseDto(user) : null;
        }

        public async Task<UserResponseDto> UpdateUser(string id, UserUpdateDto updateDto)
        {
            _logger.LogInformation("Put/ update user called");
            var existingUser = await _context.Users.SingleOrDefaultAsync(x => x.Id == id);
            if (existingUser == null) return null;

            if (updateDto.UserName != null && updateDto.UserName != existingUser.UserName)
            {
                if (await _context.Users.AnyAsync(x => x.UserName == updateDto.UserName))
                {
                    _logger.LogWarning("User update failed: UserName already exists {UserName}", updateDto.UserName);
                    throw new ArgumentException($"user {updateDto.UserName} is already registered.");
                }
                existingUser.UserName = updateDto.UserName;
            }

            if (updateDto.FullName != null) existingUser.FullName = updateDto.FullName;
            if (updateDto.Email != null) existingUser.Email = updateDto.Email;
            if (updateDto.PhoneNumber != null) existingUser.PhoneNumber = updateDto.PhoneNumber;

            await _context.SaveChangesAsync();
            return MapToResponseDto(existingUser);
        }

        private static UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            };
        }

        private static string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}
