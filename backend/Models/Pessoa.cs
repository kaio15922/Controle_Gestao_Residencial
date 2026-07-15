namespace backend.Models;

// Modelo para tabela Pessoas
public class Pessoa
{
    public Pessoa()
    {}

    public int Id {get; set;} // PR - chave primaria
    public string Nome {get; set;} = string.Empty;
    public int Idade {get; set;}

}

