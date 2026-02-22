        using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary;

namespace Gestion_Reservas
{
    class Program
    {
        static List<Reserva> oList = new List<Reserva>();
        static List<Cliente> oLis1 = new List<Cliente>();


        static void Main(string[] args)
        {
            Cargar();

            Listar();

            VerEstadisticas();

            Console.ReadKey();

        }
        private static void Cargar()
        {

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Ingrese Cuil Del Cliente: ");
                string Cuil = Console.ReadLine();
                Console.WriteLine("Ingrese Nombre Del Cliente");
                string Nombre = Console.ReadLine();
                Console.WriteLine("Ingrese Apellido Del Cliente");
                string Apellido = Console.ReadLine();

                Console.WriteLine("===========");

                Console.WriteLine("Ingrese Numero De Cancha: ");
                int IdCancha = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Fecha de Reserva: ");
                string FechaReserva = Console.ReadLine();
                Console.WriteLine("Ingrese Hora De Inicio: ");
                int HoraInicio = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Hora De Salida: ");
                int HoraFin = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Estado De La Reserva \"Pendiente\" \"Confirmado\" \"Cancelada\"  ");
                string Estado = Console.ReadLine().ToLower();

                int HorasReservadas = HoraFin - HoraInicio;
                decimal VH = 1000;
                decimal montoTotal = VH * HorasReservadas;


                Console.WriteLine("===========");

                Reserva obj = new Reserva();

                obj.FechaReserva = FechaReserva;
                obj.HoraInicio = HoraInicio;
                obj.HoraFin = HoraFin;
                obj.IdCancha = IdCancha;
                obj.Estado = Estado;
                obj.MontoTotal = montoTotal;
                obj.CUILCliente = Cuil;

                Cliente obj1 = new Cliente();

                obj1.CUIL = Cuil;
                obj1.Nombre = Nombre;
                obj1.Apellido = Apellido;

                oList.Add(obj);
                oLis1.Add(obj1);

            }

        }
        private static void Listar()
        {
            foreach (Reserva o in oList)
            {
                Console.WriteLine("Cuil Del Cliente :" + o.CUILCliente);
                Console.WriteLine("Cancha : " + o.IdCancha);
                Console.WriteLine("Reserva: " + o.IdReserva);
                Console.WriteLine("Fecha De Reserva: " + o.FechaReserva);
                Console.WriteLine("Hora De Inicio: " + o.HoraInicio);
                Console.WriteLine("Hora De Salida: " + o.HoraFin);
                Console.WriteLine("Monto a Pagar: $ " + o.MontoTotal);
                Console.WriteLine("Estado: " + o.Estado);

                Console.WriteLine("===========");

            }

        }
        private static void VerEstadisticas()
        {
            decimal acum = 0;

            int cantidadConfirmadas = 0;

            foreach (Reserva o in oList)
            {
                if (o.Estado == "confirmado")
                {
                    acum = acum + o.MontoTotal;
                    cantidadConfirmadas++;

                }

            }
            Console.WriteLine("Total Monto de Reservas Confirmadas: " + acum);
            Console.WriteLine("===========");
            Console.WriteLine("Cantidad de Canchas Confirmadas: " + cantidadConfirmadas);
            Console.WriteLine("===========");

        }


    }
}
