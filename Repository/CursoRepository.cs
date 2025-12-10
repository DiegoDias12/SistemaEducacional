using SistemaEducacional.Model;
using System.Collections.Generic;

namespace SistemaEducacional.Repository {
    internal class CursoRepository {
        private List<Curso> _cursos = new List<Curso>();

        public void Salvar(Curso curso) {
            _cursos.Add(curso);
        }

        public List<Curso> Listar() {
            return _cursos;
        }

        public Curso BuscarPorNome(string nome) {
            foreach (var cur in _cursos) {
                if (cur.Nome == nome)
                    return cur;
            }
            return null;
        }

        public Curso BuscarPorCodigo(string codigo) {
            foreach (var cur in _cursos) {
                if (cur.Codigo == codigo)
                    return cur;
            }
            return null;
        }

        public bool Remover(string codigo) {
            var curso = BuscarPorCodigo(codigo);
            if (curso != null) {
                _cursos.Remove(curso);
                return true;
            }

            return false;
        }
    }
}
