using System.ComponentModel.DataAnnotations;

namespace Blog.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Не вказана адреса Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Некоректна адреса Email")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }
}
