using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio09
    {
        public static void Executar()
        {
            Console.WriteLine("=== Calculadora de Salário Líquido ===\n");

            double salarioBruto;

            Console.Write("Digite seu salário bruto mensal (em R$): ");
            while (!double.TryParse(Console.ReadLine().Replace('.', ','), out salarioBruto) || salarioBruto < 0)
            {
                Console.Write("Valor inválido. Digite um salário bruto válido: ");
            }

            // Cálculo do imposto de renda baseado nas faixas de 2025
            // Conforme solicitado pelo professor em aula
            double ir; 
            double aliquota;
            double deducao;

            if (salarioBruto <= 2428.80)
            {
                aliquota = 0.0;
                deducao = 0.0;
            }
            else if (salarioBruto <= 2826.65)
            {
                aliquota = 0.075;
                deducao = 182.16;
            }
            else if (salarioBruto <= 3751.05)
            {
                aliquota = 0.15;
                deducao = 394.16;
            }
            else if (salarioBruto <= 4664.68)
            {
                aliquota = 0.225;
                deducao = 675.49;
            }
            else
            {
                aliquota = 0.275;
                deducao = 908.73;
            }

            // cálculo do imposto IR
            ir = salarioBruto * aliquota - deducao;

            if (ir < 0) ir = 0; // aqui vou prevenir caso dê IR negativo

            double salarioLiquido = salarioBruto - ir;

            Console.WriteLine("\n=== Resultado ===");
            Console.WriteLine($"Salário bruto: R$ {salarioBruto:F2}");
            Console.WriteLine($"Alíquota aplicada: {aliquota * 100:0.0}%");
            Console.WriteLine($"Parcela a deduzir: R$ {deducao:F2}");
            Console.WriteLine($"Imposto de Renda descontado: R$ {ir:F2}");
            Console.WriteLine($"Salário líquido: R$ {salarioLiquido:F2}");
        }
    }
}
