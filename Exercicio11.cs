using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio11
    {
        public static void Executar()
        {
            Console.WriteLine("=== Tabuada Interativa ===\n");

            int numero;

            // Validação de entrada
            Console.Write("Digite um número inteiro para ver a tabuada: ");
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Digite um número inteiro: ");
            }

            Console.WriteLine($"\nTabuada do {numero}:");

            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }
        }
    }
}
