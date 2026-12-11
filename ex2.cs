using System;

Console.Write("Quantas notas? ");
int quantidade = int.Parse(Console.ReadLine());

double total = 0;

for (int i = 1; i <= quantidade; i++)
{
    Console.Write($"Nota {i}: ");
    double nota = double.Parse(Console.ReadLine());
    total += nota;
}

double media = total / quantidade;

if (media >= 7)
{
    Console.WriteLine($"Média {media:0.##} — Aprovado");
}
else
{
    Console.WriteLine($"Média {media:0.##} — Reprovado");
}
