using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    class Tiendita
    {
        private List<Items> items = new List<Items>();

        public Tiendita(List<Items> I)
        {
            this.items = I;
        }

        public void Comprado(List<Items> E, float F, float G)
        {
            bool A = true;
            while (A)
            {
                Console.WriteLine("Elige el item:");
                for (int i = 0; i < items.Count(); i++)
                {
                    Console.WriteLine($"({i}) {items[i].precioYaDefinido()} {items[i].nombre()}");
                }
                int index = int.Parse(Console.ReadLine());

                if (F < items[index].precioYaDefinido() || items[index].cantidadDisponible() == 0)
                {
                    Console.WriteLine("NO PUEDES COMPRAR ESTO!!!!!");
                    Console.ReadLine();
                }
                else
                {
                    for (int i = 0; i < items.Count(); i++)
                    {
                        if (i == index)
                        {
                            E.Add(items[i]);
                            Console.WriteLine($"Pusiste {items[i].nombre()}");
                            F -= items[i].precioYaDefinido();
                            G += items[i].precioYaDefinido();
                            items[i].Quitar();
                        }
                    }
                }
                Console.WriteLine("¿Eso es todo?\n(1) Sí\n(2) No");
                string B = Console.ReadLine();
                if (B == "2")
                {
                    A = false;
                }
            }
            Bolsa(E, F, G);
        }

        public void Bolsa(List<Items> E, float F, float G)
        {
            Console.WriteLine("Haz las compras:");
            foreach (var item in E)
            {
                Console.WriteLine(item.nombre(), item.precioYaDefinido());
            }
            Console.WriteLine("Pagaste s/." + G);
            Console.WriteLine("Te queda s/." + F);
            Console.ReadLine();
        }
    }

}
