using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string? Description { get; set; }

        // Navigation property for users in the team
        public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
    }
}
