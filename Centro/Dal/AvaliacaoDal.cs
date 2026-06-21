using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
{
    public class AvaliacaoDal
    {
        public static string Inserir(Avaliacao avaliacao)
        {
            string info = string.Empty;
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                    INSERT INTO avaliacao (id_inscricao, id_modulo, nota, data_avaliacao)
                    VALUES (@id_inscricao, @id_modulo, @nota, @data_avaliacao);";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@id_inscricao", avaliacao.Id_inscricao);
                comando.Parameters.AddWithValue("@id_modulo", avaliacao.Id_modulo);
                comando.Parameters.AddWithValue("@nota", avaliacao.Nota);
                comando.Parameters.AddWithValue("@data_avaliacao", avaliacao.Data_avaliacao);

                comando.ExecuteNonQuery();

                info = "Avaliação Inserida!";
            }
            catch (Exception ex)
            {
                info = "Ocorreu um Erro!" + "\n" + ex.Message;
            }
            finally
            {
                conexao.Close();
            }

            return info;
        }

        public static DataTable TodasAvaliacoes()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                    SELECT a.id_avaliacao AS ID, a.nota AS Nota, a.data_avaliacao AS DataAvaliacao,
                           i.id_inscricao AS IdInscricao, i.estado AS EstadoInscricao, i.data_inscricao AS DataInscricao,
                           m.nome AS Modulo, m.carga_horaria AS CargaHoraria
                    FROM avaliacao a
                    INNER JOIN inscricao i ON a.id_inscricao = i.id_inscricao
                    INNER JOIN modulo m ON a.id_modulo = m.id_modulo;";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conexao);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Deu Um erro!" + ex.Message);
            }
            finally
            {
                conexao.Close();
            }

            return dt;
        }

        public static bool Actualizar(Avaliacao avaliacao)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = @"
                UPDATE avaliacao 
                SET nota = @nota, data_avaliacao = @data_avaliacao
                WHERE id_avaliacao = @id_avaliacao;";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nota", avaliacao.Nota);
            cmd.Parameters.AddWithValue("@data_avaliacao", avaliacao.Data_avaliacao);
            cmd.Parameters.AddWithValue("@id_avaliacao", avaliacao.Id_avaliacao);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Eliminar(int idAvaliacao)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM avaliacao WHERE id_avaliacao = @id_avaliacao";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_avaliacao", idAvaliacao);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}