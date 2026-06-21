using System;

namespace Centro.Modelo
{
    public class Usuario
    {
        public int Id_usuario { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }

        public Usuario() { }

        public Usuario(int id_usuario, string nome, string senha)
        {
            Id_usuario = id_usuario;
            Nome = nome;
            Senha = senha;
        }
    }
}