using System.ComponentModel.DataAnnotations;

namespace ShopRazor.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название товара.")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов.")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Описание не должно превышать 2000 символов.")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Укажите цену.")]
    [Range(typeof(decimal), "0.01", "100000000", ErrorMessage = "Цена должна быть больше нуля.")]
    [Display(Name = "Цена, ₽")]
    public decimal Price { get; set; }

    [StringLength(500, ErrorMessage = "Ссылка на изображение слишком длинная.")]
    [Display(Name = "Ссылка на изображение")]
    public string? ImageUrl { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным.")]
    [Display(Name = "На складе, шт.")]
    public int StockQuantity { get; set; }

    [StringLength(100, ErrorMessage = "Категория не должна превышать 100 символов.")]
    [Display(Name = "Категория")]
    public string? Category { get; set; }

    [Display(Name = "Добавлен")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
