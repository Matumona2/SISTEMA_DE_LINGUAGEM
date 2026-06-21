
using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
    {
        public class InscricaoDal
        {
            public static string Inserir(Inscricao inscricao)
            {
                string info = string.Empty;
                using var conexao = ConexaoMySQL.ObterConexao();
                conexao.Open();

                try
                {
                    string sql = @"
                    INSERT INTO inscricao (id_formando, id_curso, estado, data_inscricao)
                    VALUES (@id_formando, @id_curso, @estado, @data_inscricao);";

                    using var comando = new MySqlCommand(sql, conexao);
                    comando.Parameters.AddWithValue("@id_formando", inscricao.Id_formando);
                    comando.Parameters.AddWithValue("@id_curso", inscricao.Id_curso);
                    comando.Parameters.AddWithValue("@estado", inscricao.Estado);
                    comando.Parameters.AddWithValue("@data_inscricao", inscricao.Data_inscricao);

                    comando.ExecuteNonQuery();

                    info = "Inscrição Inserida!";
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

            public static DataTable TodasInscricoes()
            {
                DataTable dt = new DataTable();

                using var conexao = ConexaoMySQL.ObterConexao();
                conexao.Open();

                try
                {
                    string sql = @"
                    SELECT i.id_inscricao AS ID,
                           pe.nome AS Formando, pe.email,
                           i.estado AS Estado, i.data_inscricao AS DataInscricao,
                           f.documento,
                           c.nome AS Curso, c.duracao, c.modalidade
                    FROM inscricao i
                    INNER JOIN formando f ON i.id_formando = f.id_pessoa
                    INNER JOIN pessoa pe ON f.id_pessoa = pe.id_pessoa
                    INNER JOIN curso c ON i.id_curso = c.id_curso;";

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

            public static bool Actualizar(Inscricao inscricao)
            {
                using var con = ConexaoMySQL.ObterConexao();
                con.Open();

                const string sql = @"
                UPDATE inscricao 
                SET estado = @estado, data_inscricao = @data_inscricao
                WHERE id_inscricao = @id_inscricao;";

                using var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@estado", inscricao.Estado);
                cmd.Parameters.AddWithValue("@data_inscricao", inscricao.Data_inscricao);
                cmd.Parameters.AddWithValue("@id_inscricao", inscricao.Id_inscricao);

                int linhasAfectadas = cmd.ExecuteNonQuery();
                return linhasAfectadas > 0;
            }

            public static bool Eliminar(int idInscricao)
            {
                using var con = ConexaoMySQL.ObterConexao();
                con.Open();

                const string sql = "DELETE FROM inscricao WHERE id_inscricao = @id_inscricao";

                using var cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id_inscricao", idInscricao);

                int linhasAfectadas = cmd.ExecuteNonQuery();
                return linhasAfectadas > 0;
            }
        }
    }


