using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class PublicationViewModel
{

    [Key]
    public Guid? Id { get; set; }
    [Display(Name = "Заголовок")]
    [Required(ErrorMessage = "Не вказано заголовок публікації")]
    public string? Title { get; set; }
    [Display(Name = "Вміст")]
    [Required(ErrorMessage = "Не вказано вміст публікації")]
    public string? Description { get; set; }

    [Display(Name = "Категорії")]
    public IEnumerable<SelectListItem>? SelectListCategories { get; set; }

    [Display(Name = "Зображення")]
    public IFormFile? File { get; set; }
    public string? Image { get; set; }
    public string? ImageFullName { get; set; }

    [Display(Name = "Seo опис (до 155 символів)")]
    [Required(ErrorMessage = "Не вказано Seo опис")]
    [MaxLength(155, ErrorMessage = "Вкажіть до 155 символів")]
    public string? SeoDescription { get; set; }

    [Display(Name = "Seo ключові слова")]
    public string? Keywords { get; set; }
}


