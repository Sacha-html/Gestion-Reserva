using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace operadores
{
    class Program
    {
        
        static void Main(string[] args)
        {
            /*Operadores Arimeticos*/
            double num1 = 2;
            double num2 = 3;


            double suma, resta, multiplicador;

            double division;
           

            suma = 5 + 3;
            Console.WriteLine(suma);

            suma = num1 + num2;
            Console.WriteLine(suma);

            multiplicador = num1 * num2;
            Console.WriteLine(multiplicador);

            division = (double)num1 / num2;
            Console.WriteLine(division);

            

            Console.WriteLine("=========");

            int resto = 6 % 3;
            Console.WriteLine(resto);

           

            Console.WriteLine("=========");


            //operador de incremento y decremento

            int numero = 10;
            numero++;
            numero--;
            numero += 10;
           

            Console.WriteLine(numero);

            Console.ReadKey();


        }
    }
}
