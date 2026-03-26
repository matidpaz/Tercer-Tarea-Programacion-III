using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principal
{
    class Program
    {
        static void Main(string[] args)
        {
            Cafetera cf = new Cafetera();
            cf.mostrarEstado();
            Console.WriteLine("---------------");
            cf.cargarAgua(500);
            cf.mostrarEstado();
            Console.WriteLine("---------------");
            cf.servirTaza();
            cf.mostrarEstado();
            Console.WriteLine("---------------");
            cf.servirTaza(400);
            cf.mostrarEstado();
            Console.WriteLine("****************");
            Cafetera cf2 = new Cafetera(2000, 1500);
            cf2.mostrarEstado();
        }
    }
}
