using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Empregado
    {
        public string Nome;
        public int Idade;



        private double Salario;
        private string Departamento;

        public double SALARIO
        {
            get
            {
                return Salario;
            }
            set
            {
                Salario = value;
            }
        }
        public string DEPARTAMENTO
        {
            get
            {
                return Departamento;
            }
            set
            {
                Departamento = value;
            }
        }
        public void CalcularSalario(double SalarioAtual)
        {
            if (Salario > 3500)
            {
                double aumento1 = Salario * 1.08;
                Console.WriteLine("Valor Atual = " + aumento1);
            }
            else if (Salario > 2500)
            {
                double aumento2 = Salario * 1.10;
                Console.WriteLine("Valor Atual = " + aumento2);
            }
            else
            {
                double aumento3 = Salario * 1.12;
                Console.WriteLine("Valor Atual = " + aumento3);
            }
        }
        public void CalcularAlimentacao()
        {
            Console.WriteLine("Digite o valor do seu vale alimentacao");
            double alimentacao = double.Parse(Console.ReadLine());

            if (alimentacao > 250)
            {
                double desconto1 = alimentacao - (alimentacao * 0.05);
                Console.WriteLine("Valor Atual = " + desconto1);
            }
            else if (alimentacao > 100)
            {
                double desconto2 = alimentacao - (alimentacao * 0.02);
                Console.WriteLine("Valor Atual = " + desconto2);
            }
            else
            {
                double desconto3 = alimentacao - (alimentacao * 0.01);
                Console.WriteLine("Valor Atual = " + desconto3);
            }
        }
    }
}
