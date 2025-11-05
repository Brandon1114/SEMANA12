using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12
{
    public class Program
    {
        public static int[] ValorNumero = new int[0];
        static void Main(string[] args)
        {
            int NuevoNumero;
            char Seguir;

            do
            {
                Console.WriteLine("Ingrese nuevo numero: ");
                NuevoNumero = int.Parse(Console.ReadLine());

                ClaseMenu.InsertarValor(NuevoNumero);

                ListaArreglo();

                Console.Write("Desea seguir ingresando numeros [S/N]: ");
                Seguir = char.Parse(Console.ReadLine().ToUpper());
            }
            while (Seguir == 'S');
        }
        public static void ListaArreglo()
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Red;



            for (int i = 0; i < ValorNumero.Length; i++)
            {
                Console.Write(ValorNumero[i] + " | ");
            }

            Console.ResetColor();
            Console.WriteLine();

        }
    } 
}
