using System;
using System.Globalization;

namespace LoginSimples
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("== Login ==");

            CultureInfo CI = CultureInfo.InvariantCulture;
            
            string usuario = "Laysla Silva";
            string senha = "16061855";


            Console.WriteLine("Nome de usuário:");
            string ud = Console.ReadLine();

            Console.WriteLine("Senha:");
            string sd = Console.ReadLine();

            if (ud == usuario && sd == senha)
            {
                Console.WriteLine($"Bem-vindo,{usuario}! ");
            }
            else
            {
                Console.WriteLine("Nome do usuário ou senha estão incorretos. Tente novamente.");
            }
        }
    }
}