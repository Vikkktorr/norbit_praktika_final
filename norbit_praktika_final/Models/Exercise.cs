using System.ComponentModel.DataAnnotations;
using WorkoutTracker.API.Models;

public class Exercise
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(100, ErrorMessage = "Название должно быть не более 100 символо")]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public int WorkoutProgramId { get; set; }
    public WorkoutProgram WorkoutProgram { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public List<Activity> Activities { get; set; } = new();
}