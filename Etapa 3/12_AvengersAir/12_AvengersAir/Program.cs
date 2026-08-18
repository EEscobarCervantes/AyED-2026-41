using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_AvengersAir
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] nombre = new string[80];
            string[] apellido = new string[80];
            int[] edad = new int[80];
            int[] dni = new int[80];
            string[] nacionalidad = new string[80];
            string[] ocupacion = new string[80];
            int asientos = 0;
            bool[] ocupado = new bool[80];
            int opcion = 0;
            while (opcion != 7)
            {
                Console.Clear();
                Console.WriteLine("------------------------");
                Console.WriteLine("|      AvengersAir     |");
                Console.WriteLine("------------------------");
                Console.WriteLine("1.Vender asiento.");
                Console.WriteLine("2.Devolver asiento.");
                Console.WriteLine("3.Modificar asiento.");
                Console.WriteLine("4.Calcular ventas.");
                Console.WriteLine("5.Buscar pasajeros por edad.");
                Console.WriteLine("6.Obtener asientos con dni par.");
                Console.WriteLine("7.Salir.");

                Console.Write("ingrese opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("ingrese numero de asiento (1-80): ");
                        asientos = int.Parse(Console.ReadLine());
                        if (asientos <= 20)
                        {
                            Console.WriteLine("primera clase.");
                        }
                        else
                             if (asientos >= 40 && asientos <= 43)
                        {
                            Console.WriteLine("salida de emergencia.");
                        }
                        else
                             if (asientos > 43 && asientos <= 80)
                        {
                            Console.WriteLine("clase economica regular");
                        }
                        Console.Write("ingrese nombre: ");
                        nombre[asientos - 1] = Console.ReadLine();
                        Console.Write("ingrese apellido: ");
                        apellido[asientos - 1] = Console.ReadLine();
                        Console.Write("ingrese edad: ");
                        edad[asientos - 1] = int.Parse(Console.ReadLine());
                        Console.Write("ingrese numero de  DNI: ");
                        dni[asientos - 1] = int.Parse(Console.ReadLine());
                        Console.Write("ingrese nacionalidad: ");
                        nacionalidad[asientos - 1] = Console.ReadLine();
                        Console.Write("ingrese su ocupacion: ");
                        ocupacion[asientos - 1] = Console.ReadLine();
                        break;

                    case 2:
                        Console.Write("ingrese numero de asiento: ");
                        asientos = int.Parse(Console.ReadLine());
                        if (ocupado[asientos - 1] == true)
                        {
                            ocupado[asientos - 1] = false;
                            (nombre[asientos - 1]) = "";
                            (apellido[asientos - 1]) = "";
                            edad[asientos - 1] = 0;
                            dni[asientos - 1] = 0;
                            (nacionalidad[asientos - 1]) = "";
                            (ocupacion[asientos - 1]) = "";

                            Console.WriteLine("asiento devuelto.");
                        }
                        else
                        {
                            Console.WriteLine("asiento libre.");
                        }
                        break;

                    case 3:
                        Console.Write("ingrese numero de asiento: ");
                        asientos = int.Parse(Console.ReadLine());

                        if (ocupado[asientos - 1] == true)
                        {
                            Console.Write("ingrese nuevo nombre: ");
                            nombre[asientos - 1] = Console.ReadLine();
                            Console.Write("ingrese nuevo apellido: ");
                            apellido[asientos - 1] = Console.ReadLine();
                            Console.Write("ingrese nuevo DNI: ");
                            dni[asientos - 1] = int.Parse(Console.ReadLine());
                            Console.Write("ingrese nueva edad: ");
                            edad[asientos - 1] = int.Parse(Console.ReadLine());
                            Console.Write("ingrese nueva nacionalidad: ");
                            nacionalidad[asientos - 1] = Console.ReadLine();
                            Console.Write("ingrese nueva ocupacion: ");
                            ocupacion[asientos - 1] = Console.ReadLine();

                            Console.WriteLine("detos modificados.");
                        }
                        else
                        {
                            Console.WriteLine("asiento libre.");
                        }
                        break;

                    case 4:
                        int total = 0;

                        for (int i = 0; i < 80; i++)
                        {
                            if (ocupado[i] == true)
                            {
                                if (i + 1 <= 20)
                                {
                                    total = total + 200;
                                }
                                else
                                if (i + 1 >= 40 && i + 1 <= 43)
                                {
                                    total = total + 80;
                                }
                                else
                                {
                                    total = total + 100;
                                }
                            }
                        }
                        Console.WriteLine("total de ventas: " + total);
                        break;

                    case 5:
                        Console.Write("ingresar edad: ");
                        int buscarEdad = int.Parse(Console.ReadLine());
                        for (int j = 0; j < 80; j++)
                        {
                            if (ocupado[j] == true && edad[j] == buscarEdad)
                            {
                                Console.WriteLine("asiento: " + (j + 1));
                                Console.WriteLine("nombre: " + nombre[j]);
                                Console.WriteLine("apellido: " + apellido[j]);

                            }
                        }
                        break;

                    case 6:
                        for (int i = 0; i < 80; i++)
                        {
                            if (ocupado[i] == true && dni[i] % 2 == 0)
                            {
                                Console.WriteLine("asiento: " + (i + 1));
                                Console.WriteLine("DNI: " + dni[i]);
                            }
                        }
                        break;

                    case 7:
                        Console.WriteLine("Fin del programa.");
                        break;

                }
        }
            Console.ReadKey();

        }
    }
}
