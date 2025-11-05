using AulaClasse;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContaBancaria contabancaria = new ContaBancaria();
            Console.WriteLine("Digite o valor do seu saldo");
            contabancaria.Saldo = Convert.ToDouble(Console.ReadLine());
            

            while(contabancaria.Saldo < 0 )
            {
                Console.WriteLine("Digite o valor do seu saldo ");
                contabancaria.Saldo = Convert.ToDouble(Console.ReadLine());

            }
            Console.WriteLine("Digite o var do seu deposito");
            double valor = Convert.ToDouble(Console.ReadLine());
            contabancaria.Depositar(valor);

            Console.WriteLine("Digite o valor do seu saque");
            double valorSacar = Convert.ToDouble(Console.ReadLine());
            contabancaria.Sacar(valorSacar);

            contabancaria.ExibirInformacoes();

        }


    }

}


