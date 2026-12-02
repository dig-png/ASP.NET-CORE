using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ShopRazor.Data;

/// <summary>Пользователь магазина. Расширен отображаемым именем.</summary>
public class ApplicationUser : IdentityUser
{
    [PersonalData]
    [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов.")]
    [Display(Name = "Отображаемое имя")]
    public string? FullName { get; set; }
}
