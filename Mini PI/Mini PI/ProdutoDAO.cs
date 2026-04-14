using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_PI
{
     class ProdutoDAO
    {
        public void Inserir(Produto p)
        {
            using (var conn = Conexao.conectar())
            {
                conn.Open();
                string sql = "INSERT INTO produtos (nome, tipo, estoque, preco) VALUES (@n,@t,@e,@p)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@n", p.Nome);
                cmd.Parameters.AddWithValue("@t", p.Tipo);
                cmd.Parameters.AddWithValue("@e", p.Estoque);
                cmd.Parameters.AddWithValue("@p", p.Preco);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Produto> Listar()
        {
            List<Produto> lista = new List<Produto>();

            using (var conn = Conexao.conectar())
            {
                conn.Open();
                string sql = "SELECT * FROM produtos";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Produto
                    {
                        Id = dr.GetInt32("id"),
                        Nome = dr.GetString("nome"),
                        Tipo = dr.GetString("tipo"),
                        Estoque = dr.GetInt32("estoque"),
                        Preco = dr.GetDecimal("preco")
                    });
                }
            }
            return lista;
        }

        public void Atualizar(Produto p)
        {
            using (var conn = Conexao.conectar())
            {
                conn.Open();
                string sql = "UPDATE produtos SET nome=@n,tipo=@t,estoque=@e,preco=@p WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.Parameters.AddWithValue("@n", p.Nome);
                cmd.Parameters.AddWithValue("@t", p.Tipo);
                cmd.Parameters.AddWithValue("@e", p.Estoque);
                cmd.Parameters.AddWithValue("@p", p.Preco);

                cmd.ExecuteNonQuery();
            }
        }

        public void Deletar(int id)
        {
            using (var conn = Conexao.conectar())
            {
                conn.Open();
                string sql = "DELETE FROM produtos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
