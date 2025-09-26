using System;
using System.Globalization;

namespace SituacaoDoAluno
{
    class Program
    {
        static void Main(string[] args)
        {
             
            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Situação do Aluno ===");

            Console.Write("Digite a nota do aluno de 0 a 10: ");
            double nota = double.Parse(Console.ReadLine(), CI);

            if (nota >= 7)
                {
                Console.WriteLine("Aluno Aprovado");
            }
            else if (nota >= 5)
            {
                Console.WriteLine("Aluno Recuperação");
            }
            else
            {
                Console.WriteLine("Aluno Reprovado");
            }
        }
    }
}