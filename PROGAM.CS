using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite os 9 primeiros números do CPF: ");
        string cpf = Console.ReadLine();

        if (cpf.Length != 9)
        {
            Console.WriteLine("Digite exatamente 9 números.");
            return;
        }

        // Primeiro DV
        int soma = 0;
        int peso = 10;

        for (int i = 0; i < 9; i++)
        {
            soma += (cpf[i] - '0') * peso;
            peso--;
        }

        int resto = soma % 11;
        int dv1 = (resto < 2) ? 0 : 11 - resto;

        cpf += dv1;

        // Segundo DV
        soma = 0;
        peso = 11;

        for (int i = 0; i < 10; i++)
        {
            soma += (cpf[i] - '0') * peso;
            peso--;
        }

        resto = soma % 11;
        int dv2 = (resto < 2) ? 0 : 11 - resto;

        Console.WriteLine($"CPF completo: {cpf}{dv2}");
    }
}CD 