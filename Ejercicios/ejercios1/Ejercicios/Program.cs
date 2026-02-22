using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Console.WriteLine("Ingrese Password");
            //string password = Console.ReadLine();

            //string passwordCorrecta = "Miclave";

            // if (password == passwordCorrecta)
            // {
            //   //  Console.WriteLine("Password correcto");
            // }
            // else
            //{
            //  Console.WriteLine("Password incorrecto");
            //}*/

            //Console.WriteLine("ingrese suledo");
            //double sueldo = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Ingrese cantidad de años trabajados");
            //int aniosTrabajados = Convert.ToInt32(Console.ReadLine());

            // if (aniosTrabajados >= 5)
            // {
            //    sueldo = sueldo + (sueldo * 0.15);

            // }
            // else if (aniosTrabajados >= 2 && aniosTrabajados <= 5)
            // {
            // sueldo = sueldo + (sueldo * 0.20);
            // }
            //else if (aniosTrabajados >= 1 )
            //{
            // sueldo = sueldo + (sueldo * 0.25);



            //}
            //.WriteLine("El sueldo actualizado es: " + sueldo);  
            //}
            Console.WriteLine("Ingrese un número del 1 al 12 para obtener el mes correspondiente:");
            int mes;
            if (int.TryParse(Console.ReadLine(), out mes))
            {
               
            
            
                switch (mes)
                {
                case 1:
                    Console.WriteLine("Enero");
                    break;
                case 2:
                    Console.WriteLine("Febrero");
                    break;
                case 3:
                    Console.WriteLine("Marzo");
                    break;
                case 4:
                    Console.WriteLine("Abril");
                    break;
                case 5:
                    Console.WriteLine("Mayo");
                    break;
                case 6:
                    Console.WriteLine("Junio");
                    break;
                case 7:
                    Console.WriteLine("Julio");
                    break;
                case 8:
                    Console.WriteLine("Agosto");
                    break;
                case 9:
                    Console.WriteLine("Septiembre");
                    break;
                case 10:
                    Console.WriteLine("Octubre");
                    break;
                case 11:
                    Console.WriteLine("Noviembre");
                    break;
                case 12:
                    Console.WriteLine("Diciembre");
                    break;
                default:
                    Console.WriteLine("Mes no válido");
                    break;

                 
                }


            }



        }


    }
}
