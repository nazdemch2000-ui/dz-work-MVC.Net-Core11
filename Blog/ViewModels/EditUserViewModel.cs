using System.ComponentModel.DataAnnotations;

namespace Blog.ViewModels
{
    public class EditUserViewModel
    {
        [Key]
        public string? Id { get; set; }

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
    }



}
