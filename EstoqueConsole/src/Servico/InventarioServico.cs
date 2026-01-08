using EstoqueConsole.Modelo;

namespace EstoqueConsole.Servico
{
    // ===================================================================
    // Classe: InventarioServico
    // -------------------------------------------------------------------
    //  - CRUD de produtos
    //  - Movimentos de entrada e saída
    //  - Relatórios
    //  - Persistência via CsvArmazenamento
    // ===================================================================
    public class InventarioServico
    {
        private readonly CsvArmazenamento _armazenamento = new CsvArmazenamento();

        // Listas em memória
        public List<Produto> Produtos { get; private set; }
        public List<Movimento> Movimentos { get; private set; }

        public InventarioServico()
        {
            // Carrega dados ao iniciar o sistema
            Produtos = _armazenamento.CarregarProdutos();
            Movimentos = _armazenamento.CarregarMovimentos();
        }

        // ================== CRUD DE PRODUTOS ==================

        // Lista todos os produtos cadastrados, exibindo colunas alinhadas no console
        public void ListarProdutos()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n===============================================");
            Console.WriteLine("                LISTA DE PRODUTOS              ");
            Console.WriteLine("===============================================");
            Console.ResetColor();

            // Cabeçalho da tabela
            Console.WriteLine("\nID | Nome               | Categoria      | Mínimo | Saldo");
            Console.WriteLine("-----------------------------------------------------------");

            // Imprime cada produto com formatação de colunas
            foreach (var p in Produtos)
                Console.WriteLine($"{p.Id,-2} | {p.Nome,-18} | {p.Categoria,-14} | {p.EstoqueMinimo,-6} | {p.Saldo,-5}");
        }

        // Cadastra um novo produto, validando o nome obrigatório, gerando ID automático e adicionando à lista
        public void CadastrarProduto()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nNome: ");
            Console.ResetColor();
            var nome = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nome é obrigatório!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Categoria: ");
            Console.ResetColor();
            var categoria = Console.ReadLine() ?? "";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Estoque mínimo: ");
            Console.ResetColor();
            int minimo = int.TryParse(Console.ReadLine(), out var m) ? m : 0;

            // Gera novo ID automaticamente
            int novoId = Produtos.Count == 0 ? 1 : Produtos.Max(p => p.Id) + 1;

            var novoProduto = new Produto(novoId, nome, categoria, minimo, 0);
            Produtos.Add(novoProduto);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Produto cadastrado com sucesso!");
            Console.ResetColor();
        }

        // Edita um produto existente pelo ID
        public void EditarProduto()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Informe o ID do produto: ");
            Console.ResetColor();
            int id = int.TryParse(Console.ReadLine(), out var tempId) ? tempId : 0;
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Novo nome: ");
            Console.ResetColor();
            var nome = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nome)) produto.Nome = nome;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nova categoria: ");
            Console.ResetColor();
            var categoria = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(categoria)) produto.Categoria = categoria;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Novo estoque mínimo: ");
            Console.ResetColor();
            var entrada = Console.ReadLine();
            if (int.TryParse(entrada, out var minimo))
                produto.EstoqueMinimo = minimo;

            // Atualiza a lista com o produto editado
            Produtos = Produtos.Select(p => p.Id == id ? produto : p).ToList();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Produto atualizado!");
            Console.ResetColor();
        }

        // Remove um produto pelo ID se não tiver saldo em estoque
        public void RemoverProduto()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ID do produto a remover: ");
            Console.ResetColor();
            int id = int.TryParse(Console.ReadLine(), out var tempId) ? tempId : 0;
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                return;
            }

            if (produto.Saldo > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Não é possível remover um produto com saldo em estoque!");
                Console.ResetColor();
                return;
            }

            Produtos.RemoveAll(p => p.Id == id);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Produto removido com sucesso!");
            Console.ResetColor();
        }

        // ================== MOVIMENTOS ==================

        // Registra entrada de estoque: atualiza saldo e adiciona registro de movimento
        public void EntradaEstoque()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ID do produto: ");
            Console.ResetColor();
            int id = int.TryParse(Console.ReadLine(), out var tempId) ? tempId : 0;
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Quantidade de entrada: ");
            Console.ResetColor();
            int qtd = int.TryParse(Console.ReadLine(), out var tempQtd) ? tempQtd : 0;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Observação: ");
            Console.ResetColor();
            string obs = Console.ReadLine() ?? "";

            produto.Saldo += qtd;
            Produtos = Produtos.Select(p => p.Id == id ? produto : p).ToList();

            // Adiciona registro do movimento
            Movimentos.Add(new Movimento(Movimentos.Count + 1, id, "ENTRADA", qtd, DateTime.Now, obs));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Entrada registrada com sucesso!");
            Console.ResetColor();
        }

        // Registra saída de estoque: verifica saldo e adiciona registro de movimento
        public void SaidaEstoque()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ID do produto: ");
            Console.ResetColor();
            int id = int.TryParse(Console.ReadLine(), out var tempId) ? tempId : 0;
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Quantidade de saída: ");
            Console.ResetColor();
            int qtd = int.TryParse(Console.ReadLine(), out var tempQtd) ? tempQtd : 0;

            if (produto.Saldo < qtd)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Saldo insuficiente!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Observação: ");
            Console.ResetColor();
            string obs = Console.ReadLine() ?? "";

            produto.Saldo -= qtd;
            Produtos = Produtos.Select(p => p.Id == id ? produto : p).ToList();

            // Adiciona registro do movimento
            Movimentos.Add(new Movimento(Movimentos.Count + 1, id, "SAIDA", qtd, DateTime.Now, obs));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Saída registrada com sucesso!");
            Console.ResetColor();
        }

        // ================== RELATÓRIOS ==================

        // Exibe produtos com saldo abaixo do estoque mínimo
        public void RelatorioAbaixoMinimo()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n====== PRODUTOS ABAIXO DO ESTOQUE MÍNIMO ======");
            Console.ResetColor();

            Console.WriteLine("\nNome               | Saldo | Mínimo");
            Console.WriteLine("-------------------|-------|-------");

            var abaixo = Produtos.Where(p => p.Saldo < p.EstoqueMinimo);
            foreach (var p in abaixo)
                Console.WriteLine($"{p.Nome,-18} | {p.Saldo,-5} | {p.EstoqueMinimo,-5}");
        }

        // Mostra o extrato de movimentos de um produto por ID
        public void ExtratoPorProduto()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ID do produto: ");
            Console.ResetColor();
            int id = int.TryParse(Console.ReadLine(), out var tempId) ? tempId : 0;
            var produto = Produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Produto não encontrado!");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n=============== EXTRATO DE {produto.Nome} ===============");
            Console.ResetColor();

            Console.WriteLine("\nData e Hora          | Tipo    | Quantidade | Observação");
            Console.WriteLine("---------------------|---------|------------|-----------");

            var extrato = Movimentos.Where(m => m.ProdutoId == id);
            foreach (var m in extrato)
                Console.WriteLine($"{m.Data,-20} | {m.Tipo,-7} | {m.Quantidade,-10} | {m.Observacao}");
        }

        // ================== PERSISTÊNCIA ==================

        // Salva todas as listas (produtos e movimentos) no CSV usando a classe de armazenamento
        public void SalvarTudo()
        {
            _armazenamento.SalvarProdutos(Produtos);
            _armazenamento.SalvarMovimentos(Movimentos);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Dados salvos com sucesso!");
            Console.ResetColor();
        }
    }
}