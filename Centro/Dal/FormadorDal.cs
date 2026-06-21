using Centro.Dal;
using Centro.Modelo;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Centro.Dal
{
   public class FormadorDal
    {
        public static string Inserir(Formador formador)
        {
            string info = string.Empty;
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            using var transacao = conexao.BeginTransaction();

            try
            {
                string sqlPessoa = @"
                INSERT INTO pessoa (nome, email)
                VALUES (@nome, @email);
                SELECT LAST_INSERT_ID();";

                using var comandoPessoa = new MySqlCommand(sqlPessoa, conexao, transacao);
                comandoPessoa.Parameters.AddWithValue("@nome", formador.Nome);
                comandoPessoa.Parameters.AddWithValue("@email", formador.Email);

                int id_pessoa = Convert.ToInt32(comandoPessoa.ExecuteScalar());

                string sqlformador = @"
                INSERT INTO formador (id_pessoa, habilitacao, area_competencia)
                VALUES (@id_pessoa, @habilitacao, @area_competencia);";

                using var comandoFormador = new MySqlCommand(sqlformador, conexao, transacao);
                comandoFormador.Parameters.AddWithValue("@id_pessoa", id_pessoa);
                comandoFormador.Parameters.AddWithValue("@habilitacao", formador.Habilitacao);
                comandoFormador.Parameters.AddWithValue("@area_competencia",formador.Area_competencia);

                comandoFormador.ExecuteNonQuery();

                transacao.Commit();

                info = "Formador Inserido!";
            }
            catch
            {
                transacao.Rollback();
                info = "Ocorreu um Erro!";
            }

            return info;
        }

        public static DataTable TodosFormadores()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
            SELECT fo.id_formador, fo.id_pessoa, p.nome, p.email, fo.habilitacao, fo.area_competencia 
            FROM Formador fo INNER JOIN pessoa p ON fo.id_pessoa = p.id_pessoa;";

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
        public static bool Actualizar(Formador formador)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            using var transacao = conexao.BeginTransaction();

            try
            {
                string sqlPessoa = @"
            UPDATE pessoa SET nome = @nome, email = @email
            WHERE id_pessoa = @id_pessoa;";

                using var comandoPessoa = new MySqlCommand(sqlPessoa, conexao, transacao);
                comandoPessoa.Parameters.AddWithValue("@nome", formador.Nome);
                comandoPessoa.Parameters.AddWithValue("@email", formador.Email);
                comandoPessoa.Parameters.AddWithValue("@id_pessoa", formador.Id_pessoa);

                int linhasPessoa = comandoPessoa.ExecuteNonQuery(); // 👈 Guarda o resultado

                string sqlFormador = @"
            UPDATE formador SET habilitacao = @habilitacao, area_competencia = @area_competencia
            WHERE id_formador = @id_formador;";

                using var comandoFormador = new MySqlCommand(sqlFormador, conexao, transacao);
                comandoFormador.Parameters.AddWithValue("@habilitacao", formador.Habilitacao);
                comandoFormador.Parameters.AddWithValue("@area_competencia", formador.Area_competencia);
                comandoFormador.Parameters.AddWithValue("@id_formador", formador.Id_formador);

                int linhasFormador = comandoFormador.ExecuteNonQuery(); // 👈 Guarda o resultado

                transacao.Commit();

                return linhasPessoa > 0 || linhasFormador > 0;
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                MessageBox.Show("Erro ao actualizar: " + ex.Message); // 👈 Mostra o erro real, se houver
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }
        public static bool Eliminar(int idFormador, int idPessoa)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            using var transacao = conexao.BeginTransaction();

            try
            {
                // Primeiro elimina o registo de formador
                string sqlFormador = "DELETE FROM formador WHERE id_formador = @id_formador";
                using (var comandoFormador = new MySqlCommand(sqlFormador, conexao, transacao))
                {
                    comandoFormador.Parameters.AddWithValue("@id_formador", idFormador);
                    comandoFormador.ExecuteNonQuery();
                }

                // Depois elimina o registo de pessoa relacionado
                string sqlPessoa = "DELETE FROM pessoa WHERE id_pessoa = @id_pessoa";
                using (var comandoPessoa = new MySqlCommand(sqlPessoa, conexao, transacao))
                {
                    comandoPessoa.Parameters.AddWithValue("@id_pessoa", idPessoa);
                    comandoPessoa.ExecuteNonQuery();
                }

                transacao.Commit();
                return true;
            }
            catch
            {
                transacao.Rollback();
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }
    }
    }

