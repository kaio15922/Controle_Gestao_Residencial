namespace backend.Models;

// Modelo para tabela Transacoes
public class Transacao
{
    public Transacao()
    {}

    public int Id {get; set;}
    public string Descricao {get; set;} = string.Empty; // Com o que gastou
    public decimal Valor {get; set;}
    public string Tipo {get; set;} = string.Empty; // Lucro ou despesa
    public int PessoaId {get; set;} // FK - chave estrangeira
}