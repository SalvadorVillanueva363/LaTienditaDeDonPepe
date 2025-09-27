using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Items> Bolsa = new List<Items>();
            Items Redoxon = new Items("Redoxon", 20, 1.00f);
            Items Jugo = new Items("Jugo", 10, 2.00f);
            Items Pastel = new Items("Pastel", 3, 15.00f);
            Items Manzanas = new Items("Manzanas", 50, 50.00f);
            Items Naranjas = new Items("Naranjas", 50, 50.00f);
            Items Yogurt = new Items("Yogurt", 20, 16.00f);
            Items Vino = new Items("Vino", 5, 16.00f);
            Items Cerveza = new Items("Cerveza", 12, 12.00f);
            List<Items> Tiendita = new List<Items>() {Redoxon, Jugo, Pastel, Manzanas, Naranjas, Yogurt, Vino, Cerveza};
            Tiendita T = new Tiendita(Tiendita);

            Console.WriteLine("Y los billetes?");
            float Plata = float.Parse(Console.ReadLine());
            float Paga = 0;

            bool P = true;
            while (P)
            {
                Console.WriteLine("(1) Compra\n(2) Pagado");
                string p = Console.ReadLine();
                switch (p)
                {
                    default: P = false; break;
                    case "Primero":
                        T.Comprado(Bolsa, Plata, Paga);
                        break;
                    case "Segundo": Console.WriteLine("Compra realizada. Hasta la proxima"); Console.ReadLine(); P = false; break;
                }
            }
        }
    }
}
