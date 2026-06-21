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
    public class ModuloDal
    {
        public static bool Inserir(Modulo modulo)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
            INSERT INTO modulo (id_curso, nome, carga_horaria) 
            VALUES (@id_curso, @nome, @carga_horaria);";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@id_curso", modulo.Id_curso);
                comando.Parameters.AddWithValue("@nome", modulo.Nome);
                comando.Parameters.AddWithValue("@carga_horaria", modulo.Carga_horaria);

                return comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir módulo: " + ex.Message);
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }
        public static DataTable TodosModulos()
        {
            DataTable dt = new DataTable();

            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();

            try
            {
                string sql = @"
                     SELECT m.id_modulo AS ID, m.nome AS Modulo, m.carga_horaria AS CargaModulo,
                           cu.nome AS Curso, cu.duracao, cu.carga_horaria AS CargaCurso, cu.modalidade
                    FROM modulo m
                    INNER JOIN curso cu ON m.id_curso = cu.id_curso;";
                                                                                     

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

        public static bool Eliminar(int id_modulo)
        {
            using var con = ConexaoMySQL.ObterConexao();
            con.Open();

            const string sql = "DELETE FROM modulo WHERE id_modulo = @id_modulo";

            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id_modulo", id_modulo);

            int linhasAfectadas = cmd.ExecuteNonQuery();
            return linhasAfectadas > 0;
        }

        public static bool Actualizar(Modulo modulo)
        {
            using var conexao = ConexaoMySQL.ObterConexao();
            conexao.Open();
            try
            {
                string sql = @"
            UPDATE modulo 
            SET nome = @nome, carga_horaria = @carga_horaria 
            WHERE id_modulo = @id_modulo;";

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@nome", modulo.Nome);
                comando.Parameters.AddWithValue("@carga_horaria", modulo.Carga_horaria);
                comando.Parameters.AddWithValue("@id_modulo", modulo.Id_modulo);

                return comando.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao actualizar módulo: " + ex.Message);
                return false;
            }
            finally
            {
                conexao.Close();
            }
        }
    }
}
  
