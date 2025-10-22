using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca1
{
    public class ClaseVenta
    {
        public void VentaPasaje()
        {
            int dni, numAsiento;
            string nombres, apellidos;
            double costoPasaje;
            Console.Clear();
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("            VENTA PASAJES          ");
            Console.WriteLine("-----------------------------------\n");

            while (true)
            {
                int c=0;
                Console.Write("DNI pasajero: ");
                dni = int.Parse(Console.ReadLine());

                while(dni > 0)
                {
                    dni /= 10;
                    c++;
                }

                if (c == 8) break;
                else Console.WriteLine("Error. Solo se permiten 8 digitos");
            }
        }
    }
}
