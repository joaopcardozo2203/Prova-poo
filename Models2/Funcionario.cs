using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_dia_20_05.Models2
{
    public class Funcionario
    {
        public string Nome { get; set; }

        public double Salario { get; set; }

        public virtual double Bonus()
        {
            return Salario * 0.0;
        }
    }
}