namespace backend.Models;

// Modelo para tabela Pessoas
public class Pessoa
{
    public Pessoa()
    {}

    private int Id; // PR - chave primaria
    private string? Nome;
    private int Idade;

    public int IdP
    {
        get {return Id;}
        set {this.Id = value;}
    }

    public string NomeP
    {
        get {return Nome!;}
        set {this.Nome = value;}
    }

    public int IdadeP
    {
        get {return Idade;}
        set {this.Idade = value;}
    }
}

