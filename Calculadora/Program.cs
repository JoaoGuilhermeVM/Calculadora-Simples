using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    class Program
    {
        public static void Main(string[] args)
        {
            NameTitle.DisplayTitle();

            double soma;
            double subtracao;
            double multiplicacao;
            double divisao;

            while (true)
            {
                Console.WriteLine("Digite o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Digite o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Escolha a operação desejada (1 - Soma, 2 - Subtração, 3 - Multiplicação, 4 - Divisão): ");
                double opcao;
                while (!double.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida! Digite novamente.");
                }

                switch (opcao)
                {
                    case 1:
                        soma = num1 + num2;
                        Console.WriteLine("O resultado da soma é: " + soma.ToString("F2"));
                        break;
                    case 2:
                        subtracao = num1 - num2;
                        Console.WriteLine("O resultado da subtração é: " + subtracao.ToString("F2"));
                        break;
                    case 3:
                        multiplicacao = num1 * num2;
                        Console.WriteLine("O resultado da multiplicação é: " + multiplicacao.ToString("F2"));
                        break;
                    case 4:
                        if (num2 == 0)
                        {
                            Console.WriteLine("Erro: Divisão por zero não é permitida.");
                            break;
                        }
                        else
                        {
                            divisao = num1 / num2;
                            Console.WriteLine("O resultado da divisão é: " + divisao.ToString("F2"));
                        }
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
                Console.WriteLine("Deseja realizar outra operação? (S/N)");
                string resposta = Console.ReadLine();
                if (resposta.ToUpper() != "S")
                {
                    break;
                }
            }
        }
    }
}
