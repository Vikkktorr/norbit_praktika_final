using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.API.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public DateTime ActivityDate { get; set; }  
        public int Minutes { get; set; }
        public string? Notes { get; set; }

        public int ExerciseId { get; set; }
        public Exercise Exercise { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}