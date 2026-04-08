using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using backend.database;
using backend.dto;
using backend.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


namespace backend.application
{
    public class LoginService
    {
        private readonly ApplicationDBContext database;
        private readonly IConfiguration configuration;

        public LoginService(ApplicationDBContext database, IConfiguration configuration)
        {
            this.database = database;
            this.configuration = configuration;
        }

        public async Task<LoginRespostaDto?> Logar(LoginDto dto){

        var usuario = await database.usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
        {
            return null;
        }

    
        var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!);
        var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];
            var claims = new List<Claim>
    {
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())
    };


        var symmetricKey = new SymmetricSecurityKey(key);
        var credenciais = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: credenciais
        );

        return new LoginRespostaDto {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            UsuarioId = usuario.Id,
            Email = usuario.Email};
    }

        
    }
    }
