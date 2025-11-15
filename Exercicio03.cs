using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio03
    {
        public static void Executar()
        {
            Console.WriteLine("=== Exercício 3 - Diferença Entre Duas Datas ===\n");

            // Entrada das duas datas
            Console.Write("Digite a primeira data (dd/mm/aaaa): ");
            DateTime data1;

            // Validação da primeira data
            while (!DateTime.TryParse(Console.ReadLine(), out data1))
            {
                Console.Write("Data inválida. Tente novamente (dd/mm/aaaa): ");
            }

            Console.Write("Digite a segunda data (dd/mm/aaaa): ");
            DateTime data2;

            // Validação da segunda data
            while (!DateTime.TryParse(Console.ReadLine(), out data2))
            {
                Console.Write("Data inválida. Tente novamente (dd/mm/aaaa): ");
            }

            // Garante que data1 seja a menor
            if (data1 > data2)
            {
                DateTime temp = data1;
                data1 = data2;
                data2 = temp;
            }

            // Calcula a diferença total em dias (com TimeSpan)
            TimeSpan diferencaDias = data2 - data1;

            // Calcula a diferença em anos, meses e dias de forma exata
            int anos = data2.Year - data1.Year;
            int meses = data2.Month - data1.Month;
            int dias = data2.Day - data1.Day;

            if (dias < 0)
            {
                meses--;
                int diasNoMesAnterior = DateTime.DaysInMonth(data2.Year, (data2.Month == 1 ? 12 : data2.Month - 1));
                dias += diasNoMesAnterior;
            }

            if (meses < 0)
            {
                anos--;
                meses += 12;
            }

            Console.WriteLine("\n=== Resultado ===");
            Console.WriteLine($"Diferença total: {diferencaDias.Days} dia(s)");
            Console.WriteLine($"Equivale a: {anos} ano(s), {meses} mês(es) e {dias} dia(s)");
        }
    }
}
