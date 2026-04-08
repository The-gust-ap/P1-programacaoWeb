using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace backend.models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required, EmailAddress(ErrorMessage ="Email inválido")]
        public string Email { get; set; } = string.Empty;
        [Required, MinLength(8, ErrorMessage ="Senha precisa de no mínimo 8 digitos")]
        public string Senha { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
    }
}