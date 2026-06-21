using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Centro;
using Centro.Modelo;


namespace Centro.Modelo
{
    public class Inscricao
    {
        public int Id_inscricao { get; set; }
        public int Id_formando { get; set; }
        public int Id_curso { get; set; }
        public string Estado { get; set; }
        public DateTime Data_inscricao { get; set; }


        public Inscricao(int id_inscricao, int id_formando,int id_curso, string esatdo, DateTime data_inscricao)
        {
            Id_inscricao = id_inscricao;
            Id_formando = id_formando;
            Id_curso = id_curso;
            Estado = esatdo;
            Data_inscricao = data_inscricao;



        }
       public override string ToString()
        {
            return $"Id_inscricao: {Id_inscricao}, Id_formando: {Id_formando}, Id_curso: {Id_curso}, Estado: {Estado}, Data_inscricao: {Data_inscricao}";
        }

    }
}
