using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0_Saludar
{
    class Program
    {
        static void Main(string[] args)
        {
            saludar();
            Console.ReadKey();

        }
    static string saludar()
        {
            Console.Write("ingrese su nombre: ");
            string nombre = Console.ReadLine();
        string resultado = "hola " + nombre;
            return resultado;
        }

    }
}
