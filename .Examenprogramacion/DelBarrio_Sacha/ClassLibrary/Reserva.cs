using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public string CUILCliente { get; set; }
        public int IdCancha { get; set; }
        public string FechaReserva { get; set; }
        public int HoraInicio { get; set; }
        public int HoraFin { get; set; }
        public string Estado { get; set; }
        public decimal MontoTotal { get; set; }

    }
}
