using System;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace PruebaTecnica.Controladores;

[ApiController]
[Route("api/auth")]
public class AutenticacionControlador(IConfiguration configuration) : ControllerBase
{
    private readonly IConfiguration _configuration = configuration;

    [HttpGet("token")]
    public IActionResult GetAuthToken()
    {

        var jwtSecretKey = _configuration["Jwt:Key"] ?? "SecretKeyPruebaTecnicaGodoyCordoba08082025";
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "localhost";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "PruebaTecnica";

        // Importante revisar
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, "Usuario"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, "Invitado") // Importante Validar usuario
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


        //[Prueba de red salio bien pero me falta validar funcionamiento del usuario] 





        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            signingCredentials: creds
        );

        // Importante: Token como string
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new { Token = tokenString });
    }

}
