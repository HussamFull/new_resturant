using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data.Models;
using System.Threading.Tasks;
using System.Collections.Generic; // أضف هذا لاستخدام List

namespace RestaurantApp.Data.Services
{
    public interface IUserService
    {
        Task<AppUser?> GetUserByUsernameAsync(string username);

        Task<AppUser?> GetUserByIdAsync(int id); // جديد: للحصول على مستخدم بالـ ID
        Task<List<AppUser>> GetAllUsersAsync(); // جديد: للحصول على جميع المستخدمين


        Task<AppUser?> ValidateUserAsync(string username, string password);
        Task<bool> CreateUserAsync(AppUser user);

        Task<bool> UpdateUserAsync(AppUser user); // جديد: لتحديث بيانات المستخدم
        Task<bool> DeleteUserAsync(int id); // جديد: لحذف المستخدم
    }
} 