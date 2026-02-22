using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metodos_Parte2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int numero1 = 10;
            int numero2 = 20;

           
            Console.WriteLine("lA SUMA ENTRE {0} Y {1} ES {2}", numero1, numero2, Suma(numero1, numero2));



        }
        public static int Suma(int num1, int num2)
        {
            int suma = num1 + num2;
            return suma;

        }


    }



}
