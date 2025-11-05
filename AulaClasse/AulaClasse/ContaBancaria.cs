using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class ContaBancaria
    {
        public string Titular;
        public double Saldo;

        public void Depositar(double valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Valor invalido");
            }
            else
            {
                this.Saldo += valor;
                Console.WriteLine("Deposito realisado com sucesso");
            }
        }
        public void Sacar(double valor)
        {
            if (valor <= 0 && valor > this.Saldo)
            {
                Console.WriteLine("Valor invalido");
            }
            else
            {
                this.Saldo -= valor;
                Console.WriteLine("Saque realisado com sucesso");
            }
        }
        public void ExibirInformacoes()
        {
            Console.WriteLine($"O nome do titular da conta e:  {this.Titular }");
            Console.WriteLine($"O saldo atual da conta e:  {this.Titular}");
        }




    }
}
