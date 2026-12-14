using System.ComponentModel.DataAnnotations;

namespace Blog.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required]
        public string? Token { get; set; }

        [Required(ErrorMessage = "Не вказано новий пароль")]
        [MinLength(8, ErrorMessage = "Пароль має бути не менше 8 символів.")]
        [DataType(DataType.Password)]
        [Display(Name = "Новий пароль")]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Повторіть пароль")]
        [Compare("Password", ErrorMessage = "Паролі не збігаються")]
        public string? ConfirmPassword { get; set; }
    }
}
