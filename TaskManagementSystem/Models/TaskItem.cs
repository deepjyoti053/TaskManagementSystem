using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagementSystem.Models
{
    public class TaskItem
    {

        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public string status { get; set; }

        public DateTime Deadline { get; set; }

        public DateTime? DueDate { get; set; }
        public string priority { get; set; }

        [Required]
        public string AssignedUserId { get; set; }

        [ForeignKey("AssignedUserId")]
        public ApplicationUser AssignedUser { get; set; }

        public string? ManagerId { get; set; }

        [ForeignKey("ManagerId")]
        public ApplicationUser? Manager { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
