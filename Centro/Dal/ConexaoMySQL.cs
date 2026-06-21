using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;


namespace Centro.Dal
{
    public class ConexaoMySQL
    {
        private const string StringLigacao = "Server=localhost;" + "Port=3306;" + "Database=centro;" +    "Uid=root;" +  "Pwd=;";
                public static MySqlConnection ObterConexao() => new MySqlConnection(StringLigacao);
            }
        }
