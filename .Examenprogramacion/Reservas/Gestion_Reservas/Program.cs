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
                int Cuil = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Nombre Del Cliente");
                string Nombre = (Console.ReadLine());
                Console.WriteLine("Ingrese Apellido Del Cliente");
                string Apellido = Console.ReadLine();

                Console.WriteLine("===========");

                Console.WriteLine("Ingrese Nro De Reserva: ");
                int IdReserva = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Fecha De La Reserva: ");
                string FechaReserva = Console.ReadLine();
                Console.WriteLine("Ingrese Hora De Inicio: ");
                int HoraInico = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Hora De Salida: ");
                int HoraFin = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese Numero De Cancha: ");
                int IdCancha = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Estado De La Reserva \"Pendiente\" \"Confirmado\" \"Cancelada\"  ");
                string Estado = Console.ReadLine();
                Console.WriteLine("Precio Por Hora Es: ");
                double VH = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("===========");

                Reserva obj = new Reserva();

                obj.IdReserva = IdReserva;
                obj.FechaReserva = FechaReserva;
                obj.HoraInicio = HoraInico;
                obj.HoraFin = HoraFin;
                obj.IdCancha = IdCancha;
                obj.Estado = Estado;
                obj.MontoTotal = VH * (HoraFin - HoraInico);
                obj.IdCliente = Cuil;
               
                Cliente obj1= new Cliente();

                obj1.IdCliente = Cuil;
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
                Console.WriteLine("Cuil Del Cliente :" + o.IdCliente);
                Console.WriteLine("Cancha : " + o.IdCancha  + "Reserva" + o.IdReserva);
                Console.WriteLine("Fecha De Reserva: " + o.FechaReserva);
                Console.WriteLine("Hora De Inicio: " + o.HoraInicio);
                Console.WriteLine("Hora De Salida: " + o.HoraFin);
                Console.WriteLine("Monto Apagar: " + o.MontoTotal);
                Console.WriteLine("Estado: " + o.Estado);


                Console.WriteLine("===========");

            }





        }
        private static void VerEstadisticas()
        {
            double acum = 0;
            int cantidadConfirmadas = 0;
            foreach(Reserva o in oList) {
                if (o.Estado == "Confirmado") { 
                acum += o.MontoTotal;
                    cantidadConfirmadas++;

                    Console.WriteLine("===========");
                }







            }
            Console.WriteLine("Total Monto de Reservas Confirmadas: " + acum);
            Console.WriteLine("===========");
            Console.WriteLine("Cantidad de Canchas Confirmadas: " + cantidadConfirmadas);
            Console.WriteLine("===========");





        }




    }
}
