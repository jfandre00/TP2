using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio05
    {
        public static void Executar()
        {
            double celsius;

            Console.WriteLine("=== Conversor de Temperatura ===\n");
            Console.Write("Digite a temperatura em Celsius: ");
            // Lê a entrada e substitui '.' por ',' para compatibilidade com culturas
            // que usam vírgula como separador decimal
           

            string entrada = Console.ReadLine().Replace('.', ',');

            // Valida a entrada
            while (!double.TryParse(entrada, out celsius))
            {
                Console.Write("Valor inválido. Digite novamente: ");
                entrada = Console.ReadLine().Replace('.', ',');
            }

            double fahrenheit = celsius * 9.0 / 5.0 + 32.0;
            double kelvin = celsius + 273.15;

            Console.WriteLine("\n=== Resultados ===");
            Console.WriteLine($"Fahrenheit: {fahrenheit:F2} °F");
            Console.WriteLine($"Kelvin    : {kelvin:F2} K");
        }
    }
}
