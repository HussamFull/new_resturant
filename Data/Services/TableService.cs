using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using new_resturant.Data;
using RestaurantApp.Data.Models;
using RestaurantApp.Data.Services; // تأكد من استيراد هذا namespace
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantApp.Data.Services
{
    public class TableService : ITableService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TableService> _logger;

        public TableService(AppDbContext context, ILogger<TableService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Table>> GetAvailableTablesAsync()
        {
            try
            {
                return await _context.Tables.Where(t => t.IsAvailable).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available tables.");
                return new List<Table>();
            }
        }

        public async Task<Table?> GetTableByIdAsync(int id)
        {
            try
            {
                return await _context.Tables.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting table by ID: {TableId}", id);
                return null;
            }
        }

        public async Task<List<Table>> GetAllTablesAsync()
        {
            try
            {
                return await _context.Tables.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all tables.");
                return new List<Table>();
            }
        }

        // تم تعديل نوع الإرجاع
        public async Task<TableOperationResult> AddTableAsync(Table table)
        {
            try
            {
                // التحقق من وجود اسم الطاولة (إذا كان يجب أن يكون فريداً)
                var existingTable = await _context.Tables.FirstOrDefaultAsync(t => t.Name == table.Name);
                if (existingTable != null)
                {
                    _logger.LogWarning("Attempted to add a table with an existing name: {TableName}", table.Name);
                    return TableOperationResult.DuplicateName; // اسم الطاولة موجود بالفعل
                }

                _context.Tables.Add(table);
                await _context.SaveChangesAsync();
                return TableOperationResult.Success;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "DbUpdateException occurred while adding table '{TableName}'. Inner message: {InnerExceptionMessage}",
                                 table.Name, ex.InnerException?.Message);
                return TableOperationResult.Error; // خطأ في قاعدة البيانات
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while adding table '{TableName}'. Message: {ErrorMessage}",
                                 table.Name, ex.Message);
                return TableOperationResult.Error; // أي استثناء آخر
            }
        }

        // تم تعديل نوع الإرجاع
        public async Task<TableOperationResult> UpdateTableAsync(Table table)
        {
            try
            {
                var existingTable = await _context.Tables.FindAsync(table.Id);
                if (existingTable == null)
                {
                    _logger.LogWarning("Attempt to update non-existent table with ID: {TableId}", table.Id);
                    return TableOperationResult.NotFound; // لم يتم العثور على الطاولة
                }

                // التحقق من الاسم المكرر عند التحديث (إذا تغير الاسم وكان مكررًا)
                var tableWithSameName = await _context.Tables.FirstOrDefaultAsync(t => t.Name == table.Name && t.Id != table.Id);
                if (tableWithSameName != null)
                {
                    _logger.LogWarning("Attempted to update table ID {TableId} with an existing name: {TableName}", table.Id, table.Name);
                    return TableOperationResult.DuplicateName; // الاسم الجديد مكرر
                }

                existingTable.Name = table.Name;
                existingTable.Capacity = table.Capacity;
                existingTable.IsAvailable = table.IsAvailable;
                existingTable.TableNumber = table.TableNumber; // تأكد من وجود هذه الخاصية في Model الخاص بك

                _context.Tables.Update(existingTable);
                await _context.SaveChangesAsync();
                return TableOperationResult.Success;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "DbUpdateException occurred while updating table '{TableName}' with ID {TableId}. Inner message: {InnerExceptionMessage}",
                                 table.Name, table.Id, ex.InnerException?.Message);
                return TableOperationResult.Error;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating table with ID: {TableId}. Message: {ErrorMessage}",
                                 table.Id, ex.Message);
                return TableOperationResult.Error;
            }
        }

        public async Task<bool> DeleteTableAsync(int id)
        {
            try
            {
                var tableToDelete = await _context.Tables.FindAsync(id);
                if (tableToDelete == null)
                {
                    _logger.LogWarning("Attempt to delete non-existent table with ID: {TableId}", id);
                    return false;
                }

                _context.Tables.Remove(tableToDelete);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting table with ID: {TableId}", id);
                return false;
            }
        }

        // تم تعديل نوع الإرجاع ليكون bool
        public async Task<bool> UpdateTableStatusAsync(int id, bool isOccupied)
        {
            try
            {
                var table = await _context.Tables.FindAsync(id);
                if (table != null)
                {
                    table.IsOccupied = isOccupied;
                    table.IsAvailable = !isOccupied; // إذا كانت مشغولة فهي غير متاحة
                    await _context.SaveChangesAsync();
                    return true;
                }
                _logger.LogWarning("Attempted to update status of non-existent table with ID: {TableId}", id);
                return false; // لم يتم العثور على الطاولة
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating table status for ID: {TableId}", id);
                return false;
            }
        }

        public async Task<List<Table>> GetOccupiedTablesAsync()
        {
            try
            {
                return await _context.Tables.Where(t => t.IsOccupied).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting occupied tables.");
                return new List<Table>();
            }
        }
    }
}