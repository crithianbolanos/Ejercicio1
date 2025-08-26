using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int b, h, area;
            Console.WriteLine("Escribir la base");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Escribir la altura");
            h = int.Parse(Console.ReadLine());
            area = (b * h) / 2;
            Console.WriteLine("El area del triangulo es:" + area);
        }
    }
}
