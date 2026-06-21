using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Formando:Pessoa
    {

        public int Id_formando { get; set; }
        public string Documento { get; set; }
        
        public Formando(int id_formando, int id_pessoa, string nome, string email, string documento) : base(id_pessoa, nome, email)
        {
           Id_formando = id_formando;
            Documento = documento;

        }

        public Formando(string nome, string email, string documento) : base(nome, email)
        {
            Id_formando = 0;
            Documento = documento;

        }

        public Formando(int id, string nome, string email, string documento) : base(nome, email)
        {
            Id_formando = id;
            Documento = documento;

        }

        public override string ToString()
        {
            return base.ToString() + $"Documento:{Documento}";
        }

    }
}
