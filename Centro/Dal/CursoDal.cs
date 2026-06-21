using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
{
    public class CursoDal
    {
        public static bool Inserir(Curso e)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "INSERT INTO curso (nome, duracao, carga_horaria, modalidade) " +
                               "VALUES (@nome, @duracao, @carga_horaria, @modalidade);";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@duracao", e.Duracao);
            cmd.Parameters.AddWithValue("@carga_horaria", e.Carga_horaria);
            cmd.Parameters.AddWithValue("@modalidade", e.Modalidade);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static DataTable TodosCursos()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = "SELECT id_curso, nome, duracao, carga_horaria, modalidade FROM curso";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, conexao);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                conexao.Close();
            }
            return dt;
        }

        public static bool Eliminar(int id_curso)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM curso WHERE id_curso = @id_curso";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_curso", id_curso); 

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Actualizar(Curso e)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "UPDATE curso SET nome=@nome, " +
                               "duracao=@duracao, " +
                               "carga_horaria=@carga_horaria, " +
                               "modalidade=@modalidade " +
                               "WHERE id_curso=@id_curso;";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_curso", e.Id_curso);
            cmd.Parameters.AddWithValue("@nome", e.Nome);
            cmd.Parameters.AddWithValue("@duracao", e.Duracao);
            cmd.Parameters.AddWithValue("@carga_horaria", e.Carga_horaria);
            cmd.Parameters.AddWithValue("@modalidade", e.Modalidade);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}