using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static List<Empleado> oList = new List<Empleado>();



        static void Main(string[] args)
        {
            Console.WriteLine("Hola Mundo");
            //para parar la consola.
            Console.ReadKey();

            Cargar();

            Listar();

            Console.ReadKey();

        }

        static void Listar()
        {
            foreach (Empleado o in oList)
            {
                double sueldo = o.HorasTrabajadas * o.ValorHora;
                Console.WriteLine(o.Cuil + "" + sueldo);


            }


        }


        static void Cargar()
            
        
        {
            for ( int i = 0; i < 3; i++)
            {
                Console.Write("Cuil: ");
                string cuil = Console.ReadLine();
                Console.Write("Valor Hora: ");
                double vh = Convert.ToDouble(Console.ReadLine());
                Console.Write("Hora Trabajada: ");
                int ht = Convert.ToInt32(Console.ReadLine());


                Empleado Obj = new Empleado();

                Obj.Cuil = cuil;
                Obj.ValorHora = vh;
                Obj.HorasTrabajadas = ht;


                oList.Add(Obj);

            }

           
        }



    }


}
