using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_AerolineasArgentinas
{
    class Program
    {
        static void Main(string[] args)
        {
            Compra[] compras = new Compra[10];

            double recaudacion = 0;
            int totalAsientos = 0;
            double promedio = 0;
            int comprasMayores = 0;
            double mayorImporte = 0;
            string pasajeroMayor = " ";
            string destinoMayor = " ";

            for (int i = 0; i <10; i++)
            {
                Console.WriteLine("COMPRA N°: "+ (i+1) );

                Console.Write("numero de codigo: ");
                int codigo = int.Parse(Console.ReadLine());
                Console.Write("nombre del pasajero: ");
                string pasajero = Console.ReadLine();
                Console.Write("ingrese el destino: ");
                string destino = Console.ReadLine();
                Console.Write("precio individual: ");
                int precio = int.Parse(Console.ReadLine());
                Console.Write("cantidad de asientos: ");
                int cantAsientos = int.Parse(Console.ReadLine());

                compras[i] = new Compra(codigo, pasajero, destino, precio, cantAsientos);
                Console.WriteLine("---------------------------------------------");
            }

            for (int i = 0; i < 10; i++)
            {
                recaudacion += compras[i].CalcularImporte();
                totalAsientos += compras[i].GetCantidad();

                if (compras[i].CalcularImporte() > 200000)
                {
                    comprasMayores++;
                }

                if (compras[i].CalcularImporte() > mayorImporte)
                {
                    mayorImporte = compras[i].CalcularImporte();
                    pasajeroMayor = compras[i].GetPasajero();
                    destinoMayor = compras[i].GetDestino();
                }
            }

            promedio = recaudacion / 10;

            double porcentaje = comprasMayores * 100 / 10.0;

            Console.WriteLine("\n===== RESUMEN DE COMPRAS =====");

            for (int i = 0; i < 10; i++)
            {
                compras[i].MostrarInformacion();
            }

            Console.WriteLine("\n===== ESTADISTICAS DE VENTAS =====");
            Console.ReadKey();
        }
        class Compra
        {
            public int codigo;
            public string pasajero;
            public string destino;
            public int precio;
            public int cantAsientos;
           
            public Compra(int codigo, string pasajero, string destino, int precio, int cantAsientos)
            {
                this.codigo = codigo;
                this.pasajero = pasajero;
                this.destino = destino;
                this.precio = precio;
                this.cantAsientos = cantAsientos;
            }
            
            public double CalcularImporte()
            {
                return precio * cantAsientos;
            }

            public void MostrarInformacion()
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine("Codigo: " + codigo);
                Console.WriteLine("Pasajero: " + pasajero);
                Console.WriteLine("Destino: " + destino);
                Console.WriteLine("Precio individual: $" + precio);
                Console.WriteLine("Cantidad de asientos: " + cantAsientos);
                Console.WriteLine("Importe total: $" + CalcularImporte());
            }

            public int GetCantidad()
            {
                return cantAsientos;
            }

            public string GetPasajero()
            {
                return pasajero;
            }

            public string GetDestino()
            {
                return destino;
            }
        }


    }
}

