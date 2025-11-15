using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio08
    {
        public static void Executar()
        {
            double nota;

            Console.Write("Digite uma nota de 0 a 10: ");

            // Validação da entrada
            while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
            {
                Console.Write("Entrada inválida. Digite uma nota entre 0 e 10: ");
            }

            string classificacao;

            if (nota < 5)
            {
                classificacao = "Insuficiente";
            }
            else if (nota < 7)
            {
                classificacao = "Regular";
            }
            else if (nota < 9)
            {
                classificacao = "Bom";
            }
            else
            {
                classificacao = "Excelente";
            }

            Console.WriteLine($"Classificação: {classificacao}");
        }
    }
}
