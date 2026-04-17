using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Application.DTOs.ProjectManagement
{
    public class TaskDTO
    {

        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public int StatusId { get; set; }
        public string Status { get; set; } = null!;

        public int PriorityId { get; set; }
        public string Priority { get; set; } = null!;

        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = null!;

        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class TaskCreateDTO
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int PriorityId { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        public int ProjectId { get; set; }
    }

    public class TaskUpdateDTO
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int PriorityId { get; set; }

        public DateTime? DueDate { get; set; }
    }
}