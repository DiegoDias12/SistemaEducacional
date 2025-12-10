namespace SistemaEducacional.Model {
    internal class Avaliacao {
        public double Nota { get; private set; }
        public string Descricao { get; set; }

        public void AtribuirNota(double valor) {
            if (valor >= 0 && valor <= 10) {
                Nota = valor;
            }
            else {
                Console.WriteLine("Nota inválida! Deve ser entre 0 e 10.");
            }
        }
    }
}
