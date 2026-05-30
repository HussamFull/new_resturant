using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Data.ViewModels // تصحيح: تغيير نطاق الاسم
{
    public class TableInputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطاولة مطلوب.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم الطاولة يجب أن يكون بين 2 و 50 حرفاً.")]
        public string Name { get; set; } = string.Empty; // تأكد من التهيئة

        [Required(ErrorMessage = "سعة الطاولة مطلوبة.")]
        [Range(1, 20, ErrorMessage = "السعة يجب أن تكون بين 1 و 20 شخصاً.")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "حالة الإتاحة مطلوبة.")]
        public bool IsAvailable { get; set; } = true;
        
        public int TableNumber { get; set; } = 0; // تأكد من التهيئة (أو int? إذا كانت قابلة للقيم الفارغة في DB)

    }
}