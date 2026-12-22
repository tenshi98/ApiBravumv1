using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class CualidadesDePlatos
    {
        public int Id { get; set; }
        public int IdTipoCualidad { get; set; }
        public int IdCualidad { get; set; }
        public string Valor { get; set; }

    }
}
