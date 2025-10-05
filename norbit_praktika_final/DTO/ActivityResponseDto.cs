namespace WorkoutTracker.API.DTOs
{
    public class ActivityResponseDto
    {
        public int Id { get; set; }
        public DateTime ActivityDate { get; set; }
        public int Minutes { get; set; }
        public string? Notes { get; set; }
        public int ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int WorkoutProgramId { get; set; }
        public string WorkoutProgramName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}