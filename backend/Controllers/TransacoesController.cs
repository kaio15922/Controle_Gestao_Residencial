using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using backend.Models;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/transacoes")]

    public class TransacoesController : Controller
    {
        // Criar a transacao e jogar no banco
        [HttpPost]
        public IActionResult CriarTransacao(Transacao transacao)
        {
            // Cria a conexao com o banco
            string string_conexao = "Data source=banco.db";

            using var conexao = new SqliteConnection(string_conexao);

            conexao.Open();

            // Buscar a pessoa no banco
            var comando_checar = conexao.CreateCommand();

            comando_checar.CommandText = 
            @"
            SELECT Idade FROM Pessoas WHERE Id = @pessoaid
            ";

            comando_checar.Parameters.AddWithValue("@pessoaid", transacao.PessoaIdT);

            var resultado_checagem = comando_checar.ExecuteScalar();

            // Se não existe, então fecha a conexão e encerra
            if(resultado_checagem == null)
            {
                conexao.Close();
                return NotFound("Pessoa não encontrada. Transação cancelada");
            }

            // Aqui é de certo que existe, então verifica se é receita
            int idade_pessoa = Convert.ToInt32(resultado_checagem);

            /* 
            Se é menor de idade e tem tipo de transação Receita
            Então fecha a conexão e encerra
            */
            if(idade_pessoa < 18 && transacao.TipoT == "Receita")
            {
                conexao.Close();
                return NotFound("Menores de 18 anos só podem cadastrar despesas.");
            }

            var comando_inserir = conexao.CreateCommand();

            comando_inserir.CommandText =
            @"
            INSERT INTO Transacoes (Descricao, Valor, Tipo, PessoaId) VALUES (@descricao, @valor, @tipo, @pessoaid)
            ";

            comando_inserir.Parameters.AddWithValue("@descricao", transacao.DescricaoT);
            comando_inserir.Parameters.AddWithValue("@valor", transacao.ValorT);
            comando_inserir.Parameters.AddWithValue("@tipo", transacao.TipoT);
            comando_inserir.Parameters.AddWithValue("@pessoaid", transacao.PessoaIdT);

            comando_inserir.ExecuteNonQuery();

            conexao.Close();

            return Ok("Transição criada");
        }

        // Listar transações
        [HttpGet]
        public IActionResult BuscarTranscacoes()
        {
            // Lista para guardar as transações
            List<Transacao> transacoes = new List<Transacao>();

            string conexao_string = "Data source=banco.db";

            using var conexao = new SqliteConnection(conexao_string);

            conexao.Open();

            var comando = conexao.CreateCommand();

            comando.CommandText =
            @"
            SELECT Id, Descricao, Valor, Tipo, PessoaId FROM Transacoes
            ";

            using var ler = comando.ExecuteReader();

            // Ler todos os campos
            while(ler.Read())
            {
                Transacao transacao = new Transacao();

                transacao.IdT = Convert.ToInt32(ler["Id"]);
                transacao.DescricaoT = Convert.ToString(ler["Descricao"])!;
                transacao.ValorT = Convert.ToDecimal(ler["Valor"]);
                transacao.TipoT = Convert.ToString(ler["Tipo"])!;
                transacao.PessoaIdT = Convert.ToInt32(ler["PessoaId"]);

                transacoes.Add(transacao);
            }

            conexao.Close();

            return Ok(transacoes);
        }
    }
}