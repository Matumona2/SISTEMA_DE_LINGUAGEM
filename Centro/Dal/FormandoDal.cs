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
    public class FormandoDal
    {
        public static string Inserir(Formando formando)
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
                comandoPessoa.Parameters.AddWithValue("@nome", formando.Nome);
                comandoPessoa.Parameters.AddWithValue("@email", formando.Email);

                int id_pessoa = Convert.ToInt32(comandoPessoa.ExecuteScalar());

                string sqlFormando = @"
            INSERT INTO formando (id_pessoa, documento)
            VALUES (@id_pessoa, @documento);";

                using var comandoFormando = new MySqlCommand(sqlFormando, conexao, transacao);
                comandoFormando.Parameters.AddWithValue("@id_pessoa", id_pessoa);
                comandoFormando.Parameters.AddWithValue("@documento", formando.Documento);

                comandoFormando.ExecuteNonQuery();

                transacao.Commit();

                info = "Formando Inserido!";
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                info = "Erro: " + ex.Message; 
            }

            return info;
        }
        public static DataTable TodosFormandos()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
            SELECT fo.id_formando, fo.id_pessoa, p.nome, p.email, fo.documento
            FROM Formando fo INNER JOIN pessoa p ON fo.id_pessoa = p.id_pessoa;";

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

        public static bool Eliminar(int idFormando, int idPessoa)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            using var transacao = conexao.BeginTransaction();

            try
            {
                string sqlFormando = "DELETE FROM formando WHERE id_formando = @id_formando";
                using (var comandoFormando = new MySqlCommand(sqlFormando, conexao, transacao))
                {
                    comandoFormando.Parameters.AddWithValue("@id_formando", idFormando);
                    comandoFormando.ExecuteNonQuery();
                }

                string sqlPessoa = "DELETE FROM pessoa WHERE id_pessoa = @id_pessoa";
                using (var comandoPessoa = new MySqlCommand(sqlPessoa, conexao, transacao))
                {
                    comandoPessoa.Parameters.AddWithValue("@id_pessoa", idPessoa);
                    comandoPessoa.ExecuteNonQuery();
                }

                transacao.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transacao.Rollback();
                MessageBox.Show("Erro ao eliminar: " + ex.Message);
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }
    }
}
