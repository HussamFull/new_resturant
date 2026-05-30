using System.ComponentModel.DataAnnotations;

namespace new_resturant.Data.ViewModels
{
    public class CreateUserInputModel
    {
        [Required(ErrorMessage = "اسم المستخدم مطلوب.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "اسم المستخدم يجب أن يكون بين 3 و 50 حرفاً.")]
        public string Username { get; set; } = "";

        [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة المرور يجب أن تكون بين 6 و 100 حرفاً.")]
        // يمكنك إضافة Regex لمتطلبات كلمة المرور الأكثر تعقيدًا هنا
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
        [Compare(nameof(Password), ErrorMessage = "كلمة المرور وتأكيدها غير متطابقتين.")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "الدور مطلوب.")]
        public string Role { get; set; } = ""; // لتخزين الدور المختار
    }
}
