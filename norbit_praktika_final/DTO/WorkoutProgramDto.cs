using System.ComponentModel.DataAnnotations;

namespace norbit_praktika_final.DTO
{
    public class WorkoutProgramDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [Required]
        public int UserId { get; set; }
    }
}
