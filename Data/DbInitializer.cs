using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopRazor.Models;

namespace ShopRazor.Data;

/// <summary>Создаёт роли, администратора по умолчанию и демонстрационные товары.</summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "User", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var adminEmail = config["SeedAdmin:Email"] ?? "admin@shop.local";
        var adminPassword = config["SeedAdmin:Password"] ?? "Admin123!";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Администратор",
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Не удалось создать администратора: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Products.AnyAsync())
        {
            db.Products.AddRange(SeedProducts);
            await db.SaveChangesAsync();
        }

        // Картинки добавились позже: дозаполняем пустые и обновляем старые пути-заглушки
        // у демо-товаров. Ссылки, заданные вручную через админку, не трогаем.
        var staleImages = await db.Products
            .Where(p => p.ImageUrl == null || p.ImageUrl.StartsWith("/img/products/"))
            .ToListAsync();
        if (staleImages.Count > 0)
        {
            var seedByName = SeedProducts.ToDictionary(p => p.Name);
            foreach (var product in staleImages)
            {
                if (seedByName.TryGetValue(product.Name, out var seed))
                {
                    product.ImageUrl = seed.ImageUrl;
                }
            }

            await db.SaveChangesAsync();
        }
    }

    private static readonly Product[] SeedProducts =
    [
        new()
        {
            Name = "Ноутбук TechBook 14",
            Description = "14-дюймовый IPS-экран, 16 ГБ ОЗУ, SSD 512 ГБ. Лёгкий алюминиевый корпус, до 12 часов автономной работы.",
            Price = 79990m, StockQuantity = 12, Category = "Ноутбуки",
            ImageUrl = "/img/products/laptop.jpg",
        },
        new()
        {
            Name = "Смартфон Nova X5",
            Description = "6.5\" AMOLED 120 Гц, 8 ГБ ОЗУ, 256 ГБ памяти, тройная камера 50 Мп, быстрая зарядка 65 Вт.",
            Price = 44990m, StockQuantity = 25, Category = "Смартфоны",
            ImageUrl = "/img/products/phone.jpg",
        },
        new()
        {
            Name = "Наушники SoundWave Pro",
            Description = "Беспроводные наушники с активным шумоподавлением, 40 часов работы, режим прозрачности.",
            Price = 12990m, StockQuantity = 40, Category = "Аудио",
            ImageUrl = "/img/products/headphones.jpg",
        },
        new()
        {
            Name = "Монитор ViewMaster 27",
            Description = "27 дюймов, QHD 2560×1440, IPS, 165 Гц, поддержка HDR10, регулировка высоты.",
            Price = 24990m, StockQuantity = 8, Category = "Мониторы",
            ImageUrl = "/img/products/monitor.jpg",
        },
        new()
        {
            Name = "Клавиатура KeyType 87",
            Description = "Механическая клавиатура, переключатели Red, подсветка, съёмный USB-C кабель.",
            Price = 5490m, StockQuantity = 60, Category = "Аксессуары",
            ImageUrl = "/img/products/keyboard.jpg",
        },
        new()
        {
            Name = "Мышь GlidePoint",
            Description = "Беспроводная мышь, сенсор 16000 DPI, тихие кнопки, до 70 дней от одной батарейки.",
            Price = 2790m, StockQuantity = 80, Category = "Аксессуары",
            ImageUrl = "/img/products/mouse.jpg",
        },
        new()
        {
            Name = "Умная колонка HomeVoice",
            Description = "Голосовой помощник, качественный звук 360°, управление умным домом, Bluetooth 5.3.",
            Price = 8990m, StockQuantity = 30, Category = "Умный дом",
            ImageUrl = "/img/products/speaker.jpg",
        },
        new()
        {
            Name = "Планшет SlatePad 10",
            Description = "10.4\" экран 2K, 6 ГБ ОЗУ, 128 ГБ памяти, поддержка стилуса, металлический корпус.",
            Price = 32990m, StockQuantity = 15, Category = "Планшеты",
            ImageUrl = "/img/products/tablet.jpg",
        },
    ];
}
