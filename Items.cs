using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Items
    {
        private string Nombre;
        private int CantidadDisponible;
        private float PrecioYaDefinido;

        public Items(string A, int B, float C)
        {
            this.Nombre = A;
            this.CantidadDisponible = B;
            this.PrecioYaDefinido = C;
        }

        public string nombre()
        {
            return Nombre;
        }

        public int cantidadDisponible()
        {
            return CantidadDisponible;
        }

        public float precioYaDefinido()
        {
            return PrecioYaDefinido;
        }

        public void Quitar()
        {
            CantidadDisponible--;
        }

    }
}
