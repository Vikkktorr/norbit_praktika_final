using System.ComponentModel.DataAnnotations;

namespace norbit_praktika_final.DTO
{
    public class ExerciseDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required]
        public int WorkoutProgramId { get; set; }

        public int? UserId { get; set; }
    }
}