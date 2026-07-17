using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/totais")]

    public class TotaisController : Controller
    {
        [HttpGet]
        public IActionResult BuscarTotais()
        {
            // Cria obejeto relatorio e incializa variáveis
            RelatorioGeral relatorio = new RelatorioGeral();

            relatorio.TotalGeralReceitasRG = 0;
            relatorio.TotalGeralDespesasRG = 0;
            relatorio.SaldoGeralLiquidoRG = 0;

            // Abre a conexão com o banco
            var string_conexao = "Data source=banco.db";

            using var conexao = new SqliteConnection(string_conexao);

            conexao.Open();

            var comando = conexao.CreateCommand();

            comando.CommandText = 
            @"
            SELECT Id, Nome FROM Pessoas
            ";

            using var ler = comando.ExecuteReader();

            // Cria uma lista com o id e o nome de pessoas
            List<Pessoa> pessoas = new List<Pessoa>();
            while(ler.Read())
            {
                Pessoa pessoa = new Pessoa
                {
                    IdP = Convert.ToInt32(ler["Id"]),
                    NomeP = Convert.ToString(ler["Nome"])!
                };

                pessoas.Add(pessoa);
            }
            ler.Close();

            // Cálculo de receita e despesa para cada pessoa
            foreach(Pessoa pessoa1 in pessoas)
            {
                decimal soma_receita = 0;
                decimal soma_despesa = 0;

                comando.CommandText = 
                @"
                SELECT Valor, Tipo FROM Transacoes WHERE PessoaId = @id
                ";

                comando.Parameters.Clear();
                comando.Parameters.AddWithValue("@id", pessoa1.IdP);

                using var lerTransacoes = comando.ExecuteReader();
                // Verifica se é receita ou despesa
                while(lerTransacoes.Read())
                {
                    if(Convert.ToString(lerTransacoes["Tipo"]) == "Receita")
                    {
                        soma_receita += Convert.ToDecimal(lerTransacoes["Valor"]);
                    }
                    else
                    {
                        soma_despesa += Convert.ToDecimal(lerTransacoes["Valor"]);
                    }
                }
                lerTransacoes.Close();

                // Cria objeto resumo pra organizar e por no relatorio
                PessoaResumo resumo = new PessoaResumo();

                resumo.NomePR = pessoa1.NomeP;
                resumo.TotalReceitasPR = soma_receita;
                resumo.TotalDespesasPR = soma_despesa;
                resumo.SaldoPR = soma_receita - soma_despesa;

                relatorio.AdicionarResumo(resumo);
                relatorio.TotalGeralReceitasRG += soma_receita;
                relatorio.TotalGeralDespesasRG += soma_despesa;
            }

            conexao.Close();

            // Total líquido
            relatorio.SaldoGeralLiquidoRG = relatorio.TotalGeralReceitasRG - relatorio.TotalGeralDespesasRG;

            return Ok(relatorio);
        }
    }
}