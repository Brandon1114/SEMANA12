using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12_Ejer02
{
    internal class Program
    {
        public static int[] ValorNumer = { 10, 20, 30, 40 };
        static void Main(string[] args)
        {
            ListaArreglo(); 

            Array.Resize(ref ValorNumer, ValorNumer.Length + 1);

            for (int i = (ValorNumer.Length - 1 ); i > 0; i--)
            {
                ValorNumer[4]=ValorNumer[i-1];
            }

            ListaArreglo();
            Console.WriteLine("Inrese la posicion: ");
            int pos = int.Parse(Console.ReadLine());
            Console.WriteLine("Valor a ingresar: ");
            int valor = int.Parse(Console.ReadLine());

            for (int i = (ValorNumer)

        }
        static void ListaArreglo();
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Blue;

        }
    
    }
}
