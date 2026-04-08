using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.dto
{
    public class LoginRespostaDto
    {
        public string Email { get; set; } = string.Empty;
        public int UsuarioId  { get; set; } 
        public string Token { get; set; }= string.Empty;
    }
}