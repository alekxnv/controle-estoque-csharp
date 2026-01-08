namespace EstoqueConsole.Modelo
{
    // ===============================================================
    //  Classe Produto
    // ---------------------------------------------------------------
    //  Representa um produto no estoque
    //   - Id: identificador único do produto
    //   - Nome: nome do produto
    //   - Categoria: categoria do produto
    //   - EstoqueMinimo: quantidade mínima do produto
    //   - Saldo: quantidade atual em estoque
    // ===============================================================
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Categoria { get; set; }
        public int EstoqueMinimo { get; set; }
        public int Saldo { get; set; }

        public Produto(int id, string nome, string categoria, int estoqueMinimo, int saldo)
        {
            Id = id;
            Nome = nome;
            Categoria = categoria;
            EstoqueMinimo = estoqueMinimo;
            Saldo = saldo;
        }
    }
}
