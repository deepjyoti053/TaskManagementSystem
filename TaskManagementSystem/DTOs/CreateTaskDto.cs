using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public string Priority { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        public string AssignedUserId { get; set; }
    }
}
