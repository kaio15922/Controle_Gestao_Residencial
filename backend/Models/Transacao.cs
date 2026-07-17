namespace backend.Models;

// Modelo para tabela Transacoes
public class Transacao
{
    public Transacao()
    {}

    private int Id;
    private string? Descricao; // Com o que gastou
    private decimal Valor;
    private string? Tipo; // Lucro ou despesa
    private int PessoaId; // FK - chave estrangeira

    public int IdT
    {
        get {return Id;}
        set {this.Id = value;}
    }

    public string DescricaoT
    {
        get {return Descricao!;}
        set {this.Descricao = value;}
    }

    public decimal ValorT
    {
        get {return Valor;}
        set {this.Valor = value;}
    }

    public string TipoT
    {
        get {return Tipo!;}
        set {this.Tipo = value;}
    }

    public int PessoaIdT
    {
        get {return PessoaId;}
        set {this.PessoaId = value;}
    }
}