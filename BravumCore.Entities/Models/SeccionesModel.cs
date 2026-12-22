using BravumCore.Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.Models
{
    public class SeccionesModel
    {
        public int Pos { get; set; }
        public bool Edit { get; set; }
        public int IdSeccion { get; set; }
        public string NombreSeccion { get; set; }
        public string ColorSeccion { get; set; }
        public string IconOn { get; set; }
        public bool Menu { get; set; }

        public int TipoItem { get; set; }
        public List<ProductosDTO> Platos { get; set; }
        public int TipoSeccion { get; set; }
    }
}
