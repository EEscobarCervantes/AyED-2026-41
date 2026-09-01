using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Calculando
{
    class Program
    {
        static int Sumar(int a, int b)
    {
        return a + b;
    }

    static int Restar(int a, int b)
    {
        return a - b;
    }

    static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    static double Dividir(int a, int b)
    {
        return (double)a / b;
    }

    static void Calculadora(int a, int b, int opcion)
    {
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Resultado: " + Sumar(a, b));
                break;

            case 2:
                Console.WriteLine("Resultado: " + Restar(a, b));
                break;

            case 3:
                Console.WriteLine("Resultado: " + Multiplicar(a, b));
                break;

            case 4:
                if (b != 0)
                {
                    Console.WriteLine("Resultado: " + Dividir(a, b));
                }
                else
                {
                    Console.WriteLine("No se puede dividir por cero.");
                }
                break;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }
    }

    static void Main()
    {
                Console.Write("Ingrese el primer número: ");
                int num1 = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                int num2 = int.Parse(Console.ReadLine());

                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Dividir");

                Console.Write("Elija una opción: ");
                int opcion = int.Parse(Console.ReadLine()); 

                Calculadora(num1, num2, opcion);
            } 
        }

    }
  
