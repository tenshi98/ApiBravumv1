using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class SeccionesDTO
    {
        public int IdSeccion { get; set; }
        public string NombreSeccion { get; set; }
        public string ColorSeccion { get; set; }

        public List<PlatosDTO> Platos { get; set; }
    }
}
