using EstoqueConsole.Servico;

namespace EstoqueConsole
{
    // ================================================================
    //  Classe principal do sistema de controle de estoque
    // ----------------------------------------------------------------
    //   - Exibe o menu principal
    //   - Redireciona as ações do usuário
    //   - Controla o ciclo principal do programa
    // ================================================================
    internal class Program
    {
        static void Main()
        {
            // Instancia o serviço de inventário (carrega produtos e movimentos)
            var inventario = new InventarioServico();
            int opcao;

            // Loop principal do menu
            do
            {
                // -----------------------------
                // Cabeçalho do sistema
                // -----------------------------
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("===============================================");
                Console.WriteLine("         SISTEMA DE CONTROLE DE ESTOQUE        ");
                Console.WriteLine("===============================================");
                Console.ResetColor();

                // Exibe as opções do menu
                Console.WriteLine("\n 1 - Listar produtos");
                Console.WriteLine(" 2 - Cadastrar produto");
                Console.WriteLine(" 3 - Editar produto");
                Console.WriteLine(" 4 - Excluir produto");
                Console.WriteLine(" 5 - Dar ENTRADA em estoque");
                Console.WriteLine(" 6 - Dar SAÍDA de estoque");
                Console.WriteLine(" 7 - Estoque abaixo do mínimo");
                Console.WriteLine(" 8 - Extrato por produto (ID)");
                Console.WriteLine(" 9 - Salvar dados");
                Console.WriteLine(" 0 - Sair\n");

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("===============================================\n");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Escolha uma opção: ");
                Console.ResetColor();

                // Lê e converte a escolha do usuário
                int.TryParse(Console.ReadLine(), out opcao);

                Console.Clear(); // limpa a tela antes de cada operação

                // -----------------------------
                // Ações correspondentes à opção
                // -----------------------------
                switch (opcao)
                {
                    case 1: inventario.ListarProdutos(); break;
                    case 2: inventario.CadastrarProduto(); break;
                    case 3: inventario.EditarProduto(); break;
                    case 4: inventario.RemoverProduto(); break;
                    case 5: inventario.EntradaEstoque(); break;
                    case 6: inventario.SaidaEstoque(); break;
                    case 7: inventario.RelatorioAbaixoMinimo(); break;
                    case 8: inventario.ExtratoPorProduto(); break;
                    case 9: inventario.SalvarTudo(); break;
                    case 0: break; // sair
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida! Tente novamente.");
                        Console.ResetColor();
                        break;
                }

                // -----------------------------
                // Aguarda tecla para voltar ao menu, exceto se sair
                // -----------------------------
                if (opcao != 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ResetColor();
                    Console.ReadKey();
                }

                Console.Clear();

            } while (opcao != 0); // repete até o usuário escolher sair

            // -----------------------------
            // Mensagem de saída
            // -----------------------------
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSaindo do sistema...");
            Console.ResetColor();

            // -----------------------------
            // Bloco “Desenvolvido por” destacado
            // -----------------------------
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n=====================================");
            Console.WriteLine(" Projeto acadêmico desenvolvido por: ");
            Console.WriteLine("=====================================");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("- Alexsander Neneve");
            Console.WriteLine("=====================================");
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para fechar...");
            Console.ReadKey();
        }
    }
}
