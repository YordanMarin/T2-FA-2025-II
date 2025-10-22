using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca1;

namespace SEM10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClaseVenta c = new ClaseVenta();

            int opc = menu();

            switch (opc)
            {
                case 1: c.VentaPasaje(); break;
                case 2: break;
                case 3: break;
                case 4: return;
            }

        }

        static int menu()
        {
            string opc;
            int op;

            Console.WriteLine("---------------------------------------");
            Console.WriteLine("    SITEMA DE GESTIÓN DE TRANSPORTE    ");
            Console.WriteLine("---------------------------------------\n");
            Console.WriteLine("[1] - Venta de pasajes");
            Console.WriteLine("[2] - Venta de pasajes");
            Console.WriteLine("[3] - Venta de pasajes");
            Console.WriteLine("[4] - Venta de pasajes\n");

            do
            {
                Console.Write("Ingrese una opción del [1] - [4]: ");
                opc = Console.ReadLine();

                if(int.TryParse(opc, out op))
                {
                    if (op <= 0 | op > 4)
                        Console.WriteLine("Error. Opción no valida.\n");
                    else break;
                }
                else
                {
                    Console.WriteLine("Solo se permiten números\n");
                }
            } while (op <=0 | op > 4);
            return op;
        }
    }
}
