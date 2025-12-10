using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEducacional.Model {
    internal class Aluno : Usuario {

        public string Matricula {  get; set; }
        public string Curso { get; set; }
    }
}
