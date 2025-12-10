using SistemaEducacional.Model;
using System.Collections.Generic;

namespace SistemaEducacional.Repository {
    internal class ProfessorRepository {
        private List<Professor> _professores = new List<Professor>();

        public void Salvar(Professor professor) {
            _professores.Add(professor);
        }

        public List<Professor> Listar() {
            return _professores;
        }

        public Professor BuscarPorNome(string nome)   
        {
            foreach (var prof in _professores)       
            {
                if (prof.Nome == nome)
                    return prof;
            }
            return null;
        }

        public Professor BuscarPorRegistro(string registro) {
            foreach (var prof in _professores) {
                if (prof.Registro == registro)
                    return prof;
            }
            return null;
        }

        public bool Remover(string registro) {
            var professor = BuscarPorRegistro(registro);

            if (professor != null) {
                _professores.Remove(professor);
                return true;
            }

            return false;
        }
    }
}
