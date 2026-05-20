using prova_dia_20_05.Models3;

namespace prova_dia_20_05.Models3
{
    public class ContaPoupanca : Conta
    {
        public double Rendimento = 0.01;

        public void AplicarRendimento()
        {
            Depositar(VerSaldo() * Rendimento);
        }
    }
}