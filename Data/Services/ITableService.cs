using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantApp.Data.Models;

namespace RestaurantApp.Data.Services
{
    // تعداد لنتائج عمليات الطاولة
    public enum TableOperationResult
    {
        Success,
        DuplicateName,
        NotFound,
        Error
    }

    public interface ITableService
    {
        Task<List<Table>> GetAvailableTablesAsync();
        Task<Table?> GetTableByIdAsync(int id);
        Task<List<Table>> GetAllTablesAsync();

        // تغيير نوع الإرجاع لتقديم تفاصيل أكثر عن سبب الفشل
        Task<TableOperationResult> AddTableAsync(Table table);
        Task<TableOperationResult> UpdateTableAsync(Table table);

        Task<bool> DeleteTableAsync(int id);

        // تغيير نوع الإرجاع ليتناسق مع دوال الإضافة والحذف والتعديل الأخرى (يعيد bool)
        Task<bool> UpdateTableStatusAsync(int id, bool isOccupied);
        Task<List<Table>> GetOccupiedTablesAsync();
    }
}