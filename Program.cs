using System;
using ValidadorCartaoCredito.src.model;

class Program
{
    static void Main(string[] args)
    {
        // Exemplo de uso
        Console.WriteLine("Digite o número do cartão de crédito para validação:");
        string cardNumber = Console.ReadLine()?.Replace(" ", string.Empty) ?? string.Empty; 
        string result = ValidarCartao.ValidateCreditCard(cardNumber);
        Console.WriteLine(result);
    }
}

