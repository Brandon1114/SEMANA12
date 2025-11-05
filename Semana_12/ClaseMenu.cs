using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_12
{
    public class ClaseMenu
    {
        public static void InsertarValor(int Valor)
        {
            int Areglo_Tam = Program.ValorNumero.Length;

            Array.Resize(ref Program.ValorNumero, Areglo_Tam + 1);

            Program.ValorNumero[Program.ValorNumero.Length - 1] = Valor;
        }
    }
}
