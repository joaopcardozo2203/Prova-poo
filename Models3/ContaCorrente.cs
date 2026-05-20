using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_dia_20_05.Models3
{

    public class ContaCorrente : Conta
    {
        public double Taxa = 2;

        public override void Sacar(double valor)
        {
            double total = valor + Taxa;

            if (VerSaldo() >= total)
            {
                base.Sacar(total);
            }
        }
    }
}
