using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public int Pos { get; set; }
        public int Nivel { get; set; }
        public int IdPadre { get; set; }
        public string Nombre { get; set; }
    }
}
