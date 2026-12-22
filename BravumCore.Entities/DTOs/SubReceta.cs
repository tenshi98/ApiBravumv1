using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class SubReceta
    {
        public int IdSubReceta { get; set; }
        public int IdComercio { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public int IdUnidaddeMedida { get; set; }

        public List<SubRecetaDetalle> Detalles { get; set; }
    }
}
