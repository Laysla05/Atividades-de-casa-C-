using System;
using System.Globalization;

namespace Comparador.de.Números
{
    class Program
    {
        static void Main(string[] args)
        {

            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Comparador de Números");

            Console.Write("Digite o primeiro número: ");
            double n1 = double.Parse(Console.ReadLine(), CI);

            Console.Write("Digite o segundo número: ");
            double n2 = double.Parse(Console.ReadLine(), CI);

            if (n1 > n2)
            {
                Console.WriteLine("O primeiro número é maior.");
            }
            else if (n2 > n1)
            {
                Console.WriteLine("O segundo número é maior.");
            }
            else
            {
                Console.WriteLine("Os dois números são iguais.");
            }
        }
    }
}