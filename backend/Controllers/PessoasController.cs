using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Mvc;
using backend.Models;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/pessoas")]

    public class PessoasController : Controller
    {
        // Listar todo mundo pra aparecer no front
        [HttpGet]
        public IActionResult BuscarUsuario()
        {
            // Lista para guardar as pessoas
            List<Pessoa> pessoas = new List<Pessoa>();

            // Cria a conexao com o banco
            var string_conexao = "Data source=banco.db";

            using var conexao = new SqliteConnection(string_conexao);

            conexao.Open();

            var comando = conexao.CreateCommand();

            // Pega do banco pra mandar pro front
            comando.CommandText = 
            @"
            SELECT Id, Nome, Idade FROM Pessoas
            ";

            using var ler = comando.ExecuteReader();

            // Ler todos os canpos
            while(ler.Read())
            {
                Pessoa pessoa = new Pessoa();

                pessoa.IdP = Convert.ToInt32(ler["Id"]);
                pessoa.NomeP = Convert.ToString(ler["Nome"])!;
                pessoa.IdadeP = Convert.ToInt32(ler["Idade"]);

                pessoas.Add(pessoa);
            }

            conexao.Close();

            return Ok(pessoas);
        }

        // Jogar uma pessoa novo no banco
        [HttpPost]
        public IActionResult CadastrarUsuario(Pessoa novaPessoa)
        {
            // Cria a conexao com o banco
            var string_conexao = "Data source=banco.db";

            using var conexao = new SqliteConnection(string_conexao);

            conexao.Open();

            var comando = conexao.CreateCommand();

            // Jogar uma pessoa no banco de dados
            comando.CommandText = 
            @"
            INSERT INTO Pessoas (Nome, idade) VALUES (@nome, @idade)
            ";

            // Evitar Injection
            comando.Parameters.AddWithValue("@nome", novaPessoa.NomeP);
            comando.Parameters.AddWithValue("@idade", novaPessoa.IdadeP);

            comando.ExecuteNonQuery();

            conexao.Close();

            return Ok("Pessoa cadastrada");
        }
        
        // Deletar uma pessoa do banco
        [HttpDelete("{idPessoa}")]
        public IActionResult DeletarUsuario(int idPessoa)
        {
            // Cria a conexao com o banco
            var string_conexao = "Data source=banco.db";

            using var conexao = new SqliteConnection(string_conexao);

            conexao.Open();

            var comando = conexao.CreateCommand();

            comando.CommandText = 
            @"
            DELETE FROM Pessoas
            WHERE Id = @id
            ";

            comando.Parameters.AddWithValue("@id", idPessoa);

            comando.ExecuteNonQuery();

            conexao.Close();
            
            return Ok("Pessoa deletada");
        }
    }
}