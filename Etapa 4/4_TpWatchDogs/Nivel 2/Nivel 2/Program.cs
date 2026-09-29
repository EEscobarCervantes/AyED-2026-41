using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nivel_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nivel 2 – Ping Check (LITE)");
            int[] p = { 13, 250, -5, 40, 40, 40, 100, 205, 100 };
            int s = Level2.SumValidEveryThird(p);
            bool ok = s == (13 + 40 + 100);
            Console.WriteLine(ok ? "✔ UNLOCK → Fragmento: -ACCESS" : "🔒 LOCKED");
        }
    }

    static class Level2
    {
        public static int SumValidEveryThird(int[] p)
        {
            int suma = 0;

            for (int i = 0; i < p.Length; i += 3)
            {
                if (p[i] >= 0 && p[i] <= 200)
                {
                    suma += p[i];
                }
            }

            return suma;
        }
    }

}