using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio07
    {
        public static void Executar()
        {
            int numero;

            Console.Write("Digite um número inteiro: ");

            // Validação da entrada
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Digite um número inteiro válido: ");
            }

            if (numero % 2 == 0)
            {
                Console.WriteLine($"O número {numero} é PAR.");
            }
            else
            {
                Console.WriteLine($"O número {numero} é ÍMPAR.");
            }
        }
    }
}
