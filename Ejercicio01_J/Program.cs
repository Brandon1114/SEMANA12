using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01_J
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Conti;
            Semana12 e = new Semana12();

            do
            {
                Console.WriteLine("BIENVENIDOS AL SISTEMA DE REGISTRO DE EDADES \n");
                Console.WriteLine("Menú de opciones\n");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Ordenar");
                Console.WriteLine("0. Salir\n");

                int opc;

                while (true)
                {
                    Console.WriteLine("Ingrese una opcion: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else Console.WriteLine("Ingrese una opcion valida!\n");
                }
                switch (opc)
                {
                    case 0: return;
                    case 1: e.Registrar();break;
                    case 2: e.Mostrar();break;
                    case 3: e.Eliminar();break;
                    case 4: e.Ordenar(); break;
                }

                while (true)
                {
                    Console.Write("¿Desea continuar? [S/N]: ");
                    Conti = Console.ReadLine();
                    if (Conti =="s"||Conti=="n")
                        break;
                    else
                        Console.WriteLine("Ingrese unicamente 's' o 'n'\n");
                }
            } while (Conti == "s");
        }   
    }
}
