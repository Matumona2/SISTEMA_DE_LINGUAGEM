using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centro.Modelo
{
  
    public class Certificado
    {
        public int Id_certificado {  get; set; }
        public int Id_inscricao { get; set; }
        public int Codigo { get; set; }
        public DateTime Data_emissao { get; set; }

        public Certificado(int id_certificado, int id_inscricao, int codigo, DateTime date_emissao)
        {
            Id_certificado = id_certificado;
            Id_inscricao = id_inscricao;
            Codigo = codigo;
            Data_emissao = date_emissao;
        }

        public override string ToString()
        {
            return $"Certificado: Id_certificado={Id_certificado}, Id_inscricao={Id_inscricao}, Codigo={Codigo}, Data_emissao={Data_emissao}";
        }
    }
}
