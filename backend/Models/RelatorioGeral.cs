namespace backend.Models;

public class RelatorioGeral
{
    private List<PessoaResumo> PessoasRe = new List<PessoaResumo>();
    private decimal TotalGeralReceitas;
    private decimal TotalGeralDespesas;
    private decimal SaldoGeralLiquido;

    public void AdicionarResumo(PessoaResumo pessoaRe)
    {
        PessoasRe.Add(pessoaRe);
    }

    public void RemoverResumo(PessoaResumo pessoaRe)
    {
        PessoasRe.Remove(pessoaRe);
    }

    public List<PessoaResumo> ObterResumos()
    {
        return new List<PessoaResumo>(PessoasRe); // devolve uma cópia
    }

    public decimal TotalGeralReceitasRG
    {
        get {return TotalGeralReceitas;}
        set {this.TotalGeralReceitas = value;}
    }

    public decimal TotalGeralDespesasRG
    {
        get {return TotalGeralDespesas;}
        set {this.TotalGeralDespesas = value;}
    }

    public decimal SaldoGeralLiquidoRG
    {
        get {return SaldoGeralLiquido;}
        set {this.SaldoGeralLiquido = value;}
    }
}

