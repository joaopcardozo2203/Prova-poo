using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_dia_20_05.Models2
{
    public class Desenvolvedor : Funcionario
    {
        public override double Bonus()
        {
            return Salario * 0.10;
        }
    }
}