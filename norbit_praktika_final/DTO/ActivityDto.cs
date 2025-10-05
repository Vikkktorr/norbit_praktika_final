using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.API.DTOs
{
    public class ActivityDto
    {
        [Required]
        public DateTime ActivityDate { get; set; } 

        [Required]
        [Range(1, 1440)]
        public int Minutes { get; set; }

        public string? Notes { get; set; }

        [Required]
        public int ExerciseId { get; set; }

        [Required]
        public int UserId { get; set; }
    }
}