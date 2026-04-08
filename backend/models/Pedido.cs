using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public decimal ValorTotal { get; set; }
        public CategoriaEnum categoria {get; set; }
    }
}