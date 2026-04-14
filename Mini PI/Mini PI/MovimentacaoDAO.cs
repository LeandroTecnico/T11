using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_PI
{
    class MovimentacaoDAO
    {
        public void Registrar(Movimentacao m)
        {
            using (var conn = Conexao.conectar())
            {
                conn.Open();

                // Salva movimentação
                string sql = "INSERT INTO movimentacoes (produto_id, tipo, quantidade, data_mov) VALUES (@p,@t,@q,@d)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@p", m.ProdutoId);
                cmd.Parameters.AddWithValue("@t", m.Tipo);
                cmd.Parameters.AddWithValue("@q", m.Quantidade);
                cmd.Parameters.AddWithValue("@d", m.Data);

                cmd.ExecuteNonQuery();

                // Atualiza estoque
                string update = m.Tipo == "entrada"
                    ? "UPDATE produtos SET estoque = estoque + @q WHERE id=@id"
                    : "UPDATE produtos SET estoque = estoque - @q WHERE id=@id";

                MySqlCommand cmd2 = new MySqlCommand(update, conn);
                cmd2.Parameters.AddWithValue("@q", m.Quantidade);
                cmd2.Parameters.AddWithValue("@id", m.ProdutoId);

                cmd2.ExecuteNonQuery();
            }
        }
    }
}
