using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0_Eternauta
{
    class Program
    {
        static void Main(string[] args)
        {
            Refugio refugio101 = new Refugio(101, 20, 12);
            Refugio refugio102 = new Refugio(102, 15, 10);
            Refugio refugio103 = new Refugio(103, 30, 25);

            Console.WriteLine("----------- SISTEMA DE REFUGIOS ---------");

            refugio101.MostrarInformacion();
            refugio102.MostrarInformacion();
            refugio103.MostrarInformacion();

            int totalAlojados = refugio101.PersonasAlojadas + refugio102.PersonasAlojadas + refugio103.PersonasAlojadas;

            int totalDisponibles = refugio101.CalcularDisponibles() + refugio102.CalcularDisponibles() + refugio103.CalcularDisponibles();

            int mayorCapacidad = refugio101.CapacidadMaxima;
            int codigoMayor = refugio101.Codigo;

            if (refugio102.CapacidadMaxima > mayorCapacidad)
            {
                mayorCapacidad = refugio102.CapacidadMaxima;
                codigoMayor = refugio102.Codigo;
            }

            if (refugio103.CapacidadMaxima > mayorCapacidad)
            {
                mayorCapacidad = refugio103.CapacidadMaxima;
                codigoMayor = refugio103.Codigo;
            }

            Console.WriteLine("--------------- RESUMEN -----------------");
            Console.WriteLine("Personas alojadas: " + totalAlojados);
            Console.WriteLine("Lugares disponibles: " + totalDisponibles);
            Console.WriteLine("Refugio de mayor capacidad: " + codigoMayor);
            Console.ReadKey();
        }
    }

    class Refugio
    {
        public int Codigo;
        public int CapacidadMaxima;
        public int PersonasAlojadas;

        public Refugio(int codigo, int capacidadMaxima, int personasAlojadas)
        {
            Codigo = codigo;
            CapacidadMaxima = capacidadMaxima;
            PersonasAlojadas = personasAlojadas;
        }

        public int CalcularDisponibles()
        {
            return CapacidadMaxima - PersonasAlojadas;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine();
            Console.WriteLine("Refugio " + Codigo);
            Console.WriteLine("Capacidad: " + CapacidadMaxima);
            Console.WriteLine("Alojados: " + PersonasAlojadas);
            Console.WriteLine("Disponibles: " + CalcularDisponibles());
        }
    }

}

