using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BravumCore.Entities.DTOs
{
    public class SucursalDTO
    {
        public int IdSucursal { get; set; }
        public int IdComercio { get; set; }
        public string NombreSucursal { get; set; }
        public int Aforo { get; set; }
        public int Mesas { get; set; }
        public string Horario_Funcionamiento { get; set; }
        public string Horario_Funcionamiento_Fin { get; set; }
        public int ReparticionPropina { get; set; }
        public int EstadoenlaPlataforma { get; set; }
        public int Delivery { get; set; }
        public int TakeAway { get; set; }
        public bool Estacionamiento_Propio { get; set; }
        public bool Terraza { get; set; }
        public bool PetFriendly { get; set; }
        public bool DietasEspeciales { get; set; }
        public bool MediosdePago { get; set; }
        public string Imagen { get; set; }
        public string ImagenxSucursal { get; set; }
        public string Direccion { get; set; }
        public string DepartamentoOficina { get; set; }
        public string Longitud { get; set; }
        public string Latitud { get; set; }
        //public string Elementos { get; set; }
        public List<HorariosSucursal> Horarios { get; set; }
        public List<int> ListaCartas { get; set; }
    }

    public class HorariosSucursal
    {
        public int Index { get; set; }
        public string HoraInicio { get; set; }
        public string HoraFin { get; set; }
        public List<Dias> Dias { get; set; }
    }

    public class Dias
    {
        public string Dia { get; set; }
        public bool Valor { get; set; }
    }

}
