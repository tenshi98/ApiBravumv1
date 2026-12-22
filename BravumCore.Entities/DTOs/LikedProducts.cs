using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class LikedProducts
    {
        public string sndevice { get; set; }
        public int menuId { get; set; }
        public int productId { get; set; }
        public bool status { get; set; }
    }
}
