using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nivel_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nivel 1 – Validación de llave (LITE)");

            bool ok = Level1.ValidateAccessKey("WD-700000") && !Level1.ValidateAccessKey("WD-123123") && !Level1.ValidateAccessKey("WX-000007") && !Level1.ValidateAccessKey("WD-00007");
            if (ok)
                Console.WriteLine("UNLOCK → Fragmento: CT");
            else
                Console.WriteLine("LOCKED");
                Console.ReadKey();
        }
    }

    static class Level1
    {
        public static bool ValidateAccessKey(string key)
        {
            if (key == null)
                return false;

            if (key.Length != 9)
                return false;

            if (key[0] != 'W' || key[1] != 'D' || key[2] != '-')
                return false;

            int suma = 0;

            for (int i = 3; i < key.Length; i++)
            {
                if (key[i] < '0' || key[i] > '9')
                    return false;

                suma += key[i] - '0';
            }

            return suma % 7 == 0;
        }
        
    }

}
 