using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio06
    {
        public static void Executar()
        {
            Console.WriteLine("=== Cálculo de IMC ===\n");

            double peso, altura;

            // Seguindo o padrão de validação dos outros exercícios

            Console.Write("Digite seu peso (kg): ");
            string entradaPeso = Console.ReadLine().Replace('.', ',');

            while (!double.TryParse(entradaPeso, out peso) || peso <= 0)
            {
                Console.Write("Peso inválido. Digite novamente: ");
                entradaPeso = Console.ReadLine().Replace('.', ',');
            }

            
            Console.Write("Digite sua altura (m): ");
            string entradaAltura = Console.ReadLine().Replace('.', ',');

            while (!double.TryParse(entradaAltura, out altura) || altura <= 0)
            {
                Console.Write("Altura inválida. Digite novamente: ");
                entradaAltura = Console.ReadLine().Replace('.', ',');
            }

            double imc = peso / (altura * altura);

            string classificacao;

            // retirado da tabela da OMS
            if (imc < 18.5)
                classificacao = "Abaixo do peso";
            else if (imc < 25)
                classificacao = "Peso normal";
            else if (imc < 30)
                classificacao = "Sobrepeso";
            else if (imc < 35)
                classificacao = "Obesidade Grau I";
            else if (imc < 40)
                classificacao = "Obesidade Grau II";
            else
                classificacao = "Obesidade Grau III";

            Console.WriteLine("\n=== Resultado ===");
            Console.WriteLine($"IMC: {imc:F2}");
            Console.WriteLine($"Classificação: {classificacao}");
        }
    }
}
