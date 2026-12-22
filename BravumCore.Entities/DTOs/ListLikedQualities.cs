using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class ListLikedQualities
    {
        public int IdCualidad { get; set; }
        public int IdUnidad { get; set; }
        public string TipoUnidad { get; set; }
        public string Unidad { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public string text { get; set; }
        public bool logic { get; set; }
    }
}
