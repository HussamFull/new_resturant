using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestaurantApp.Data.Models;
using System.Collections.Generic; // أضف هذا
using System.Linq; // أضف هذا

namespace RestaurantApp.Data.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AppUser?> GetUserByUsernameAsync(string username)
        {
            try
            {
                return await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Username == username);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by username");
                return null;
            }
        }

        // جديد: الحصول على مستخدم بالـ ID
        public async Task<AppUser?> GetUserByIdAsync(int id)
        {
            try
            {
                return await _context.AppUsers.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {UserId}", id);
                return null;
            }
        }

        // جديد: الحصول على جميع المستخدمين
        public async Task<List<AppUser>> GetAllUsersAsync()
        {
            try
            {
                return await _context.AppUsers.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users.");
                return new List<AppUser>(); // إرجاع قائمة فارغة عند الخطأ
            }
        }


        public async Task<AppUser?> ValidateUserAsync(string username, string password)
        {
            try
            {
                var user = await GetUserByUsernameAsync(username);
                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    return user;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating user");
                return null;
            }
        }

        public async Task<bool> CreateUserAsync(AppUser user)
        {
            try
            {
                // Check if username already exists
                if (await _context.AppUsers.AnyAsync(u => u.Username == user.Username))
                {
                    _logger.LogWarning("Attempt to create user with existing username: {Username}", user.Username);
                    return false;
                }

                // Hash the password
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user {Username}", user.Username);
                return false;
               
            }
        }


        // جديد: تحديث بيانات المستخدم
        public async Task<bool> UpdateUserAsync(AppUser user)
        {
            try
            {
                var existingUser = await _context.AppUsers.FindAsync(user.Id);
                if (existingUser == null)
                {
                    _logger.LogWarning("Attempt to update non-existent user with ID: {UserId}", user.Id);
                    return false; // المستخدم غير موجود
                }

                // تحقق من أن اسم المستخدم الجديد (إن وجد) لا يخص مستخدمًا آخر
                if (existingUser.Username != user.Username &&
                    await _context.AppUsers.AnyAsync(u => u.Username == user.Username))
                {
                    _logger.LogWarning("Attempt to update user {UserId} to an existing username: {Username}", user.Id, user.Username);
                    return false; // اسم المستخدم الجديد موجود بالفعل
                }

                // قم بتحديث الخصائص التي تريد السماح بتعديلها
                existingUser.Username = user.Username;
                existingUser.Role = user.Role;

                // فقط قم بتحديث كلمة المرور إذا تم توفير كلمة مرور جديدة (غير فارغة)
                // في الواجهة الأمامية، إذا قام المستخدم بتعديل كلمة المرور، ستمررها هنا.
                // إذا لم يُدخل كلمة مرور جديدة، يجب أن تمرر قيمة فارغة أو null لـ PasswordHash من الواجهة الأمامية.
                // هنا نفترض أن 'user.PasswordHash' سيحتوي على كلمة المرور الجديدة فقط إذا تم إدخالها
                if (!string.IsNullOrEmpty(user.PasswordHash) && user.PasswordHash != existingUser.PasswordHash)
                {
                    existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
                }

                _context.AppUsers.Update(existingUser); // Update the entity
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID: {UserId}", user.Id);
                return false;
            }
        }

        // جديد: حذف المستخدم
        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var userToDelete = await _context.AppUsers.FindAsync(id);
                if (userToDelete == null)
                {
                    _logger.LogWarning("Attempt to delete non-existent user with ID: {UserId}", id);
                    return false; // المستخدم غير موجود
                }

                _context.AppUsers.Remove(userToDelete);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
                return false;
            }
        }
    }
} 