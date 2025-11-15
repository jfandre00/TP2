using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP2
{
    internal class Exercicio04
    {
        public static void Executar()
        {
            Console.WriteLine("=== Formulário de Cadastro Simples ===\n");

            Console.Write("Digite seu nome: ");
            string nome = Console.ReadLine();

            int idade;

            Console.Write("Digite sua idade: ");
            string entrada = Console.ReadLine();

            // Validação para garantir que a idade seja um número inteiro válido
            while (!int.TryParse(entrada, out idade))
            {
                Console.Write("Idade inválida. Digite uma idade válida: ");
                entrada = Console.ReadLine();
            }



            Console.Write("Digite seu telefone (somente números): ");

            // Validação para garantir que o telefone contenha apenas números
            string telefone = Console.ReadLine();
            while (!telefone.All(char.IsDigit))
            {
                Console.Write("Telefone inválido. Digite apenas números: ");
                telefone = Console.ReadLine();
            }

            Console.Write("Digite seu e-mail: ");
            string email = Console.ReadLine();

            Console.Clear();
            Console.WriteLine("=== Dados Cadastrados ===\n");
            Console.WriteLine($"Nome     : {nome}");
            Console.WriteLine($"Idade    : {idade}");
            Console.WriteLine($"Telefone : {telefone}");
            Console.WriteLine($"E-mail   : {email}");
        }
    }
}
