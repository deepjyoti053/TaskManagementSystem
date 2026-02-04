using System.Collections.Generic;

namespace TaskManagementSystem.Models
{
    public class UserWithRolesViewModel
    {
        public ApplicationUser User { get; set; }
        public List<string> Roles { get; set; }
    }
}
