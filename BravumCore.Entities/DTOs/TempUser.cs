using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class TempUser
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string phoneNumber { get; set; }
        public int moneyType { get; set; }
        public int lenguajeType { get; set; }
        public bool invitatedUser { get; set; }
        public bool status { get; set; }
        public bool verificated { get; set; }
        public int code { get; set; }
    }
}
