using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Presenca
    {
        public int Id_presenca { get; set; }
        public int Id_inscricao { get; set; }
        public int Id_modulo { get; set; }
        public int Id_formando { get; set; }
        public DateTime Data_sessao { get; set; }
        public string Presente { get; set; }

        public Presenca(int id_presenca, int id_inscricao, int id_modulo, int id_formando, DateTime data_sessao, string presente)
        {
            Id_presenca = id_presenca;
            Id_formando = id_formando;
            Id_inscricao = id_inscricao;
            Id_modulo = id_modulo;
            Data_sessao = data_sessao;
            Presente = presente;
        }

        public override string ToString()
        {
            return $"Id_presenca: {Id_presenca}, Id_inscricao: {Id_inscricao}, Id_modulo: {Id_modulo}, Id_formando: {Id_formando}, Data_sessao: {Data_sessao}, Presente: {Presente}";
        }
    }
}