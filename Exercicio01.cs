using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio01
    {
        public static void Executar()
        {
            Console.WriteLine("=== Exercício 1 - Cálculo de Idade Precisa ===\n");

            Console.Write("Digite sua data de nascimento (dd/mm/aaaa): ");
            DateTime dataNascimento;

            // Validação da entrada
            while (!DateTime.TryParse(Console.ReadLine(), out dataNascimento))
            {
                Console.Write("Data inválida. Tente novamente (dd/mm/aaaa): ");
            }

            DateTime hoje = DateTime.Today;

            if (dataNascimento > hoje)
            {
                Console.WriteLine("\nData de nascimento no futuro não é válida!");
                return;
            }

            // Cálculo da idade exata
            int anos = hoje.Year - dataNascimento.Year;
            int meses = hoje.Month - dataNascimento.Month;
            int dias = hoje.Day - dataNascimento.Day;

            // Ajuste se o mês/dia ainda não chegou neste ano
            if (dias < 0)
            {
                meses--;
                int diasNoMesAnterior = DateTime.DaysInMonth(hoje.Year, (hoje.Month == 1 ? 12 : hoje.Month - 1));
                dias += diasNoMesAnterior;
            }

            if (meses < 0)
            {
                anos--;
                meses += 12;
            }

            Console.WriteLine($"\nVocê tem {anos} ano(s), {meses} mês(es) e {dias} dia(s).");
        }
    }
}
