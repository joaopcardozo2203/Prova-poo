//using prova_dia_20_05.Models;
/////////////////////1////////////////////
// Aluno aluno = new Aluno();
// aluno.Nome = "Joao";
// aluno.Idade = 16;
// aluno.Nota = 7;

// Console.WriteLine("Aluno: ");
// aluno.Apresentar();

// Professor professor = new Professor();

// professor.Nome = "Flexa";
// professor.Idade = 80;
// professor.Salario = 10000 ;

// Console.WriteLine("professor: ");
// professor.Apresentar();

// Diretor diretor = new Diretor();

// diretor.Nome = "Elvis";
// diretor.Idade = 45;
// diretor.Salario = 100000 ;

// Console.WriteLine("diretor: ");
// diretor.Apresentar();

//////////////2//////////////
// using prova_dia_20_05.Models2;

// Gerente gerente = new Gerente();
// gerente.Nome = "Flexa";
// gerente.Salario = 10000;

// Desenvolvedor desenvolvedor = new Desenvolvedor();
// desenvolvedor.Nome = "João";
// desenvolvedor.Salario = 800;

// Estagiario estagiario = new Estagiario();
// estagiario.Nome = "Robson";
// estagiario.Salario = 1500;

// List<Funcionario> funcionarios = new List<Funcionario>();

// funcionarios.Add(gerente);
// funcionarios.Add(desenvolvedor);
// funcionarios.Add(estagiario);

// foreach (Funcionario f in funcionarios)
// {
//     Console.WriteLine("Nome: " + f.Nome);
//     Console.WriteLine("Salário: " + f.Salario);
//     Console.WriteLine("Bônus: " + f.Bonus());
// }

//////////////////3///////////////
using prova_dia_20_05.Models3;

Conta conta = new Conta();
conta.Numero = "001";
conta.Titular = "João";
conta.Depositar(1000);
conta.Sacar(100);

ContaPoupanca poupanca = new ContaPoupanca();
poupanca.Numero = "002";
poupanca.Titular = "Maria";
poupanca.Depositar(1000);
poupanca.AplicarRendimento();

Console.WriteLine("Conta Corrente: " + conta.VerSaldo());
Console.WriteLine("Conta Poupança: " + poupanca.VerSaldo());