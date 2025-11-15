using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio12
    {
        public static void Executar()
        {
            Console.WriteLine("=== Jogo de Adivinhação ===\n");
            Console.WriteLine("Tente adivinhar o número secreto de 1 a 100!\n");

            Random random = new Random();
            int numeroSecreto = random.Next(1, 101); // gera número entre 1 e 100 (inclusivo)
            int palpite = 0;
            int tentativas = 0;

            while (palpite != numeroSecreto)
            {
                Console.Write("Digite seu palpite: ");
                string entrada = Console.ReadLine();

                // validação de entrada
                if (!int.TryParse(entrada, out palpite) || palpite < 1 || palpite > 100)
                {
                    Console.WriteLine("Entrada inválida! Digite um número inteiro entre 1 e 100.");
                    continue; // volta para o início do loop
                }

                tentativas++;

                if (palpite < numeroSecreto)
                {
                    Console.WriteLine("O número secreto é MAIOR!");
                }
                else if (palpite > numeroSecreto)
                {
                    Console.WriteLine("O número secreto é MENOR!");
                }
                else
                {
                    Console.WriteLine($"\nParabéns! Você acertou o número secreto {numeroSecreto} em {tentativas} tentativa(s)!");
                }
            }
        }
    }
}
