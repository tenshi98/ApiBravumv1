using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class Modificadores
    {
        public int IdModificador { get; set; }
        public string Nombre { get; set; }
        public bool SeleccionMultiple { get; set; }
        public bool SeleccionUnica { get; set; }
        public int Minimo { get; set; }
        public int Maximo{ get; set; }
        public double Precio { get; set; }
        public List<ElementosModificadores> Elementos { get; set; }
    }
}
