using Microsoft.AspNetCore.Identity;

namespace ShopRazor.Data;

/// <summary>Русские сообщения об ошибках Identity.</summary>
public class RussianIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

    public override IdentityError DefaultError() => Error(nameof(DefaultError), "Произошла неизвестная ошибка.");

    public override IdentityError ConcurrencyFailure() =>
        Error(nameof(ConcurrencyFailure), "Данные были изменены другим пользователем. Попробуйте ещё раз.");

    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Неверный пароль.");

    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), "Недействительный токен.");

    public override IdentityError LoginAlreadyAssociated() =>
        Error(nameof(LoginAlreadyAssociated), "Этот внешний вход уже привязан к другому аккаунту.");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), $"Недопустимое имя пользователя «{userName}».");

    public override IdentityError InvalidEmail(string? email) =>
        Error(nameof(InvalidEmail), $"Недопустимый email «{email}».");

    public override IdentityError DuplicateUserName(string? userName) =>
        Error(nameof(DuplicateUserName), $"Пользователь с email «{userName}» уже зарегистрирован.");

    public override IdentityError DuplicateEmail(string? email) =>
        Error(nameof(DuplicateEmail), $"Email «{email}» уже используется.");

    public override IdentityError InvalidRoleName(string? role) =>
        Error(nameof(InvalidRoleName), $"Недопустимое название роли «{role}».");

    public override IdentityError DuplicateRoleName(string? role) =>
        Error(nameof(DuplicateRoleName), $"Роль «{role}» уже существует.");

    public override IdentityError UserAlreadyHasPassword() =>
        Error(nameof(UserAlreadyHasPassword), "У пользователя уже установлен пароль.");

    public override IdentityError UserLockoutNotEnabled() =>
        Error(nameof(UserLockoutNotEnabled), "Блокировка для этого пользователя не включена.");

    public override IdentityError UserAlreadyInRole(string? role) =>
        Error(nameof(UserAlreadyInRole), $"Пользователь уже имеет роль «{role}».");

    public override IdentityError UserNotInRole(string? role) =>
        Error(nameof(UserNotInRole), $"У пользователя нет роли «{role}».");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"Пароль должен содержать не менее {length} символов.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "Пароль должен содержать хотя бы один спецсимвол.");

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "Пароль должен содержать хотя бы одну цифру.");

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "Пароль должен содержать хотя бы одну строчную букву.");

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "Пароль должен содержать хотя бы одну заглавную букву.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Error(nameof(PasswordRequiresUniqueChars), $"Пароль должен содержать {uniqueChars} различных символов.");

    public override IdentityError RecoveryCodeRedemptionFailed() =>
        Error(nameof(RecoveryCodeRedemptionFailed), "Не удалось использовать код восстановления.");
}
