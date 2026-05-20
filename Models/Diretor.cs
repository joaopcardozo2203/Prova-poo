using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova_dia_20_05.Models
{
    public class Diretor : Professor
    {
        public int MyProperty { get; set; }

        public override void Apresentar(){
            Console.WriteLine($"Olá meu nome é {Nome}, minha idade é {Idade} e meu salário é {Salario}");
        }
    }
}