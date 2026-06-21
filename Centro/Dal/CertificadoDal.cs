using Centro.Modelo;
using MySqlConnector;
using System;
using System.Data;
using System.Windows.Forms;

namespace Centro.Dal
{
    public class CertificadoDal
    {
        public static string Inserir(Certificado certificado)
        {
            string info = string.Empty;
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                INSERT INTO certificado (id_inscricao, codigo, data_emissao)
                VALUES (@id_inscricao, @codigo, @data_emissao);";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@id_inscricao", certificado.Id_inscricao);
                comando.Parameters.AddWithValue("@codigo", certificado.Codigo);
                comando.Parameters.AddWithValue("@data_emissao", certificado.Data_emissao);

                comando.ExecuteNonQuery();

                info = "Certificado Inserido!";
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

        public static DataTable TodosCertificados()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                SELECT
                    c.id_certificado,
                    c.codigo,
                    c.data_emissao,

                    i.id_inscricao,
                    p.nome AS formando,
                    cu.nome AS curso,

                    i.estado,
                    i.data_inscricao

                FROM certificado c
                INNER JOIN inscricao i
                    ON c.id_inscricao = i.id_inscricao
                INNER JOIN formando f
                    ON i.id_formando = f.id_pessoa
                INNER JOIN pessoa p
                    ON f.id_pessoa = p.id_pessoa
                INNER JOIN curso cu
                    ON i.id_curso = cu.id_curso;";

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

        public static bool Actualizar(Certificado certificado)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = @"
            UPDATE certificado 
            SET codigo = @codigo, data_emissao = @data_emissao
            WHERE id_certificado = @id_certificado;";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@codigo", certificado.Codigo);
            cmd.Parameters.AddWithValue("@data_emissao", certificado.Data_emissao);
            cmd.Parameters.AddWithValue("@id_certificado", certificado.Id_certificado);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Eliminar(int idCertificado)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM certificado WHERE id_certificado = @id_certificado";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_certificado", idCertificado);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }
    }
}