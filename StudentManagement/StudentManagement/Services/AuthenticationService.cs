using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class AuthenticationService
    {
        private readonly AppDbContext _context;
        private User? _currentUser;

        public AuthenticationService(AppDbContext context)
        {
            _context = context;
        }

        public User? CurrentUser => _currentUser;

        public async Task<(bool Success, string Message, User? User)> LoginAsync(string username, string password)
        {
            try
            {
                var passwordHash = HashPassword(password);
                var user = await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.Student)
                    .Include(u => u.Lecturer)
                    .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == passwordHash);

                if (user == null)
                    return (false, "Tên đăng nhập hoặc mật khẩu không đúng!", null);

                if (!user.IsActive)
                    return (false, "Tài khoản đã bị vô hiệu hóa!", null);

                user.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();
                _currentUser = user;

                return (true, "Đăng nhập thành công!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        public void Logout() => _currentUser = null;

        public bool IsLoggedIn() => _currentUser != null;

        public bool HasRole(string roleName) => _currentUser?.Role?.RoleName == roleName;

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "");
        }
    }
}