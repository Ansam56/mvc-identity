using System.ComponentModel.DataAnnotations;

namespace mvc_session7.Models.ViewModel
{
    public class RegisterViewModel
    {
        // اعملنا هاد المودل عشان مش كلشي بجدول الايدنتتي بظهر في فيلدز بتكون خاصة للداتا بيس 
        // وفي فيلدزر الداتا تايب بالفيو يمكن بتختلف عن الادتا تايب اللي بالداتا بيس يعني مثلا في الداتا بيس ممكن يكون فيلد من نوع تاريخ بس بالفيو ممكن يكون سترينغ عشان المستخدم يكتب التاريخ بطريقة معينة
        [Required]
        [EmailAddress]
        [MaxLength(40)]
        public string Email { get; set; } // مش شرط نفس الاسم اللي بجدول ال ايدنتتي 

        [Required]
        [DataType(DataType.Password)]
        [MaxLength(40)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [MaxLength(40)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

        public string? City { get; set; }
        public string? Gender { get; set; }

        public string phone { get; set; }
    }
}
