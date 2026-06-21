using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Curso
    {
        public int Id_curso { get; set; }
        public string Nome { get; set; }
        public int Duracao { get; set; }
        public int Carga_Horaria { get; set; }
        public string Modalidade { get; set; }
        public object Carga_horaria { get; internal set; }

        public Curso(int id_curso, string nome, int duracao, int carga_horaria, string modalidade)
        {
            Id_curso = id_curso;
            Nome = nome;
            Duracao = duracao;
            Carga_Horaria = carga_horaria;
            Modalidade = modalidade;
        }

        public Curso()
        {
        }

        public Curso(int id_curso, int duracao, int carga_horaria, string modalidade)
        {
            Id_curso = id_curso;
            Duracao = duracao;
            Carga_Horaria = carga_horaria;
            Modalidade = modalidade;
        }

        public override string ToString()
        {
            return base.ToString() + $"Nome:{Nome},Duracao:{Duracao},Carga_Horaria:{Carga_Horaria},  Modalidade:{Modalidade}";
        }
    }
}
