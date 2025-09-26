using System;
using System.Globalization;


namespace Divisão.de.Resto
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Divisão e Resto ===");


            Console.Write("Digite o primeiro número:");
            int n1 = int.Parse(Console.ReadLine());

            Console.Write("Digite o segundo número:");
            int n2 = int.Parse(Console.ReadLine());


            if (n2 == 0)
            {
                Console.WriteLine("Não é possível dividir por ZERO!");
            }
            else
            {
                int dv = n1 / n2;
                int resto = n1 % n2;

                Console.WriteLine($"A Divisão do número {n1} por {n2} = {dv}. \nTento como resto {resto}");
            }


        }
    }
}