using System;
using System.Globalization;


namespace RealEmDolar

{
    class Program
    {
        static void Main(string[] args)
        {

            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Conversor de Dólar para Real ===");

            //aqui estou definindo a taxa de conversão 
            const double txc = 5.25;

            Console.WriteLine("Me diz, qual é o valor em dólar que deseja converter?");
            string E = Console.ReadLine();
            double R = double.Parse(E, CI);

            //aqui estou fazendo a conversão
            double vr = R * txc;

            Console.WriteLine($"O valor em reis é de: R$ {vr:F2}");


        }
    }
}