using System.ComponentModel.DataAnnotations;

namespace norbit_praktika_final.DTO
{
    public class UserDto
    {
        [Required(ErrorMessage = "Имя пользователя обязательно")]
        [StringLength(50, ErrorMessage = "Имя пользователя не может быть более 50 символов")]
        public string Username { get; set; } = string.Empty;
    }
}
