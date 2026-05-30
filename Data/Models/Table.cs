using System;
using System.Collections.Generic;

namespace RestaurantApp.Data.Models
{
    public class Table
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;// تصحيح: تهيئة
        public int Capacity { get; set; }
        public bool IsOccupied { get; set; }
        public DateTime? LastOccupiedTime { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>(); // تصحيح: تهيئة
        public bool IsAvailable { get; set; } = true;

        public int TableNumber { get; set; } = 0; // تصحيح: تهيئة (أو int? إذا كانت قابلة للقيم الفارغة في DB)
    }
}