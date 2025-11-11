using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1;
namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1  C = new Class1();
            C.insertar();
            Console.WriteLine("Desordenado");
            C.mostrar();
            Console.WriteLine("Ordenandos");
            C.OrdenarElemento();

        }
    }
}
