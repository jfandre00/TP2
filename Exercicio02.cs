using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio02
    {
        public static void Executar()
        {
            Console.WriteLine("=== Exercício 2 - Dias até o Próximo Aniversário ===\n");

            Console.Write("Digite sua data de nascimento (dd/mm/aaaa): ");
            DateTime dataNascimento;

            // Validação da entrada
            while (!DateTime.TryParse(Console.ReadLine(), out dataNascimento))
            {
                Console.Write("Data inválida. Tente novamente (dd/mm/aaaa): ");
            }

            DateTime hoje = DateTime.Today;

            // Cria uma data do anivers. deste ano
            DateTime proximoAniversario = new DateTime(hoje.Year, dataNascimento.Month, dataNascimento.Day);

            // Se o anivers. deste ano já passou irei pegar o do próximo ano
            if (proximoAniversario < hoje)
            {
                proximoAniversario = proximoAniversario.AddYears(1);
            }

            // diferença em dias
            int diasRestantes = (proximoAniversario - hoje).Days;

            if (diasRestantes == 0)
            {
                Console.WriteLine("\nParabéns! Hoje é o seu aniversário!");
            }
            else if (diasRestantes == 1)
            {
                Console.WriteLine("\nFalta 1 dia para o seu aniversário!");
            }
            else
            {
                Console.WriteLine($"\nFaltam {diasRestantes} dias para o seu próximo aniversário.");
            }
        }
    }
}
