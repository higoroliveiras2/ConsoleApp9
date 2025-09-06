using System;
using System.Globalization;

namespace testandoigualde;

class Program
{
    static void Main(string[] args)
    {
        // Jogo de adivinhação de número
        int numeroSecreto = 6;
        // Solicitar ao usuário que adivinhe o número
        Console.Write(" \t\t Advinhe o número secreto: (exemplo: entre 1 a 10):\t\n");
        // Ler o número digitado pelo usuário
        int numeroDigitado = int.Parse(Console.ReadLine());

        if(numeroDigitado == numeroSecreto)
        {
            Console.WriteLine(" \t\n Parabéns! Você adivinhou o número secreto!\t\n");
        }
        else
        {
            Console.WriteLine(" \t\n Que pena! Você não adivinhou o número secreto. Tente novamente!\t\n");
        }


    }
}