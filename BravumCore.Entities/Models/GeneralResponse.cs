using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.Models
{
    public class GeneralResponse<T>
    {
        public T Response { get; set; }
        public bool error { get; set; }
        public string description { get; set; }
    }
}
