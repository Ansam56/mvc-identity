using Microsoft.AspNetCore.Mvc.Rendering;

namespace mvc_session7.Models.ViewModel
{
    public class EditUserRoleViewModel
    {
        public string Id { get; set; }
        public List<SelectListItem> RolesList { get; set; } // رسالة لل html انه يعملي select options
        public string? SelectedRoles { get; set; }
    }
}
