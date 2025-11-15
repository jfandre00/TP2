using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio10
    {
        public static void Executar()
        {
            Console.WriteLine("=== Contagem Regressiva ===\n");

            int numero;

            // Validação para garantir número inteiro e não negativo
            Console.Write("Digite um número inteiro para iniciar a contagem regressiva: ");
            while (!int.TryParse(Console.ReadLine(), out numero) || numero < 0)
            {
                Console.Write("Entrada inválida. Digite um número inteiro maior ou igual a 0: ");
            }

            Console.WriteLine("\nContagem regressiva:");

            for (int i = numero; i >= 0; i--)
            {
                if (i != 0)
                    Console.Write(i + ", ");
                else
                    Console.WriteLine(i); // para não aparecer a vírgula no final!
            }
        }
    }
}
