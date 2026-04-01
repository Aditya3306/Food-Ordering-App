using FoodOrderingApp.Data;
using FoodOrderingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingApp.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Register a new user. Returns null if email already exists.
        /// </summary>
        public async Task<User?> RegisterAsync(string name, string email, string? phone, string password)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return null;

            var user = new User
            {
                Name = name,
                Email = email,
                Phone = phone,
                PasswordHash = DbInitializer.HashPassword(password),
                Role = "Customer"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        /// <summary>
        /// Authenticate user by email and password. Returns the user or null.
        /// </summary>
        public async Task<User?> LoginAsync(string email, string password)
        {
            var hash = DbInitializer.HashPassword(password);
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == hash);
        }

        /// <summary>
        /// Get user by ID.
        /// </summary>
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        /// <summary>
        /// Get user by email.
        /// </summary>
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
