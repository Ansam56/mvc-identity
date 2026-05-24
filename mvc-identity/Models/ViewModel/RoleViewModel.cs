using System.ComponentModel.DataAnnotations;

namespace mvc_session7.Models.ViewModel
{
    public class RoleViewModel
    {
        [Required]
        public string RoleName { get; set; }
    }
}
