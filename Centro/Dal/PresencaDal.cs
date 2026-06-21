using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
{
    public class PresencaDal
    {
        public static string Inserir(Presenca presenca)
        {
            string info = string.Empty;
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                INSERT INTO presenca (id_inscricao, id_modulo, data_sessao, presenca)
                VALUES (@id_inscricao, @id_modulo, @data_sessao, @presenca);";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@id_inscricao", presenca.Id_inscricao);
                comando.Parameters.AddWithValue("@id_modulo", presenca.Id_modulo);
                comando.Parameters.AddWithValue("@data_sessao", presenca.Data_sessao);
                comando.Parameters.AddWithValue("@presenca", presenca.Presente);

                comando.ExecuteNonQuery();

                info = "Presença Inserida!";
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

        public static DataTable TodasPresencas()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                SELECT 
                    pr.id_presenca,
                    pr.data_sessao,
                    pr.presenca AS presente,
                    pe.nome AS formando,
                    i.id_inscricao,
                    i.estado,
                    i.data_inscricao,
                    m.id_modulo,
                    m.nome AS modulo,
                    m.carga_horaria,
                    
                    c.nome AS curso
                FROM presenca pr
                INNER JOIN inscricao i
                    ON pr.id_inscricao = i.id_inscricao
                INNER JOIN formando f
                    ON i.id_formando = f.id_pessoa
                INNER JOIN pessoa pe
                    ON f.id_pessoa = pe.id_pessoa
                INNER JOIN modulo m
                    ON pr.id_modulo = m.id_modulo
                INNER JOIN curso c
                    ON m.id_curso = c.id_curso;";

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

        public static bool Actualizar(Presenca presenca)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = @"
            UPDATE presenca 
            SET data_sessao = @data_sessao, presenca = @presenca
            WHERE id_presenca = @id_presenca;";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@data_sessao", presenca.Data_sessao);
            cmd.Parameters.AddWithValue("@presenca", presenca.Presente);
            cmd.Parameters.AddWithValue("@id_presenca", presenca.Id_presenca);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Eliminar(int idPresenca)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM presenca WHERE id_presenca = @id_presenca";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_presenca", idPresenca);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}