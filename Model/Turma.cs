using System.Collections.Generic;

namespace SistemaEducacional.Model {
    internal class Turma {
        public string Codigo { get; set; }
        public Professor Professor { get; set; }
        public Curso Curso { get; set; }
        public List<Aluno> Alunos { get; set; } = new List<Aluno>();
    }
}
