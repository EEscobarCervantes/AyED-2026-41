using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            //INSTANCIAR CLASE ====> DECLARAR OBJETO
            Mate mateMadera = new Mate(200, 4, 10, "Madera", true, true);
            Mate mateMetalicoSinAsas = new Mate(100, 3, 10, "metalico", true, true);
            Mate mateRojo = new Mate(150, 5, 10, "vidrio", true, false);
            Mate mateCeramica = new Mate(150, 5, 10, "ceremica", false, false);
            Mate matePequeñoConAsas = new Mate(50, 2, 5, "metal", true, false);
            Mate mateMetalicoConAsas= new Mate(100, 7, 4, "metal", true, true);
         
        }

    }
    class Mate
    {
        // ATRIBUTOS
      private int capacidad;
      private int radio;
      private int alto;
      private string material;
      private bool estalaqueado;
      private bool tiene_bombilla;
      private int cantAgua = 0;
     // CONSTRUCTOR
     public Mate(int capacidad, int radio, int alto, string material , bool estalaqueado,bool tiene_bombilla)
    {
        this.capacidad = capacidad;
        this.radio = radio;
        this.alto = alto;
        this.material = material;
        this.estalaqueado = estalaqueado;
        this.tiene_bombilla = tiene_bombilla;
    }

        //METODOS
 
        public void Tomar (int cantidad)
        {
            cantAgua -= cantidad;
            if (cantAgua < 0)
            {
                cantAgua = 0;
            }
        }
        public void Cebar()
        {
            cantAgua = capacidad;
        }
        public int getcantAgua()
        {
            return cantAgua;
        }
    }
}



