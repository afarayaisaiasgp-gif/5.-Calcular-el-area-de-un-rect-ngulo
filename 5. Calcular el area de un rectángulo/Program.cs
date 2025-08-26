using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.Calcular_el_area_de_un_rectángulo
{
    class Program
    {
        static void Main(string[] args)
        {
            int bas, alt, result;
            Console.WriteLine("Ingrese la altura del Rectangulo: ");
            alt = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa la base del rectángulo: ");
            bas = int.Parse(Console.ReadLine());
            result = bas * alt;
            Console.Write("El área del Rectangulo es: " + result + "cm 2");
        }
    }
}
