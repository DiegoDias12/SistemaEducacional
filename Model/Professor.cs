using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEducacional.Model {
    internal class Professor : Usuario {

        public string Especialidade {  get; set; }
        public string Registro { get; set; }
    }
}
