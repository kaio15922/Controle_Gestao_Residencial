namespace backend.Models;

public class PessoaResumo
{
    public PessoaResumo()
    {}

    private string? Nome;
    private decimal TotalReceitas;
    private decimal TotalDespesas;
    private decimal Saldo;

    public string NomePR
    {
        get {return Nome!;}
        set {this.Nome = value;}
    }

    public decimal TotalReceitasPR
    {
        get {return TotalReceitas;}
        set {this.TotalReceitas = value;}
    }

    public decimal TotalDespesasPR
    {
        get {return TotalDespesas;}
        set {this.TotalDespesas = value;}
    }

    public decimal SaldoPR
    {
        get {return Saldo;}
        set {this.Saldo = value;}
    }
}