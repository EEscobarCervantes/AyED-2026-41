using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_PERO
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int[,] misiones = new int[30, 5];
            int cantidadMisiones = 0;
            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("|               MENU DEL P.E.R.O              |");
                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("1. Registrar nueva misión");
                Console.WriteLine("2. Ver todas las misiones");
                Console.WriteLine("3. Cambiar estado de una misión");
                Console.WriteLine("4. Listar misiones en curso");
                Console.WriteLine("5. Misión con más objetos a extraer");
                Console.WriteLine("6. Promedio de pegrilo por mapa");
                Console.WriteLine("7. Filtrar por mapa");
                Console.WriteLine("8. Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        if (cantidadMisiones >= 30)
                        {
                            Console.WriteLine("¡Demasiadas misiones!");
                        }
                        else
                        {
                            bool valido = false;
                            int mapa = 0;

                            while (!valido)
                            {
                                Console.Write("Ingrese el mapa (1-3): ");
                                mapa = int.Parse(Console.ReadLine());

                                if (mapa >= 1 && mapa <= 3)
                                {
                                    valido = true;
                                }
                                else
                                {
                                    Console.WriteLine("Ese mapa no es de este juegazo.");
                                }
                            }

                            valido = false;
                            int peligro = 0;

                            while (!valido)
                            {
                                Console.Write("Ingrese el nivel de peligro (1-5): ");
                                peligro = int.Parse(Console.ReadLine());

                                if (peligro >= 1 && peligro <= 5)
                                {
                                    valido = true;
                                }
                                else
                                {
                                    Console.WriteLine("Este nivel es demasiado PEGRILOSO...");
                                }
                            }

                            // ID automático
                            misiones[cantidadMisiones, 0] = cantidadMisiones + 1;

                            // Mapa
                            misiones[cantidadMisiones, 1] = mapa;

                            // Objetos aleatorios entre 1 y 70
                            misiones[cantidadMisiones, 2] = random.Next(1, 71);

                            // Peligro
                            misiones[cantidadMisiones, 3] = peligro;

                            // Estado inicial: Pendiente
                            misiones[cantidadMisiones, 4] = 0;

                            cantidadMisiones++;

                            Console.WriteLine("Misión registrada correctamente.");
                        }
                        break;
                        
                    case 2:
                        if (cantidadMisiones == 0)
                        {
                            Console.WriteLine("No hay misiones registradas.");
                        }
                        else
                        {
                            Console.WriteLine("\n ----------TODAS LAS MISIONES----------");

                            for (int i = 0; i < cantidadMisiones; i++)
                            {
                                Console.WriteLine("\nID: " + misiones[i, 0]);
                                Console.WriteLine("Mapa: " + misiones[i, 1]);
                                Console.WriteLine("Objetos: " + misiones[i, 2]);
                                Console.WriteLine("Peligro: " + misiones[i, 3]);

                                if (misiones[i, 4] == 0)
                                {
                                    Console.WriteLine("Estado: Pendiente");
                                }
                                else if (misiones[i, 4] == 1)
                                {
                                    Console.WriteLine("Estado: En Curso");
                                }
                                else
                                {
                                    Console.WriteLine("Estado: Finalizado");
                                }
                            }
                        }

                        break;

                    case 3:
                        if (cantidadMisiones == 0)
                        {
                            Console.WriteLine("No hay misiones registradas.");
                        }
                        else
                        {
                            Console.Write("Ingrese el ID de la misión: ");
                            int id = int.Parse(Console.ReadLine());

                            int posicion = -1;

                            for (int i = 0; i < cantidadMisiones; i++)
                            {
                                if (misiones[i, 0] == id)
                                {
                                    posicion = i;
                                }
                            }

                            if (posicion == -1)
                            {
                                Console.WriteLine("No existe esa misión.");
                            }
                            else
                            {
                                if (misiones[posicion, 4] == 0)
                                {
                                    misiones[posicion, 4] = 1;
                                    Console.WriteLine("La misión ahora está EN CURSO.");
                                }
                                else 
                                 if (misiones[posicion, 4] == 1)
                                {
                                    misiones[posicion, 4] = 2;
                                    Console.WriteLine("La misión ahora está FINALIZADA.");
                                }
                                else
                                {
                                    Console.WriteLine("La misión ya está finalizada.");
                                }
                            }
                        }

                        break;

                    case 4:
                        bool hayEnCurso = false;

                        Console.WriteLine("\n--------MISIONES EN CURSO---------");

                        for (int i = 0; i < cantidadMisiones; i++)
                        {
                            if (misiones[i, 4] == 1)
                            {
                                hayEnCurso = true;

                                Console.WriteLine("ID: " + misiones[i, 0]);
                                Console.WriteLine("Mapa: " + misiones[i, 1]);
                                Console.WriteLine("Objetos: " + misiones[i, 2]);
                                Console.WriteLine("Peligro: " + misiones[i, 3]);
                                Console.WriteLine();
                            }
                        }

                        if (!hayEnCurso)
                        {
                            Console.WriteLine("No hay misiones en curso.");
                        }

                        break;

                    case 5:
                        if (cantidadMisiones == 0)
                        {
                            Console.WriteLine("No hay misiones registradas.");
                        }
                        else
                        {
                            int mayor = misiones[0, 2];

                            for (int i = 1; i < cantidadMisiones; i++)
                            {
                                if (misiones[i, 2] > mayor)
                                {
                                    mayor = misiones[i, 2];
                                }
                            }

                            Console.WriteLine("\n--------MISIÓN CARGADITA-------");

                            for (int i = 0; i < cantidadMisiones; i++)
                            {
                                if (misiones[i, 2] == mayor)
                                {
                                    Console.WriteLine("ID: " + misiones[i, 0]);
                                    Console.WriteLine("Mapa: " + misiones[i, 1]);
                                    Console.WriteLine("Objetos: " + misiones[i, 2]);
                                    Console.WriteLine("Peligro: " + misiones[i, 3]);
                                    Console.WriteLine();
                                }
                            }
                        }

                        break;


                    case 6:
                        Console.WriteLine("\n--------PROMEDIO DE PELIGRO POR MAPA--------");

                        for (int mapa = 1; mapa <= 3; mapa++)
                        {
                            int suma = 0;
                            int cantidad = 0;

                            for (int i = 0; i < cantidadMisiones; i++)
                            {
                                if (misiones[i, 1] == mapa)
                                {
                                    suma = suma + misiones[i, 3];
                                    cantidad++;
                                }
                            }

                            if (cantidad > 0)
                            {
                                double promedio = (double)suma / cantidad;
                                Console.WriteLine("Mapa " + mapa + ": " + promedio);
                            }
                            else
                            {
                                Console.WriteLine("Mapa " + mapa + ": No hay misiones.");
                            }
                        }

                        break;

                    case 7:
                        bool mapaValido = false;
                        int mapaBuscar = 0;

                        while (!mapaValido)
                        {
                            Console.Write("Ingrese el mapa (1-3): ");
                            mapaBuscar = int.Parse(Console.ReadLine());

                            if (mapaBuscar >= 1 && mapaBuscar <= 3)
                            {
                                mapaValido = true;
                            }
                            else
                            {
                                Console.WriteLine("Ese mapa no es de este juegazo.");
                            }
                        }

                        bool encontrado = false;

                        Console.WriteLine("\n--------MISIONES DEL MAPA " + mapaBuscar + "---------");

                        for (int i = 0; i < cantidadMisiones; i++)
                        {
                            if (misiones[i, 1] == mapaBuscar)
                            {
                                encontrado = true;

                                Console.WriteLine("ID: " + misiones[i, 0]);
                                Console.WriteLine("Objetos: " + misiones[i, 2]);
                                Console.WriteLine("Peligro: " + misiones[i, 3]);

                                if (misiones[i, 4] == 0)
                                {
                                    Console.WriteLine("Estado: Pendiente");
                                }
                                else 
                                 if (misiones[i, 4] == 1)
                                {
                                    Console.WriteLine("Estado: En Curso");
                                }
                                else
                                {
                                    Console.WriteLine("Estado: Finalizado");
                                }

                                Console.WriteLine();
                            }
                        }

                        if (!encontrado)
                        {
                            Console.WriteLine("No hay misiones en ese mapa.");
                        }

                        break;


                    case 8:
                        Console.WriteLine("Saliendo del sistema... ¡Esperemos que el PERO no sea letal!");
                        break;


                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                if (opcion != 8)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

           }
            while (opcion != 8);
             }
           }
         }




