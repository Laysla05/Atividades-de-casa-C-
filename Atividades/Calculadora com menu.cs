using System;
using System.Globalization;

namespace ParOuImpar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tutorial youtube canal Sharpax

            CultureInfo CI = CultureInfo.InvariantCulture;

            Console.WriteLine("Escolha qual operação deseja fazer:");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão;\n");

            int operacao = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o primeiro número:");
            int n1 = int.Parse(Console.ReadLine(), CI);

            Console.WriteLine("Digite o segundo número:");
            int n2 = int.Parse(Console.ReadLine(), CI);

            int resultado = 0;

            // O switch serve para escolher um bloco de código a ser executado de acordo com o valor de uma variável ou expressão.
            switch (operacao)
            {
                // cada opção que o programa pode executar.
                case 1:// Se o usuário digitou 1
                    {
                        resultado = Adicao(n1, n2);
                        break;// encerra este caso
                    }
                case 2:// Se o usuário digitou 2
                    {
                        resultado = Subtracao(n1, n2);
                        break;// encerra este caso
                    }
                case 3:// Se o usuário digitou 3
                    {
                        resultado = Multiplicacao(n1, n2);
                        break;// encerra este caso
                    }
                case 4:// Se o usuário digitou 4
                    {
                        resultado = Divisao(n1, n2);
                        break;// encerra este caso
                    }
                    default:// Se o usuário digitou algo diferente de 1, 2, 3 ou 4
                        Console.WriteLine("Número inválido, por favor digite o número.");
                        return;// encerra o programa
                    
            }
                        Console.WriteLine("O resultado da operação com os números {0} e {1} é: {2}", n1, n2, resultado);
                        Console.WriteLine();
        }








        public static int Adicao(int numero1, int numero2)
        {
            int result = numero1 + numero2;
            // return encerra a execução
            return result;
        }

        public static int Subtracao(int numero1, int numero2)
        {
            int result = numero1 - numero2;
            // return encerra a execução
            return result;
        }

        public static int Multiplicacao(int numero1, int numero2)
        {
            int result = numero1 * numero2;
            // return encerra a execução
            return result;
        }

        public static int Divisao(int numero1, int numero2)
        {
            int result = numero1 / numero2;
            // return encerra a execução
            return result;
        }
    }
}
