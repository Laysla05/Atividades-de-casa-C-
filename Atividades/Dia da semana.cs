using System;
using System.Globalization;

namespace Dia.da.Semana
{
    class Program
    {
        static void Main(string[] args)
        {

            CultureInfo CI = CultureInfo.InvariantCulture;

            {
                Console.WriteLine("=== Dia da Semana ===");

                Console.Write("Digite um número de 1 a 7: ");
                int dia = int.Parse(Console.ReadLine(), CI);

                string nomeDia;

                if (dia == 1) nomeDia = "O Número 1 é consideerado Domingo";
                else if (dia == 2) nomeDia = "O Número 2 é consideerado Segunda-feira";
                else if (dia == 3) nomeDia = "O Número 3 é consideerado Terça-feira";
                else if (dia == 4) nomeDia = "O Número 4 é consideerado Quarta-feira";
                else if (dia == 5) nomeDia = "O Número 5 é consideerado Quinta-feira";
                else if (dia == 6) nomeDia = "O Número 6 é consideerado Sexta-feira";
                else if (dia == 7) nomeDia = "O Número 7 é consideerado Sábado";
                else nomeDia = "O Número digitado está inválido, por favor digite um número de 1 a 7";

                Console.WriteLine($"Resultado: {nomeDia}");
            }
        }
    }
    
}