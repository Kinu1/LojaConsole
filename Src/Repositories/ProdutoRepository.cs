using System.Data;
using Microsoft.Data.SqlClient;
using LojaConsole.Src.Models;

namespace LojaConsole.Src.Repositories
{
    public class ProdutoRepository
    {
        private readonly string _connectionString;

        public ProdutoRepository()
        {
            _connectionString = @"Server=localhost\sqlexpress;Database=LojaDb;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public List<Produto> Listar()
        {
            List<Produto> produtos = new List<Produto>();

            using SqlConnection conexao = new SqlConnection(_connectionString);

            using SqlCommand comando = new SqlCommand("Produto_Listar", conexao);
            comando.CommandType = CommandType.StoredProcedure;

            conexao.Open();

            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Produto produto = new Produto
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString()!,
                    Preco = Convert.ToDecimal(reader["Preco"]),
                    Estoque = Convert.ToInt32(reader["Estoque"])
                };

                produtos.Add(produto);
            }

            return produtos;
        }

        public Produto? BuscarPorId(int id)
        {
            using SqlConnection conexao = new SqlConnection(_connectionString);

            using SqlCommand comando = new SqlCommand("Produto_BuscarPorId", conexao);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();

            using SqlDataReader reader = comando.ExecuteReader();

            if (reader.Read())
            {
                return new Produto
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString()!,
                    Preco = Convert.ToDecimal(reader["Preco"]),
                    Estoque = Convert.ToInt32(reader["Estoque"])
                };
            }

            return null;
        }

        public void Inserir(Produto produto)
        {
            using SqlConnection conexao = new SqlConnection(_connectionString);

            using SqlCommand comando = new SqlCommand("Produto_Inserir", conexao);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@Nome", produto.Nome);
            comando.Parameters.AddWithValue("@Preco", produto.Preco);
            comando.Parameters.AddWithValue("@Estoque", produto.Estoque);

            conexao.Open();

            comando.ExecuteNonQuery();
        }

        public void Editar(Produto produto)
        {
            using SqlConnection conexao = new SqlConnection(_connectionString);

            using SqlCommand comando = new SqlCommand("Produto_Editar", conexao);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@Id", produto.Id);
            comando.Parameters.AddWithValue("@Nome", produto.Nome);
            comando.Parameters.AddWithValue("@Preco", produto.Preco);
            comando.Parameters.AddWithValue("@Estoque", produto.Estoque);

            conexao.Open();

            comando.ExecuteNonQuery();
        }

        public void Remover(int id)
        {
            using SqlConnection conexao = new SqlConnection(_connectionString);

            using SqlCommand comando = new SqlCommand("Produto_Remover", conexao);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@Id", id);

            conexao.Open();

            comando.ExecuteNonQuery();
        }
    }
}