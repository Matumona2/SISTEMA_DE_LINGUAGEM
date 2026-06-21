using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Avaliacao
    {
        public int Id_avaliacao { get; set; }
        public int Id_inscricao { get; set; }
        public int Id_modulo { get; set; }
        public float Nota { get; set; }
        public DateTime Data_avaliacao { get; set; }

        public Avaliacao(int id_avaliacao,int id_inscricao, int id_modulo, float nota, DateTime data_avaliacao)  
        { 
            Id_avaliacao = id_avaliacao;
            Id_inscricao = id_inscricao;
            Id_modulo = id_modulo;
            Nota = nota;
            Data_avaliacao = data_avaliacao;
        }

        public Avaliacao(int id_inscricao, int id_modulo, float nota, DateTime data_avaliacao)
        {
            Id_inscricao = id_inscricao;
            Id_modulo = id_modulo;
            Nota = nota;
            Data_avaliacao = data_avaliacao;
        }
       public override string ToString()
        {
            return $"Id Avaliação: {Id_avaliacao}, Id Inscrição: {Id_inscricao}, Id Módulo: {Id_modulo}, Nota: {Nota}, Data Avaliação: {Data_avaliacao}";
        }
    }


}
