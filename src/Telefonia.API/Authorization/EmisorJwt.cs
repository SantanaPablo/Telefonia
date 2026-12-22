using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Telefonia.API.Authorization;

public sealed class Actor(IHttpContextAccessor accessor) : IActor
{
    public Guid SesionId => accessor.HttpContext?.Items["sesion"] is Guid id ? id : Guid.Empty;
}

public sealed class EmisorJwt(SymmetricSecurityKey key, string emisor, string audiencia)
{
    public string Emitir(Ingreso ingreso)
    {
        var token = new JwtSecurityToken(emisor, audiencia,
            [new Claim("sub", ingreso.Perfil.Id.ToString()), new Claim("sid", ingreso.SesionId.ToString()),
             new Claim("role", ingreso.Perfil.Rol)], expires: ingreso.VencimientoUtc,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
