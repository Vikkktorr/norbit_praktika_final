using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.API.Data;
using WorkoutTracker.API.DTOs;
using WorkoutTracker.API.Models;

namespace WorkoutTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ActivitiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список активностей
        /// </summary>
        /// <param name="date">Фильтр по конкретной дате (опционально)</param>
        /// <param name="month">Фильтр по месяцу (1-12) (опционально)</param>
        /// <param name="year">Фильтр по году (опционально)</param>
        /// <param name="userId">Фильтр по ID пользователя (опционально)</param>
        /// <returns>Список активностей с данными об упражнениях и пользователях</returns>
        /// <response code="200">Возвращает список активностей</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ActivityResponseDto>>> GetActivities(
            DateTime? date = null,
            int? month = null,
            int? year = null,
            int? userId = null)
        {
            var query = _context.Activities
                .Include(a => a.Exercise)
                    .ThenInclude(e => e.WorkoutProgram)
                .Include(a => a.User)
                .AsQueryable();

            if (date.HasValue)
                query = query.Where(a => a.ActivityDate.Date == date.Value.Date);

            if (month.HasValue && year.HasValue)
            {
                var startDate = new DateTime(year.Value, month.Value, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                query = query.Where(a => a.ActivityDate >= startDate && a.ActivityDate <= endDate);
            }
            else if (month.HasValue)
            {
                var currentYear = DateTime.Now.Year;
                var startDate = new DateTime(currentYear, month.Value, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                query = query.Where(a => a.ActivityDate >= startDate && a.ActivityDate <= endDate);
            }
            else if (year.HasValue)
            {
                var startDate = new DateTime(year.Value, 1, 1);
                var endDate = new DateTime(year.Value, 12, 31);
                query = query.Where(a => a.ActivityDate >= startDate && a.ActivityDate <= endDate);
            }

            if (userId.HasValue)
                query = query.Where(a => a.UserId == userId.Value);

            var activities = await query.ToListAsync();

            
            var response = activities.Select(a => new ActivityResponseDto
            {
                Id = a.Id,
                ActivityDate = a.ActivityDate,
                Minutes = a.Minutes,
                Notes = a.Notes,
                ExerciseId = a.ExerciseId,
                ExerciseName = a.Exercise.Name,
                WorkoutProgramId = a.Exercise.WorkoutProgramId,
                WorkoutProgramName = a.Exercise.WorkoutProgram.Name,
                UserId = a.UserId,
                UserName = a.User.Username,
                CreatedDate = a.CreatedDate
            });

            return Ok(response);
        }

        /// <summary>
        /// Создать новую активность
        /// </summary>
        /// <param name="dto">Данные активности</param>
        /// <returns>Созданная активность</returns>
        /// <response code="201">Активность успешно создана</response>
        /// <response code="400">Некорректные данные, превышен лимит времени или упражнение неактивно</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Activity>> CreateActivity([FromBody] ActivityDto dto)
        {
            var exercise = await _context.Exercises
                .Where(e => e.Id == dto.ExerciseId && e.IsActive)
                .FirstOrDefaultAsync();

            if (exercise == null)
                return BadRequest("Упражнение не найдено или неактивно.");

            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                return BadRequest("Пользователь не найден.");

            var totalMinutesToday = await _context.Activities
                .Where(a => a.UserId == dto.UserId && a.ActivityDate == dto.ActivityDate)
                .SumAsync(a => a.Minutes);

            if (totalMinutesToday + dto.Minutes > 1440)
                return BadRequest("Общее время активностей за день не может превышать 1440 минут.");

            var activity = new Activity
            {
                ActivityDate = dto.ActivityDate,
                Minutes = dto.Minutes,
                Notes = dto.Notes,
                ExerciseId = dto.ExerciseId,
                UserId = dto.UserId
            };

            _context.Activities.Add(activity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetActivities), new { id = activity.Id }, activity);
        }

        /// <summary>
        /// Обновить активность
        /// </summary>
        /// <param name="id">ID активности</param>
        /// <param name="dto">Обновленные данные активности</param>
        /// <response code="204">Активность успешно обновлена</response>
        /// <response code="400">Некорректные данные, превышен лимит времени или упражнение неактивно</response>
        /// <response code="404">Активность не найдена</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateActivity(int id, [FromBody] ActivityDto dto)
        {
            var activity = await _context.Activities
                .Include(a => a.Exercise)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
                return NotFound();

           
            if (!activity.Exercise.IsActive && dto.ExerciseId != activity.ExerciseId)
            {
                return BadRequest("Нельзя изменить упражнение, так как текущее упражнение стало неактивным.");
            }

            if (dto.ExerciseId != activity.ExerciseId)
            {
                var newExercise = await _context.Exercises
                    .Where(e => e.Id == dto.ExerciseId && e.IsActive)
                    .FirstOrDefaultAsync();

                if (newExercise == null)
                    return BadRequest("Новое упражнение не найдено или неактивно.");
            }

            var currentTotal = await _context.Activities
                .Where(a => a.UserId == activity.UserId && a.ActivityDate == dto.ActivityDate && a.Id != id)
                .SumAsync(a => a.Minutes);

            if (currentTotal + dto.Minutes > 1440)
                return BadRequest("Общее время активностей за день не может превышать 1440 минут.");

            activity.ActivityDate = dto.ActivityDate;
            activity.Minutes = dto.Minutes;
            activity.Notes = dto.Notes;
            activity.ExerciseId = dto.ExerciseId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Удалить активность
        /// </summary>
        /// <param name="id">ID активности</param>
        /// <response code="204">Активность успешно удалена</response>
        /// <response code="404">Активность не найдена</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
                return NotFound();

            _context.Activities.Remove(activity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}