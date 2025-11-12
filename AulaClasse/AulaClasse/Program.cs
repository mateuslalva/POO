using AulaClasse;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    // Programa principal
  
        public class Program
        {
            public static void Main(string[] args)
            {
                Poupanca contaPoupanca = new Poupanca("001", "12345-6", "Maria Silva");
                Corrente contaCorrente = new Corrente("001", "98765-4", "João Souza");

                double valorSaque = 1000.00;
                double valorLiquidoPoupanca = contaPoupanca.CalcularImposto(valorSaque);
                double valorLiquidoCorrente = contaCorrente.CalcularImposto(valorSaque);

                Console.WriteLine("--- Sistema Bancário ---");
                Console.WriteLine($"Titular: {contaPoupanca.nomeTitular}");
                Console.WriteLine($"Tipo de Conta: Poupança");
                Console.WriteLine($"Valor Líquido após saque: R$ {valorLiquidoPoupanca}");

                Console.WriteLine($"Titular: {contaCorrente.nomeTitular}");
                Console.WriteLine($"Tipo de Conta: Corrente");
                Console.WriteLine($"Valor Líquido após saque: R$ {valorLiquidoCorrente}");
            }
        }


    }




