public class Modulo
{
    public int Id_modulo { get; set; }
    public int Id_curso { get; set; }
    public string Nome { get; set; }
    public int Carga_horaria { get; set; }

    public Modulo() { } 

    public Modulo(string nome, int carga_horaria)
    {
        Id_modulo = 0;
        Nome = nome;
        Carga_horaria = carga_horaria;
    }

    public Modulo(int id_modulo, int id_curso, string nome, int carga_horaria)
    {
        Id_modulo = id_modulo;
        Id_curso = id_curso;
        Nome = nome;
        Carga_horaria = carga_horaria;
    }

    public override string ToString()
    {
        return $"Id_modulo: {Id_modulo}, Id_curso: {Id_curso}, Nome: {Nome}, Carga_horaria: {Carga_horaria}";
    }
}