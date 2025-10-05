using System.ComponentModel.DataAnnotations;
using WorkoutTracker.API.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя пользователя обязательно")]
    [StringLength(100, ErrorMessage = "Имя пользователя должно быть не более 100 символов")]
    public string Username { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public List<WorkoutProgram> WorkoutPrograms { get; set; } = new();
    public List<Exercise> Exercises { get; set; } = new();
    public List<Activity> Activities { get; set; } = new();
}