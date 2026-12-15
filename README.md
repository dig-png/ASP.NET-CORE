# TechShop — интернет-магазин на ASP.NET Core Razor Pages

Учебный прототип интернет-магазина: публичный каталог товаров, регистрация и вход через
ASP.NET Core Identity, защищённая панель администратора с CRUD товаров и управлением ролями.

![Витрина TechShop](docs/screenshot.png)

**Демо-снимок витрины:** <https://dig-png.github.io/ASP.NET-CORE/> — каталог и карточки товаров
(статическая копия в ветке `gh-pages`). Вход, регистрация и админка работают только в полной
версии на ASP.NET Core.

## Стек

| Компонент | Версия / выбор |
|---|---|
| Платформа | .NET 8 (ASP.NET Core Razor Pages) |
| Аутентификация | ASP.NET Core Identity (без `AddDefaultUI`, страницы в `Areas/Identity`) |
| ORM | Entity Framework Core 8, Code First |
| СУБД | SQLite (`app.db`) |
| UI | Bootstrap 5 (из шаблона), собственные стили в `wwwroot/css/site.css` |
| Язык интерфейса | русский |

## Запуск

Нужен [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (проверка: `dotnet --list-sdks`).

```powershell
cd C:\Users\mikec\Projects\ShopRazor
dotnet restore
dotnet run
```

Приложение поднимется на <http://localhost:5227> (профиль `http` из `Properties/launchSettings.json`).

База данных создаётся и заполняется автоматически при старте (`DbInitializer.SeedAsync`):
применяются миграции, создаются роли `User` и `Admin`, администратор и 8 демонстрационных товаров.

### Учётная запись администратора

| Email | Пароль |
|---|---|
| `admin@shop.local` | `Admin123!` |

Данные задаются в `appsettings.json` → `SeedAdmin`. **Смените пароль** (страница «Профиль» → «Пароль»)
перед любым публичным развёртыванием.

Новый зарегистрировавшийся пользователь получает роль `User` и сразу входит в аккаунт.

## Работа с миграциями

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34   # один раз
dotnet ef migrations add <ИмяМиграции>
dotnet ef database update
```

Посмотреть схему: `dotnet ef dbcontext info`. Удалить БД: остановить приложение и удалить `app.db`.

## Структура проекта

```
Program.cs                          Identity, роли, политики, сидирование при старте
appsettings.json                    строка подключения, учётка администратора
Data/
  ApplicationUser.cs                IdentityUser + FullName
  ApplicationDbContext.cs           IdentityDbContext<ApplicationUser> + Products
  DbInitializer.cs                  роли, админ, демо-товары
  RussianIdentityErrorDescriber.cs  русские тексты ошибок Identity
Models/Product.cs                   товар + DataAnnotations-валидация
Migrations/                         EF Core миграции (InitialCreate)
Pages/
  Index.cshtml(±cs)                 витрина: карточки товаров
  Product.cshtml(±cs)               /Product/{id} — детальная страница
  Error.cshtml(±cs)                 404 / 403 / 500
  Shared/_Layout.cshtml             шапка, меню
  Shared/_LoginPartial.cshtml       вход/регистрация или профиль/выход
  Admin/Index.cshtml                дашборд /Admin
  Admin/Products/                   Index (список), Create, Edit, Delete, _ProductForm
  Admin/Users/Index.cshtml(±cs)     список пользователей, смена роли
Areas/Identity/Pages/Account/       Register, Login, Logout, AccessDenied
Areas/Identity/Pages/Account/Manage/ Index (профиль), ChangePassword, Email
wwwroot/                            Bootstrap, site.css, img/products/*.jpg (фото товаров, источники в SOURCES.md)
```

## Соответствие требованиям ТЗ

| Пункт | Реализация |
|---|---|
| 3.1.1 Регистрация и вход | Кастомные `Areas/Identity/Pages/Account/Register` и `Login`; поля Email, пароль, подтверждение, отображаемое имя; серверная валидация |
| 3.1.2 Профиль | `Manage/Index` (имя), `Manage/Email`, `Manage/ChangePassword`; доступ только для вошедших |
| 3.1.3 Роли | `User`/`Admin`, роль `User` при регистрации, админ из сидера, `AuthorizeFolder("/Admin", "Admin")`, редирект на вход для анонимов и на `AccessDenied` (403) для остальных |
| 3.1.4 Пользователи | `/Admin/Users`: список, выдача/снятие `Admin`; снять права с самого себя нельзя |
| 3.2 Модель и БД | `Product` (Id, Name ≤200, Description ≤2000, Price > 0, ImageUrl, StockQuantity ≥ 0, Category, CreatedAt); `ApplicationDbContext`; миграция `InitialCreate` |
| 3.2.4 Сидирование | Роли, администратор, 8 товаров |
| 3.3 Витрина | `/` с карточками и фотографиями товаров, `/Product/{id}`, кнопка «Добавить в корзину» — заглушка (disabled) |
| 3.4 Админка | CRUD товаров с валидацией, подтверждение удаления, уведомления через `TempData` |
| 3.5 Дизайн | Bootstrap 5, mobile-first сетка, русский интерфейс, контрастные тексты, шапка с ролью-зависимыми ссылками |
| 4 Надёжность | `UseStatusCodePagesWithReExecute` → страницы 404/403; `UseExceptionHandler` для 500; логирование ошибок через `ILogger` |
| 4 Безопасность | Хеширование паролей Identity, antiforgery по умолчанию, ролевая авторизация, валидация на сервере |

## Ручной чек-лист приёмки

1. Открыть `/` без входа — видны карточки, работает переход в карточку товара.
2. Зарегистрироваться — создаётся пользователь с ролью `User`, выполняется вход.
3. Под покупателем открыть `/Admin/Products` — редирект на страницу «Доступ запрещён» (403).
4. Войти как `admin@shop.local` → `/Admin/Products`: добавить товар — он сразу появляется на витрине;
   изменить и удалить — изменения отражаются на витрине.
5. `/Admin/Users`: выдать покупателю роль `Admin`, войти им — админка доступна; снять роль — снова 403.
6. Проверить в БД таблицы `AspNetUsers`, `AspNetRoles`, `Products` (например, DB Browser for SQLite).
7. Сузить окно до 320 px — меню сворачивается в «бургер», таблицы прокручиваются, формы не ломаются.
8. Отправить форму товара с пустым названием и ценой 0 — появляются сообщения валидации.

## Известные ограничения

- **Подтверждение email не используется**: почтовый шлюз не подключён. Email меняется сразу из
  `Manage/Email`, `SignIn.RequireConfirmedAccount = false`.
- **Смена роли применяется после повторного входа**: роль хранится в cookie-claims, поэтому
  понижённый администратор сохранит доступ до истечения сессии (стандартное поведение Identity).
- **Корзина** — кнопка-заглушка, как допускает п. 3.3 ТЗ.
  
- **Сортировка витрины по `CreatedAt`**, а не по цене: SQLite хранит `decimal` как TEXT, и
  сортировка по цене дала бы лексикографический порядок.
- Демонстрационные товары и тестовые пользователи создаются только в пустую БД.
