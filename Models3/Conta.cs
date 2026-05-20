namespace prova_dia_20_05.Models3
{
    public class Conta
    {
        public string Numero { get; set; }
        public string Titular { get; set; }

        protected double Saldo;

        public double VerSaldo() => Saldo;

        public void Depositar(double valor) => Saldo += valor;

        public virtual void Sacar(double valor)
        {
            if (Saldo >= valor)
                Saldo -= valor;
        }
    }
}