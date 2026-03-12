using System;

namespace Projeto_2DS.exemplos
{
    public static class Exercicios
    {
        public static void Executar()

        {
            int opcao;

            Console.WriteLine("===========ESCOLHA UMA OPÇÃO===========");
            Console.WriteLine("1 - Conversão de temperatura");
            Console.WriteLine("2 - Cálculo de área de retângulo");
            Console.WriteLine("3 - Média de alunos");
            Console.WriteLine("4 - Desconto em produto");
            Console.WriteLine("5 - Contagem regressiva");
            Console.WriteLine("=======================================");

            Console.Write("Escolha um exercício: " );
            opcao = int.Parse(Console.ReadLine());
            Console.WriteLine("=======================================");

            if (opcao == 1)
            {
                double celsius, fahrenheit, kelvin;

                Console.Write("Digite a temperatura em Celsius: ");
                celsius = double.Parse(Console.ReadLine());

                fahrenheit = (celsius * 9 / 5) + 32;
                kelvin = celsius + 273;

                Console.WriteLine("Fahrenheit: " + fahrenheit);
                Console.WriteLine("Kelvin: " + kelvin);
            }

            else if (opcao == 2)
            {
                double baseR, altura, area;

                Console.Write("Digite a base: ");
                baseR = double.Parse(Console.ReadLine());

                Console.Write("Digite a altura: ");
                altura = double.Parse(Console.ReadLine());

                area = baseR * altura;

                Console.WriteLine("Área do retângulo: " + area);
            }

            else if (opcao == 3)
            {
                double n1, n2, media;

                Console.Write("Digite a primeira nota: ");
                n1 = double.Parse(Console.ReadLine());

                Console.Write("Digite a segunda nota: ");
                n2 = double.Parse(Console.ReadLine());

                media = (n1 + n2) / 2;

                Console.WriteLine("Média: " + media);
            }

            else if (opcao == 4)
            {
                double preco, desconto, total;

                Console.Write("Digite o preço do produto: ");
                preco = double.Parse(Console.ReadLine());

                Console.Write("Digite o desconto (%): ");
                desconto = double.Parse(Console.ReadLine());

                total = preco - (preco * desconto / 100);

                Console.WriteLine("Preço com desconto: " + total);
            }

            else if (opcao == 5)
            {
                for (int i = 10; i >= 0; i--)
                {
                    Console.WriteLine(i);
                }
            }

            else
            {
                Console.WriteLine("Opção inválida!");
            }

        }
    }
}