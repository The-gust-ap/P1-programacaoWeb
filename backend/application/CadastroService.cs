using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.database;
using backend.dto;
using backend.models;
using Microsoft.EntityFrameworkCore;

namespace backend.application
{
    public class CadastroService
    {
        private readonly ApplicationDBContext database;

        public CadastroService(ApplicationDBContext database)
        {
            this.database = database;
       }
         public async Task<UsuarioRespostaDto> Registrar (UsuarioDto dto){

            if (await database.usuarios.AnyAsync(u => u.Email == dto.Email))
            {
                throw new Exception("Já existe um email com esse cadastro");
            }
            if (string.IsNullOrEmpty(dto.Senha) || dto.Senha.Length < 6){
                throw new Exception("A senha deve ter no mínimo 6 caracteres.");
            }

             var usuario = new Usuario{
            Nome = dto.Nome,
            Email = dto.Email,
            Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha)};

            await database.usuarios.AddAsync(usuario);
            await database.SaveChangesAsync();                                                                                                                        

            return new UsuarioRespostaDto
            {

            Email = usuario.Email
            };
        }
    }
}