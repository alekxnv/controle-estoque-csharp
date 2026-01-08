using EstoqueConsole.Modelo;

namespace EstoqueConsole.Servico
{
    // ===================================================================
    //  Classe: CsvArmazenamento
    // -------------------------------------------------------------------
    //   - Ler e salvar arquivos CSV (produtos e movimentos)
    //   - Escreve arquivos de forma segura usando .tmp + replace/move
    //   - Valida dados antes de carregar na memória
    // ===================================================================
    public class CsvArmazenamento
    {
        // Caminhos completos dos arquivos CSV dentro da pasta do projeto
        private readonly string produtosPath;
        private readonly string movimentosPath;

        // ---------------------------------------------------------------
        // Define caminhos absolutos e cria a pasta 'data'
        // ---------------------------------------------------------------
        public CsvArmazenamento()
        {
            // Base: diretório do EXE (bin\Debug\net8.0)
            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            // Sobem 4 níveis para chegar na pasta do projeto
            string projectPath = Path.GetFullPath(Path.Combine(exePath, @"..\..\..\.."));

            // Caminho completo até a pasta 'data' do projeto
            string dataPath = Path.Combine(projectPath, "data");

            // Cria a pasta 'data' se não existir
            Directory.CreateDirectory(dataPath);

            // Define caminhos completos dos CSV
            produtosPath = Path.Combine(dataPath, "produtos.csv");
            movimentosPath = Path.Combine(dataPath, "movimentos.csv");
        }

        // ===============================================================
        // MÉTODOS RELACIONADOS A PRODUTOS
        // ===============================================================

        // -----------------------------
        // Ler produtos do CSV
        // -----------------------------
        public List<Produto> CarregarProdutos()
        {
            var lista = new List<Produto>();

            // Se arquivo não existir, retorna lista vazia
            if (!File.Exists(produtosPath))
                return lista;

            // Lê todas as linhas do CSV
            foreach (var linha in File.ReadAllLines(produtosPath))
            {
                // Ignora cabeçalho
                if (linha.StartsWith("id;")) continue;

                var col = linha.Split(';');
                if (col.Length < 5) continue;

                // Valida conversão de inteiros, pula linha se inválido
                if (!int.TryParse(col[0], out int id)) continue;
                if (!int.TryParse(col[3], out int estoqueMinimo)) continue;
                if (!int.TryParse(col[4], out int saldo)) continue;

                // Adiciona produto à lista
                lista.Add(new Produto(
                    id,
                    col[1],
                    col[2],
                    estoqueMinimo,
                    saldo
                ));
            }

            return lista;
        }

        // -----------------------------
        // Salvar produtos no CSV
        // -----------------------------
        public void SalvarProdutos(List<Produto> produtos)
        {
            // Caminho temporário para escrita atômica
            var tmp = produtosPath + ".tmp";

            // Cria arquivo temporário e escreve dados
            using (var writer = new StreamWriter(tmp))
            {
                writer.WriteLine("id;nome;categoria;estoqueMinimo;saldo");

                foreach (var p in produtos)
                {
                    writer.WriteLine($"{p.Id};{p.Nome};{p.Categoria};{p.EstoqueMinimo};{p.Saldo}");
                }
            }

            // Substitui arquivo original se existir, senão move temporário
            if (File.Exists(produtosPath))
                File.Replace(tmp, produtosPath, null);
            else
                File.Move(tmp, produtosPath);
        }

        // ===============================================================
        // MÉTODOS RELACIONADOS A MOVIMENTOS
        // ===============================================================

        // -----------------------------
        // Ler movimentos do CSV
        // -----------------------------
        public List<Movimento> CarregarMovimentos()
        {
            var lista = new List<Movimento>();

            // Se arquivo não existir, retorna lista vazia
            if (!File.Exists(movimentosPath))
                return lista;

            foreach (var linha in File.ReadAllLines(movimentosPath))
            {
                // Ignora cabeçalho
                if (linha.StartsWith("id;")) continue;

                var col = linha.Split(';');
                if (col.Length < 6) continue;

                // Valida conversão de inteiros e data
                if (!int.TryParse(col[0], out int id)) continue;
                if (!int.TryParse(col[1], out int produtoId)) continue;
                if (!int.TryParse(col[3], out int quantidade)) continue;
                if (!DateTime.TryParse(col[4], out DateTime data)) continue;

                // Adiciona movimento à lista
                lista.Add(new Movimento(
                    id,
                    produtoId,
                    col[2],
                    quantidade,
                    data,
                    col[5]
                ));
            }

            return lista;
        }

        // -----------------------------
        // Salvar movimentos no CSV
        // -----------------------------
        public void SalvarMovimentos(List<Movimento> movimentos)
        {
            // Caminho temporário
            var tmp = movimentosPath + ".tmp";

            // Cria arquivo temporário e escreve dados
            using (var writer = new StreamWriter(tmp))
            {
                writer.WriteLine("id;produtoId;tipo;quantidade;data;observacao");

                foreach (var m in movimentos)
                {
                    writer.WriteLine($"{m.Id};{m.ProdutoId};{m.Tipo};{m.Quantidade};{m.Data};{m.Observacao}");
                }
            }

            // Substitui arquivo original se existir, senão move temporário
            if (File.Exists(movimentosPath))
                File.Replace(tmp, movimentosPath, null);
            else
                File.Move(tmp, movimentosPath);
        }
    }
}