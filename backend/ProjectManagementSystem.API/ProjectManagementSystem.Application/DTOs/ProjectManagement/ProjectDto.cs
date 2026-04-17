using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Application.DTOs.ProjectManagement
{
    public class ProjectDTO
    {

        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int? StatusId { get; set; } = null!;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime CreatedAt { get; set; }


        public int TasksCount { get; set; }



        public class ProjectCreateDTO
        {
            [Required]
            [StringLength(200)]
            public string Name { get; set; } = null!;

            [StringLength(500)]
            public string? Description { get; set; }
            public int? StatusId { get; set; } = null!;

            public DateTime? StartDate { get; set; }

            public DateTime? EndDate { get; set; }
        }

        public class ProjectUpdateDTO
        {
            [Required]
            [StringLength(200)]
            public string Name { get; set; } = null!;

            [StringLength(500)]
            public string? Description { get; set; }

            public int? StatusId { get; set; } = null!;

            public DateTime? StartDate { get; set; }

            public DateTime? EndDate { get; set; }
        }
    }
}