using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
   public class UnidadesDeMedidaDTO
    {
        public int Id { get; set; }
        public int IdUnidad { get; set; }
        public string UnidadDeMedida { get; set; }
        public string Valor { get; set; }
        public int? Minimo { get; set; }
        public int? Maximo { get; set; }
        public bool TieneMaxMin { get; set; }
    }
}
