namespace SistemaEducacional.Model {
    internal class Administrador : Usuario, IAutenticacao {
        public string Cargo { get; set; }

        public bool Autenticar(string login, string senha) {
            return this.Login == login && this.Senha == senha;
        }
    }
}
