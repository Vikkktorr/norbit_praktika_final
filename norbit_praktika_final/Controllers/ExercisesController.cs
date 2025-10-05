using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using norbit_praktika_final.DTO;
using WorkoutTracker.API.Data;
using WorkoutTracker.API.DTOs;
using WorkoutTracker.API.Models;

namespace WorkoutTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ExercisesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список упражнений
        /// </summary>
        /// <param name="userId">Фильтр по ID пользователя (опционально)</param>
        /// <returns>Список упражнений</returns>
        /// <response code="200">Возвращает список упражнений</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Exercise>>> GetExercises(int? userId = null)
        {
            var query = _context.Exercises.AsQueryable();
            if (userId.HasValue)
                query = query.Where(e => e.UserId == userId.Value);
            var exercises = await query.ToListAsync();
            return Ok(exercises);
        }

        /// <summary>
        /// Создать новое упражнение
        /// </summary>
        /// <param name="exerciseDto">Данные упражнения</param>
        /// <returns>Созданное упражнение</returns>
        /// <response code="201">Упражнение успешно создано</response>
        /// <response code="400">Некорректные данные или связанные сущности не найдены</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Exercise>> CreateExercise([FromBody] ExerciseDto exerciseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            if (!exerciseDto.UserId.HasValue)
                return BadRequest("ID пользователя обязательно для создания упражнения");

            var workoutProgramExists = await _context.WorkoutPrograms
                .AnyAsync(wp => wp.Id == exerciseDto.WorkoutProgramId);
            if (!workoutProgramExists)
                return BadRequest("Программа тренировок не найдена");

            var userExists = await _context.Users.AnyAsync(u => u.Id == exerciseDto.UserId.Value);
            if (!userExists)
                return BadRequest("Пользователь не найден");

            var exercise = new Exercise
            {
                Name = exerciseDto.Name,
                IsActive = exerciseDto.IsActive,
                WorkoutProgramId = exerciseDto.WorkoutProgramId,
                UserId = exerciseDto.UserId.Value
            };

            _context.Exercises.Add(exercise);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExercises), new { id = exercise.Id }, exercise);
        }

        /// <summary>
        /// Обновить упражнение
        /// </summary>
        /// <param name="id">ID упражнения</param>
        /// <param name="exerciseDto">Обновленные данные упражнения</param>
        /// <response code="204">Упражнение успешно обновлено</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Упражнение не найдено</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateExercise(int id, [FromBody] ExerciseDto exerciseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingExercise = await _context.Exercises.FindAsync(id);
            if (existingExercise == null)
                return NotFound($"Упражнение с ID {id} не найдено");

            var workoutProgramExists = await _context.WorkoutPrograms
                .AnyAsync(wp => wp.Id == exerciseDto.WorkoutProgramId);
            if (!workoutProgramExists)
                return BadRequest("Программа упражнения не найдена");

            existingExercise.Name = exerciseDto.Name;
            existingExercise.IsActive = exerciseDto.IsActive;
            existingExercise.WorkoutProgramId = exerciseDto.WorkoutProgramId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExerciseExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Удалить упражнение
        /// </summary>
        /// <param name="id">ID упражнения</param>
        /// <response code="204">Упражнение успешно удалено</response>
        /// <response code="404">Упражнение не найдено</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExercise(int id)
        {
            var exercise = await _context.Exercises.FindAsync(id);
            if (exercise == null) return NotFound();

            _context.Exercises.Remove(exercise);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> ExerciseExists(int id)
        {
            return await _context.Exercises.AnyAsync(e => e.Id == id);
        }
    }
}