using System;

Console.Write("Meta: ");
double meta = double.Parse(Console.ReadLine());

Console.Write("Depósito mensal: ");
double deposito = double.Parse(Console.ReadLine());

double saldo = 0;
int mes = 0;

while (saldo < meta)
{
    mes++;
    saldo += deposito;
    Console.WriteLine($"Mês {mes}: {saldo:0.##}");
}

Console.WriteLine($"Meta em {mes} mês(es), com {saldo:0.##}");
