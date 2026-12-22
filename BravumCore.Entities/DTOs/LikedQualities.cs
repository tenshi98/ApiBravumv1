using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class LikedQualities
    {
        public string email { get; set; }
        public int qualityId { get; set; }
        public int unityMesureId { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public string text { get; set; }
        public bool logic { get; set; }
        public bool status { get; set; }
        public int action { get; set; }
    }
}
