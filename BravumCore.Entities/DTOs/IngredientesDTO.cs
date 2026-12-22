using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class IngredientesDTO
    {
        public int IDClasificación { get; set; }
        public int IDSubClasificación { get; set; }
        public int IDIngrediente { get; set; }
        public string IDIdioma { get; set; }
        public string Nombre { get; set; }
        public int IDTipoUnidaddeMedida { get; set; }
        public int IDComercio { get; set; }
        public int Cuarentena { get; set; }
    }
}
