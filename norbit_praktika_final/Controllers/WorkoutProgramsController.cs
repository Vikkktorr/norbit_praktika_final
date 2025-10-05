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
    public class WorkoutProgramsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WorkoutProgramsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список программ тренировок
        /// </summary>
        /// <param name="userId">Фильтр по ID пользователя (опционально)</param>
        /// <returns>Список программ тренировок</returns>
        /// <response code="200">Возвращает список программ</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<WorkoutProgram>>> GetWorkoutPrograms(int? userId = null)
        {
            var query = _context.WorkoutPrograms.AsQueryable();
            if (userId.HasValue)
                query = query.Where(wp => wp.UserId == userId.Value);
            var programs = await query.ToListAsync();
            return Ok(programs);
        }

        /// <summary>
        /// Создать новую программу тренировок
        /// </summary>
        /// <param name="programDto">Данные программы тренировок</param>
        /// <returns>Созданная программа</returns>
        /// <response code="201">Программа успешно создана</response>
        /// <response code="400">Некорректные данные или пользователь не найден</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WorkoutProgram>> CreateWorkoutProgram([FromBody] WorkoutProgramDto programDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userExists = await _context.Users.AnyAsync(u => u.Id == programDto.UserId);
            if (!userExists)
                return BadRequest("Пользователь не найден");

            var program = new WorkoutProgram
            {
                Name = programDto.Name,
                Type = programDto.Type,
                IsActive = programDto.IsActive,
                UserId = programDto.UserId
            };

            _context.WorkoutPrograms.Add(program);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetWorkoutPrograms), new { id = program.Id }, program);
        }

        /// <summary>
        /// Обновить программу тренировок
        /// </summary>
        /// <param name="id">ID программы</param>
        /// <param name="programDto">Обновленные данные программы</param>
        /// <response code="204">Программа успешно обновлена</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Программа не найдена</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateWorkoutProgram(int id, [FromBody] WorkoutProgramDto programDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingProgram = await _context.WorkoutPrograms.FindAsync(id);
            if (existingProgram == null)
                return NotFound($"Программа упражнений с ID {id} не найдена");

            var userExists = await _context.Users.AnyAsync(u => u.Id == programDto.UserId);
            if (!userExists)
                return BadRequest("Пользователь не найден");

            existingProgram.Name = programDto.Name;
            existingProgram.Type = programDto.Type;
            existingProgram.IsActive = programDto.IsActive;
            existingProgram.UserId = programDto.UserId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await WorkoutProgramExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Удалить программу тренировок
        /// </summary>
        /// <param name="id">ID программы</param>
        /// <response code="204">Программа успешно удалена</response>
        /// <response code="404">Программа не найдена</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteWorkoutProgram(int id)
        {
            var program = await _context.WorkoutPrograms.FindAsync(id);
            if (program == null) return NotFound();

            _context.WorkoutPrograms.Remove(program);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> WorkoutProgramExists(int id)
        {
            return await _context.WorkoutPrograms.AnyAsync(wp => wp.Id == id);
        }
    }
}