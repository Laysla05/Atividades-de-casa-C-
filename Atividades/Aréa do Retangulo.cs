using System;
using System.Globalization;

namespace C.AreaRetangulo
{
    class Program
    {
        static void Main(string[] args)
        {   
            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.Write("Digitet a base do seu Retângulo:");
            string Base = Console.ReadLine();
            double N1 = double.Parse(Base, CI);

            Console.Write("Certo, agora digite a altura do seu Retângulo:");
            string Altura = Console.ReadLine();
            double N2 = double.Parse(Altura, CI);

            double resultado = N1 * N2;
            Console.WriteLine($"A Área do seu retangulo é a: {resultado}");



        }
    }
}