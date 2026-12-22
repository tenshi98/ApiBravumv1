using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class CualidadesGenerales
    {
        public List<int> Productos { get; set; }
        public List<CualidadesGeneralesValores> Cualidades { get; set; }
    }

    public class CualidadesGeneralesValores
    {
        public int id { get; set; }
        public string valor { get; set; }
    }
}
