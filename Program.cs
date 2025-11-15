namespace TP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            do
            {
                Console.Clear();
                Console.WriteLine("TP2 de Andre Loureiro Montini Ferreira");
                Console.WriteLine("========== MENU DE EXERCÍCIOS ==========");
                Console.WriteLine("1 - Exercício 1");
                Console.WriteLine("2 - Exercício 2");
                Console.WriteLine("3 - Exercício 3");
                Console.WriteLine("4 - Exercício 4");
                Console.WriteLine("5 - Exercício 5");
                Console.WriteLine("6 - Exercício 6");
                Console.WriteLine("7 - Exercício 7");
                Console.WriteLine("8 - Exercício 8");
                Console.WriteLine("9 - Exercício 9");
                Console.WriteLine("10 - Exercício 10");
                Console.WriteLine("11 - Exercício 11");
                Console.WriteLine("12 - Exercício 12");
                Console.WriteLine("0 - Sair");
                Console.Write("\nEscolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                // tenta converter a entrada para inteiro, se falhar define uma opção inválida (-1)
                {
                    opcao = -1; 
                }

                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        Exercicio01.Executar();
                        break;
                    case 2:
                        Exercicio02.Executar();
                        break;
                    case 3:
                        Exercicio03.Executar();
                        break;
                    case 4:
                        Exercicio04.Executar();
                        break;
                    case 5:
                        Exercicio05.Executar();
                        break;
                    case 6:
                        Exercicio06.Executar();
                        break;
                    case 7:
                        Exercicio07.Executar();
                        break;
                    case 8:
                        Exercicio08.Executar();
                        break;
                    case 9:
                        Exercicio09.Executar();
                        break;
                    case 10:
                        Exercicio10.Executar();
                        break;
                    case 11:
                        Exercicio11.Executar();
                        break;
                    case 12:
                        Exercicio12.Executar();
                         break;
                    case 0:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }

            } while (opcao != 0);
        }
    }
}
