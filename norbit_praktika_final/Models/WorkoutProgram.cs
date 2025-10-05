using System.ComponentModel.DataAnnotations;
using WorkoutTracker.API.Models;

public class WorkoutProgram
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название программы обязательно")]
    [StringLength(100, ErrorMessage = "Название программы не должно превышать 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тип программы обязателен")]
    [StringLength(50, ErrorMessage = "Тип программы не должен превышать 100 символов")]
    public string Type { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public List<Exercise> Exercises { get; set; } = new();
}