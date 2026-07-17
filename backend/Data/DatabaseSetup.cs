using Microsoft.Data.Sqlite;

namespace backend.Data;

public class DatabaseSetup
{
    public DatabaseSetup()
    {}

    public void InicializarBancoDeDados()
    {
        // Cria e abre a conexão
        string string_conexao = "Data source=banco.db";

        using var conexao = new SqliteConnection(string_conexao);

        conexao.Open();

        // Gerenciar os comandos
        var comando = conexao.CreateCommand();

        // Criando primeira tabela e executa
        comando.CommandText =
        @"
        CREATE TABLE IF NOT EXISTS Pessoas
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nome TEXT NOT NULL,
            Idade INTEGER NOT NULL
        )";

        comando.ExecuteNonQuery();

        // Criando segunda tabela e executa
        comando.CommandText =
        @"
        CREATE TABLE IF NOT EXISTS Transacoes
        (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Descricao TEXT,
            Valor REAL,
            Tipo TEXT,
            PessoaId INTEGER,
            FOREIGN KEY(PessoaId) REFERENCES Pessoas(Id) ON DELETE CASCADE
        )";

        comando.ExecuteNonQuery();

        // Fecha conexão
        conexao.Close();
    }
}