namespace SistemaEducacional.Model {
    internal interface IAutenticacao {
        bool Autenticar(string login, string senha);
    }
}
