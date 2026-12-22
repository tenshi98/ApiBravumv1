using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class SubRecetaDetalle
    {
        public int IdDetalle { get; set; }
        public int IdSubReceta { get; set; }
        public int IdIngrediente { get; set; }
        public int Cantidad { get; set; }
        public int IdUnidaddeMedida { get; set; }
        public int CoeficienteMerma { get; set; }
    }
}
