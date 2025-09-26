using System;
using System.Globalization;

namespace Par.ou.Impar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Par ou Ímpar===");

            Console.Write("Digite um número inteiro: ");
            int numero = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

            if (numero % 2 == 0)
            {
                Console.WriteLine($"O número {numero} é Par.");
            }
            else
            {
                Console.WriteLine($"O número {numero} é Ímpar.");
            }

        }
    }
}
