using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
    public class Pessoa
    {
        public int Id_pessoa { get; set; }
        public string Nome { get; set; }
        public string Email { get;set;}

        public Pessoa(int id_pessao, string nome, string email)
        {
            this.Id_pessoa = id_pessao;
            this.Nome= nome;
            this.Email= email;
        }
        protected Pessoa(string nome, string email)
        {
            Id_pessoa = 0;
            Nome = nome;
            Email = email;
        }
        public override string ToString()
        {
            return base.ToString() + $"Nome:{Nome},Email:{Email}";
        }
    }


}
