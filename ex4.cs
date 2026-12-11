using System;

int opcao;

do
{
    Console.WriteLine();
    Console.WriteLine("1 - Converter Celsius para Fahrenheit");
    Console.WriteLine("2 - Tabuada");
    Console.WriteLine("3 - Maior de dois números");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");

    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Temperatura em Celsius: ");
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = celsius * 1.8 + 32;
            Console.WriteLine($"{celsius:0.##} C = {fahrenheit:0.##} F");
            break;

        case 2:
            Console.Write("Digite um número: ");
            int numero = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
            break;

        case 3:
            Console.Write("Primeiro número: ");
            double primeiro = double.Parse(Console.ReadLine());

            Console.Write("Segundo número: ");
            double segundo = double.Parse(Console.ReadLine());

            if (primeiro > segundo)
            {
                Console.WriteLine($"O maior é {primeiro:0.##}");
            }
            else if (segundo > primeiro)
            {
                Console.WriteLine($"O maior é {segundo:0.##}");
            }
            else
            {
                Console.WriteLine("Os dois são iguais");
            }
            break;

        case 0:
            Console.WriteLine("Até logo!");
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }

} while (opcao != 0);
