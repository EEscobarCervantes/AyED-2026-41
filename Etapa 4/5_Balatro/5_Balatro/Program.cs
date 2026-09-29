using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5_Balatro
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== MINI BALATRO ===");
            Console.WriteLine();

            // Generar una mano aleatoria de 5 cartas
            string[] mano = GenerarManoAleatoria();

            // Analizar qué tipo de mano se obtuvo
            string tipo = TipoDeMano(mano);

            // Calcular el valor de las cartas
            int basePts = PuntajeBase(mano);

            // Obtener el multiplicador de la jugada
            double mult = Multiplicador(tipo);

            // Calcular puntaje antes de Jokers
            double total = basePts * mult;

            // Jokers disponibles
            bool jokerX2 = true;
            bool jokerMas10 = true;

            // Aplicar los efectos de los Jokers
            total = AplicarJokers(total, jokerX2, jokerMas10);

            // Mostrar el resultado
            MostrarResumen(mano, tipo, basePts, mult, total);
        }

        // ====================================================
        // CREAR TODAS LAS FUNCIONES NECESARIAS DEBAJO DEL MAIN
        // ====================================================

        // 1) Genera un vector de 5 cartas aleatorias
        static string[] GenerarManoAleatoria()
        {
            string[] rangos = { "A", "K", "Q", "J", "T", "9", "8", "7", "6", "5", "4", "3", "2" };
            string[] palos = { "H", "D", "C", "S" };
            string[] mano = new string[5];
            Random rnd = new Random();

            for (int i = 0; i < 5; i++)
            {
                string rango = rangos[rnd.Next(rangos.Length)];
                string palo = palos[rnd.Next(palos.Length)];
                mano[i] = rango + palo;
            }

            return mano;

        }

        // 2) Detecta la mejor jugada: Poker, Full, Trio, Par o Nada
        static string TipoDeMano(string[] mano)
        {
            int[] contador = new int[13];

            foreach (string carta in mano)
            {
                string rango = carta.Substring(0, 1);
                int indice;

                switch (rango)
                {
                    case "A": indice = 0; break;
                    case "K": indice = 1; break;
                    case "Q": indice = 2; break;
                    case "J": indice = 3; break;
                    case "T": indice = 4; break;
                    default: indice = int.Parse(rango);
                            break;
                }

                contador[indice]++;

            }

            bool hayTrio = false, hayPar = false;
            int cantidadPares = 0;

            foreach (int c in contador)
            {
                if (c == 4) return "Poker";
                if (c == 3) hayTrio = true;
                if (c == 2) { hayPar = true; cantidadPares++; }
            }

            if (hayTrio && hayPar) return "Full";
            if (hayTrio) return "Trio";
            if (cantidadPares >= 1) return "Par";
            return "Nada";
        }

        // 3) Suma los valores de las 5 cartas
        static int PuntajeBase(string[] mano)
        {
            int total = 0;

            foreach (string carta in mano)
            {
                char rango = carta[0];
                switch (rango)
                {
                    case 'A': total += 14; break;
                    case 'K': total += 13; break;
                    case 'Q': total += 12; break;
                    case 'J': total += 11; break;
                    case 'T': total += 10; break;
                    default: total += rango - '0'; break;
                }
            }

            return total;



        }

        // 4) Devuelve el multiplicador según el tipo de mano
        static double Multiplicador(string tipo)
        {
            switch (tipo)
            {
                case "Nada": return 1.0;
                case "Par": return 1.5;
                case "Trio": return 2.5;
                case "Full": return 3.5;
                case "Poker": return 4.0;
                default: return 1.0;
            }
        }

        // 5) Aplica los Jokers: primero x2, luego +10
        static double AplicarJokers(double puntaje, bool x2, bool mas10)
        {
            if (x2) puntaje *= 2;
            if (mas10) puntaje += 10;
            return puntaje;

        }

        // 6) Muestra el resumen en consola
        static void MostrarResumen(string[] mano, string tipo, int basePts, double mult, double total)
        {
            Console.Write("Mano: ");
            foreach (string carta in mano)
            {
                Console.Write("[" + carta + "] ");
            }
            Console.WriteLine();

            Console.WriteLine("Tipo de mano: " + tipo);
            Console.WriteLine("Puntaje base: " + basePts);
            Console.WriteLine("Multiplicador: x" + mult);
            Console.WriteLine("Puntaje final: " + total);
            Console.ReadKey();
        }
    }

}
 
