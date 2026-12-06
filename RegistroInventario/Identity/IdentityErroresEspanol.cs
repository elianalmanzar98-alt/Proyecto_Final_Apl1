using Microsoft.AspNetCore.Identity;

namespace RegistroInventario.Identity;

public sealed class IdentityErroresEspanol : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Crear(nameof(DefaultError), "Ocurrió un error inesperado.");
    public override IdentityError ConcurrencyFailure() => Crear(nameof(ConcurrencyFailure), "El registro fue modificado por otro usuario.");
    public override IdentityError PasswordMismatch() => Crear(nameof(PasswordMismatch), "La contraseña es incorrecta.");
    public override IdentityError InvalidToken() => Crear(nameof(InvalidToken), "El token no es válido.");
    public override IdentityError LoginAlreadyAssociated() => Crear(nameof(LoginAlreadyAssociated), "Ya existe una cuenta con este inicio de sesión.");
    public override IdentityError InvalidUserName(string? userName) => Crear(nameof(InvalidUserName), $"El nombre de usuario '{userName}' no es válido.");
    public override IdentityError DuplicateUserName(string userName) => Crear(nameof(DuplicateUserName), $"El nombre de usuario '{userName}' ya está registrado.");
    public override IdentityError DuplicateEmail(string email) => Crear(nameof(DuplicateEmail), $"El correo electrónico '{email}' ya está registrado.");
    public override IdentityError InvalidEmail(string? email) => Crear(nameof(InvalidEmail), $"El correo electrónico '{email}' no es válido.");
    public override IdentityError DuplicateRoleName(string role) => Crear(nameof(DuplicateRoleName), $"El rol '{role}' ya existe.");
    public override IdentityError UserAlreadyHasPassword() => Crear(nameof(UserAlreadyHasPassword), "El usuario ya tiene una contraseña configurada.");
    public override IdentityError UserLockoutNotEnabled() => Crear(nameof(UserLockoutNotEnabled), "El bloqueo de cuenta no está habilitado para este usuario.");
    public override IdentityError UserAlreadyInRole(string role) => Crear(nameof(UserAlreadyInRole), $"El usuario ya pertenece al rol '{role}'.");
    public override IdentityError UserNotInRole(string role) => Crear(nameof(UserNotInRole), $"El usuario no pertenece al rol '{role}'.");
    public override IdentityError PasswordTooShort(int length) => Crear(nameof(PasswordTooShort), $"La contraseña debe tener al menos {length} caracteres.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Crear(nameof(PasswordRequiresNonAlphanumeric), "La contraseña debe incluir al menos un carácter que no sea alfanumérico.");
    public override IdentityError PasswordRequiresDigit() => Crear(nameof(PasswordRequiresDigit), "La contraseña debe incluir al menos un número.");
    public override IdentityError PasswordRequiresLower() => Crear(nameof(PasswordRequiresLower), "La contraseña debe incluir al menos una letra minúscula.");
    public override IdentityError PasswordRequiresUpper() => Crear(nameof(PasswordRequiresUpper), "La contraseña debe incluir al menos una letra mayúscula.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Crear(nameof(PasswordRequiresUniqueChars), $"La contraseña debe incluir al menos {uniqueChars} caracteres diferentes.");
    public override IdentityError RecoveryCodeRedemptionFailed() => Crear(nameof(RecoveryCodeRedemptionFailed), "No se pudo canjear el código de recuperación.");

    private static IdentityError Crear(string codigo, string descripcion) =>
        new() { Code = codigo, Description = descripcion };
}
