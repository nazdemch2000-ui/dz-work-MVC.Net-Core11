using System.ComponentModel.DataAnnotations;
namespace Blog.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Key]
        public string? Id { get; set; }
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Не вказана адреса Email")]
        public string? Email { get; set; }
        [Display(Name = "Старий пароль")]
        [Required(ErrorMessage = "Не вказано старий пароль")]
        [DataType(DataType.Password)]
        public string? OldPassword { get; set; }
        [Display(Name = "Новий пароль")]
        [Required(ErrorMessage = "Не вказано новий пароль")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }
        [MinLength(5, ErrorMessage = "Пароль має бути не менше 5 символів.")]
        [Display(Name = "Повторіть пароль")]
        [Compare("NewPassword", ErrorMessage = "Паролі не збігаються")]
        [DataType(DataType.Password)]
        public string? NewPasswordConfirm { get; set; }
    }
}