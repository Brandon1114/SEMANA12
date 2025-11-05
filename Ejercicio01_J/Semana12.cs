using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01_J
{
    internal class Semana12
    {
        byte[] edades = new byte [0];
        int Posicion = 0;

        public void Registrar()
        {
            byte ed;
            while (true)
            {
                Console.WriteLine("Ingrese una edad: ");
                if (byte.TryParse(Console.ReadLine(), out ed) && ed >= 14 && ed <= 120)
                    break;
                else Console.WriteLine("Ingrese una edad valida!\n");
            }
            Array.Resize(ref edades, edades.Length + 1 );
            edades[Posicion] = ed;
            Posicion++;
        }
        public void Mostrar()
        {
            Console.WriteLine();
            Console.Write("POS\tEDAD\n");
            for (int i = 0; i < edades.Length; i++)
            {
                Console.WriteLine(i + "\t" + edades[i]);
            }
        }
        public void Eliminar()
        {
            Console.WriteLine("\nIngrese la edad a eliminar: ");
            byte eli = byte.Parse(Console.ReadLine());

            int indice = -1;

            for (int i = 0;i < edades.Length;i++)
            {
                if (edades[i] == eli)
                    indice = i;
            }

            if (indice != -1)
            {
                for (int j = indice; j < edades.Length -1 ; j++)
                {
                    edades[j]=edades[j+1];
                    Array.Resize(ref edades, edades.Length - 1);
                    Posicion--;
                    Console.WriteLine("\nEliminado Correctamente.");
                }
            }
            else Console.WriteLine("\nNo se puede eliminar porque no existe.");
        }
        public void Ordenar()
        {
            for (int i = 0; i < edades.Length -1; i++)
            {
                for(int j = 0; j < edades.Length; j++)
                {
                    if ( edades[j] == edades[j+1])
                    {
                        byte temp=edades[j];
                        edades[j] = edades[j+1];
                        edades[j+1] = temp;
                    }
                }
            }
            Console.WriteLine("\nSe ordeno correctamente");
        }
    }
}
