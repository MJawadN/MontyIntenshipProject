using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoListProject.Data;
using ToDoListProject.DTO;
using ToDoListProject.Model;
using ToDoListProject.Services;
using Xunit;

namespace ToDoListProject.Tests.Services
{
    public class AuthServiceTests : IDisposable
    {
        private readonly ToDoListContext _context;
        private readonly IConfiguration _configuration;
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            // Setup InMemory DbContext with unique DB name
            var options = new DbContextOptionsBuilder<ToDoListContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ToDoListContext(options);

            // Seed a user for login tests
            SeedUsers();

            // Setup IConfiguration with JWT settings for token creation
            var inMemorySettings = new Dictionary<string, string> {
                {"AppSettings:Token", "YourSuperSecretKeyForTesting12345mlmlsdmksdmvksmvksmvsmvksdvmkdsmvksdmvckmsmk"},
                {"AppSettings:Issuer", "TestIssuer"},
                {"AppSettings:Audience", "TestAudience"}
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            // Instantiate service with real DbContext and config
            _service = new AuthService(_context, _configuration);
        }

        private void SeedUsers()
        {
            var passwordHasher = new PasswordHasher<User>();

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser"
            };

            user.Password = passwordHasher.HashPassword(user, "password123");

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        [Fact]
        public async Task LoginAsync_ValidUser_ReturnsTokenResponse()
        {
            // Arrange
            var loginRequest = new UserDTO { Username = "testuser", Password = "password123" };

            // Act
            var result = await _service.LoginAsync(loginRequest);

            // Assert
            Assert.NotNull(result);
            Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
            Assert.False(string.IsNullOrWhiteSpace(result.RefreshToken));
        }

        [Fact]
        public async Task LoginAsync_UserNotFound_ReturnsNull()
        {
            // Arrange
            var loginRequest = new UserDTO { Username = "missinguser", Password = "any" };

            // Act
            var result = await _service.LoginAsync(loginRequest);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginAsync_WrongPassword_ReturnsNull()
        {
            // Arrange
            var loginRequest = new UserDTO { Username = "testuser", Password = "wrongpassword" };

            // Act
            var result = await _service.LoginAsync(loginRequest);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task RegisterAsync_NewUser_ReturnsUser()
        {
            // Arrange
            var newUserDto = new UserDTO { Username = "newuser", Password = "newpassword123" };

            // Act
            var result = await _service.RegisterAsync(newUserDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(newUserDto.Username, result.Username);
            Assert.False(string.IsNullOrWhiteSpace(result.Password));

            // Verify user is actually saved in DB
            var userInDb = await _context.Users.FirstOrDefaultAsync(u => u.Username == newUserDto.Username);
            Assert.NotNull(userInDb);
        }

        [Fact]
        public async Task RegisterAsync_UserExists_ReturnsNull()
        {
            // Arrange
            var existingUserDto = new UserDTO { Username = "testuser", Password = "any" };

            // Act
            var result = await _service.RegisterAsync(existingUserDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task RefreshTokensAsync_ValidToken_ReturnsNewTokens()
        {
            // Arrange
            var user = await _context.Users.FirstAsync(u => u.Username == "testuser");
            user.RefreshToken = "validtoken";
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(1);
            await _context.SaveChangesAsync();

            var request = new RefreshTokenRequestDTO
            {
                UserId = user.Id,
                RefreshToken = "validtoken"
            };

            // Act
            var result = await _service.RefreshTokensAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.False(string.IsNullOrEmpty(result.AccessToken));
            Assert.False(string.IsNullOrEmpty(result.RefreshToken));
        }

        [Fact]
        public async Task RefreshTokensAsync_InvalidToken_ReturnsNull()
        {
            // Arrange
            var user = await _context.Users.FirstAsync(u => u.Username == "testuser");
            user.RefreshToken = "othertoken";
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(1);
            await _context.SaveChangesAsync();

            var request = new RefreshTokenRequestDTO
            {
                UserId = user.Id,
                RefreshToken = "invalidtoken"
            };

            // Act
            var result = await _service.RefreshTokensAsync(request);

            // Assert
            Assert.Null(result);
        }

        // Dispose DbContext to free resources after tests
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
