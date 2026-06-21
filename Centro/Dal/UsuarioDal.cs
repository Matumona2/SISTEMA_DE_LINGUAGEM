using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
{
    public class UsuarioDal
    {
    
        public static Usuario Autenticar(string nome, string senha)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
                    SELECT id, nome, senha
                    FROM usuario
                    WHERE nome = @nome AND senha = @senha;";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@nome", nome);
                comando.Parameters.AddWithValue("@senha", senha);

                using var leitor = comando.ExecuteReader();

                if (leitor.Read())
                {
                    return new Usuario(
                        Convert.ToInt32(leitor["id"]),
                        leitor["nome"].ToString(),
                        leitor["senha"].ToString()
                    );
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao autenticar usuário: " + ex.Message);
                return null;
            }
            finally
            {
                conexao.Close();
            }
        }

        public static bool Inserir(Usuario usuario)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
                    INSERT INTO usuario (nome, senha)
                    VALUES (@nome, @senha);";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@nome", usuario.Nome);
                comando.Parameters.AddWithValue("@senha", usuario.Senha);

                return comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir usuário: " + ex.Message);
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }

        public static DataTable TodosUsuarios()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();
            try
            {
                string sql = "SELECT id AS ID, nome AS Nome FROM usuario;";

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
    }
}