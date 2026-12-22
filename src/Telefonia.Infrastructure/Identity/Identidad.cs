using Microsoft.AspNetCore.Identity;

namespace Telefonia.Infrastructure.Identity;

internal sealed class Identidad : IIdentidad
{
    private readonly PasswordHasher<Usuario> hasher = new();
    public string CrearHash(Usuario usuario, string clave) => hasher.HashPassword(usuario, clave);
    public bool Verificar(Usuario usuario, string clave) => usuario.PasswordHash != null &&
        hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, clave) != PasswordVerificationResult.Failed;
}
