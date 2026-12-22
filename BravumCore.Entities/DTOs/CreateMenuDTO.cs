using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class CreateMenuDTO
    {
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public string imagen { get; set; }
        public string fechaInicio { get; set; }
        public string fechaFin { get; set; }
        public string horaInicio { get; set; }
        public string horaFin { get; set; }
    }
}
