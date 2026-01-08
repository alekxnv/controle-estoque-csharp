namespace EstoqueConsole.Modelo
{
    // ===============================================================
    //  Classe Movimento
    // ---------------------------------------------------------------
    //  Movimentação de estoque (ENTRADA ou SAÍDA)
    //   - Id: identificador do movimento
    //   - ProdutoId: id do produto relacionado
    //   - Tipo: ENTRADA ou SAÍDA
    //   - Quantidade: quantidade movimentada
    //   - Data: data e hora do movimento
    //   - Observacao: anotação do movimento
    // ===============================================================
    public class Movimento
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string Tipo { get; set; }
        public int Quantidade { get; set; }
        public DateTime Data { get; set; }
        public string Observacao { get; set; }

        public Movimento(int id, int produtoId, string tipo, int quantidade, DateTime data, string observacao)
        {
            Id = id;
            ProdutoId = produtoId;
            Tipo = tipo;
            Quantidade = quantidade;
            Data = data;
            Observacao = observacao;
        }
    }
}
