using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class ElementosModificadores
    {
        public int IdElemento { get; set; }
        public string Nombre { get; set; }
        public bool Precio { get; set; }
        public bool ValorAdicional { get; set; }
        public int Costo { get; set; }
        public int Minimo { get; set; }
        public int Maximo { get; set; }
        public bool Estatus { get; set; }
    }
}
