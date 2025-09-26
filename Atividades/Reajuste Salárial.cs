using System;
using System.Globalization;


namespace ReajusteSalarial
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Reajuste Salárial R$ ===");

            Console.WriteLine("Me diz, Qual é o seu salário atual?");
            double sat = double.Parse(Console.ReadLine(), CI);

            Console.WriteLine("Certo, agora me diz, qual é a porcentagem do reajuste do Salário?");
            double pr = double.Parse(Console.ReadLine(), CI);

            //aqui estou calculando o novo salário
            double ns = sat + (sat * pr / 100);   

            Console.WriteLine($"O seu novo Salário será de: R$ {ns:F2}.\nParabéns pelo o novo Salário!");



        }
    }
}