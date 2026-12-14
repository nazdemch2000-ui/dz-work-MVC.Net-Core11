using System.ComponentModel.DataAnnotations;

namespace Blog.ViewModels
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "Не вказано ім'я")]
        [Display(Name = "Ім'я")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Не вказана адреса Email")]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Номер телефону є обов'язковим для заповнення.")]
        [Display(Name = "Номер телефону")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Пароль обов'язковий заповнення.")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        [MinLength(5, ErrorMessage = "Пароль має бути не менше 5 символів.")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Пароль обов'язковий заповнення.")]
        [Compare("Password", ErrorMessage = "Паролі не збігаються")]
        [DataType(DataType.Password)]
        [Display(Name = "Підтвердити пароль")]
        public string? PasswordConfirm { get; set; }

        public string? Code { get; set; }
    }


}
