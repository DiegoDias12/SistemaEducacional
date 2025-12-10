using SistemaEducacional.Model;
using System.Collections.Generic;

namespace SistemaEducacional.Repository {
    internal class AlunoRepository {
        private List<Aluno> _alunos = new List<Aluno>();

        public void Salvar(Aluno aluno) {
            _alunos.Add(aluno);
        }

        public List<Aluno> Listar() {
            return _alunos;
        }

        public Aluno BuscarPorNome(string nome) {
            foreach (var aluno in _alunos) {
                if (aluno.Nome == nome)
                    return aluno;
            }
            return null;
        }

        public Aluno BuscarPorMatricula(string matricula) {
            foreach (var aluno in _alunos) {
                if (aluno.Matricula == matricula)
                    return aluno;
            }
            return null;
        }

        public bool Remover(string matricula) {
            var aluno = BuscarPorMatricula(matricula);
            if (aluno != null) {
                _alunos.Remove(aluno);
                return true;
            }

            return false;
        }
    }
}
