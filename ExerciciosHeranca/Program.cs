using System;
using ExerciciosHeranca.ModelBancario;
using ExerciciosHeranca.ModelFinanceiro;

namespace ExerciciosHeranca
{
    class Program
    {
        static void Main(string[] args)
        {
            Cliente cli = new Cliente("Joao", "111.222.333-44");

            Conta c1 = new Conta(cli);
            ContaEspecial c2 = new ContaEspecial(cli, 50.0, 100.0);
            ContaCaixinha c3 = new ContaCaixinha(cli);

            c1.Depositar(50);
            c2.Sacar(120);
            c3.Depositar(10);
            c3.Sacar(2);

            Console.WriteLine("--- TESTE BANCARIO ---");
            Console.WriteLine($"Conta Padrao Saldo: {c1.GetSaldo()}");
            Console.WriteLine($"Conta Especial Saldo: {c2.GetSaldo()}");
            Console.WriteLine($"Conta Caixinha Saldo: {c3.GetSaldo()}");

            PessoaFisica pf = new PessoaFisica { Nome = "Maria", Cpf = "999.888.777-66" };
            PessoaJuridica pj = new PessoaJuridica { Nome = "Empresa X", Cnpj = "00.000.000/0001-00" };

            ContaPagar cp = new ContaPagar { Valor = 1500.00, Credor = pf };
            ContaReceber cr = new ContaReceber { Valor = 3000.00, Cliente = pj };

            Console.WriteLine("\n--- TESTE FINANCEIRO ---");
            Console.WriteLine($"Pagar {cp.Valor} para Credor: {cp.Credor.Nome}");
            Console.WriteLine($"Receber {cr.Valor} do Cliente: {cr.Cliente.Nome}");
        }
    }
}