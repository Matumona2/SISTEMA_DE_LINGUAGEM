using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Formador:Pessoa
    {
        public int Id_formador { get; set; }
        public string Habilitacao { get; set; }
        public string Area_competencia { get; set; }

        public Formador(int id_formador,int id_pessoa, string nome, string email, string habilitacao, string area_competencia):base(id_pessoa, nome, email) 
        {
           Id_formador = id_formador;
            Habilitacao = habilitacao;
            Area_competencia = area_competencia;
            
        }

        public Formador(string nome, string email, string habilitacao, string area_competencia) : base(nome, email)
        {
            Id_formador = 0;
            Habilitacao = habilitacao;
            Area_competencia = area_competencia;
        }

        public Formador(int id, string nome, string email, string habilitacao, string area_competencia):base(nome, email)
        {
            Id_formador = id;
            Habilitacao = habilitacao;
            Area_competencia = area_competencia;
        }

        public override string ToString()
        {
            return base.ToString() + $"Habilitacao:{Habilitacao},Area_competencia:{Area_competencia}";
        }

    }
}

