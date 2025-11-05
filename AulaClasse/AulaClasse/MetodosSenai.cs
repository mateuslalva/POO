using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    internal class MetodosSenai
    {
        public void Informacoes()
        {
            Console.WriteLine("Digite Seu Nome");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite Seu sobrenome");
            string sobrenome = Console.ReadLine();
            Console.WriteLine("Digite Seu endereco");
            string endereco = Console.ReadLine();
            Console.WriteLine("Digite Sua cidade");
            string cidade = Console.ReadLine();
            Console.WriteLine("Digite Seu estado");
            string estado = Console.ReadLine();
            Console.WriteLine("Digite Seu pais");
            string pais = Console.ReadLine();

            Console.WriteLine("Nome :" + nome);
            Console.WriteLine("Sobrenome :" + sobrenome);
            Console.WriteLine("Endereco :" + endereco);
            Console.WriteLine("Cidade :" + cidade);
            Console.WriteLine("Estado :" + estado);
            Console.WriteLine("Pais :" + pais);

        }
        public void Item()
        {
            Console.WriteLine("Digite o nome do seu produto: ");
            string nomeProduto = Console.ReadLine();
            Console.WriteLine("Digite a marca do seu produto: ");
            string marca = Console.ReadLine();
            Console.WriteLine("Digite o codigo do seu produto: ");
            string codigo = Console.ReadLine();
            Console.WriteLine("Digite a validade do seu produto: ");
            string validade = Console.ReadLine();
            Console.WriteLine("Digite a quantidade do seu produto: ");
            double quantidade = Convert.ToDouble(Console.ReadLine());
            if (quantidade < 10)
            {
                double quantidade1 = quantidade * 20;
                Console.WriteLine("Total Da Compra: " + quantidade1);
            }
            else if (quantidade < 20)
            {
                double quantidade2 = quantidade * 25;
                Console.WriteLine("Total Da Compra: " + quantidade2);
            }
            else
            {
                double quantidade3 = quantidade * 5;
                Console.WriteLine("Total Da Compra: " + quantidade3);
            }

        }
        public void Aluno()
        {
            Console.WriteLine("escreva seu nome");
            string nome = Console.ReadLine();
            Console.WriteLine("escreva sua idade");
            int idade = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("escreva o nome da sua escola");
            string escola = Console.ReadLine().ToUpper();
            if (escola == "SENAI")
            {
                Console.WriteLine("Parabéns você está cursando em uma excelente escola");
            }
            else
            {
                Console.WriteLine("Aluno não pertence ao Senai");
            }

        }
        public void Geometricos()
        {
            Console.WriteLine("altura do retangulo");
            int retA = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("largura do retangulo");
            int retl = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("lado do quadrado");
            int ladoQ = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("circunferencia do circulo");
            double circC = Convert.ToDouble(Console.ReadLine());

            int retanguloT = retA * retl;
            int quadradoT = ladoQ * ladoQ;
            double circuloT = circC * circC * 3.14;
            
            Console.WriteLine("retangulo total :"+retanguloT);         
            Console.WriteLine("quadrado total :"+quadradoT);
            Console.WriteLine("circulo total :"+circuloT);
            
        }
        public void Professor ()
        {
            Console.WriteLine("Nome do professor: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite sua idade: ");
            int Idade = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Materia que lessiona: ");
            string materia = Console.ReadLine();
            Console.WriteLine("Cidade em que trabalha: ");
            string cidade = Console.ReadLine();
            Console.WriteLine("Escola em que trabalha: ");
            string escola = Console.ReadLine();

            Console.WriteLine("Nome do aluno: ");
            string nomeA = Console.ReadLine();

            Console.WriteLine("Digite a 1° NOTA: ");
            double nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a 2° NOTA: ");
            double nota2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a 3° NOTA: ");
            double nota3 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite a 4° NOTA: ");
            double nota4 = Convert.ToDouble(Console.ReadLine());

            double media = nota1 + nota2 + nota3 + nota4 ;
            double mediaA = media / 4;

            Console.WriteLine("Nome do aluno"+nomeA);
            Console.WriteLine("Media do aluno: "+mediaA);
        }
        public void Colaborador()
        {
            Console.WriteLine("Nome do colaborador: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite sua idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Grau de escolaridade: ");
            string escolaridade = Console.ReadLine();
            Console.WriteLine("Cpf do colaborador: ");
            string cpf = Console.ReadLine();
            Console.WriteLine("Rg do colaborador: ");
            string rg = Console.ReadLine();
            Console.WriteLine("Salario Mensal");
            double salario = Convert.ToDouble(Console.ReadLine()); 

            if (salario <= 1000) 
            {
                double aumento1 = salario * 1.25;
                Console.WriteLine("Salario atual com aumento: " + aumento1);
            }
            else if (salario <= 3000)
            {
                double aumento2 = salario * 1.15;
                Console.WriteLine("Salario atual com aumento: " + aumento2);
            }
            else
            {
                double aumento3 = salario * 1.05;
                Console.WriteLine("Salario atual com aumento: " + aumento3);
            }
        }
        public void Convercao()
        {
            Console.WriteLine("Digite o valor para converção");
            double valor = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Tipos de converções : ");
            Console.WriteLine("Real para Dolar, converção 1");
            Console.WriteLine("Dolar para Real, converção 2");
            Console.WriteLine("Real para Euro, converção 3\n");
            Console.WriteLine("Escolha a converção");
            int convercao = Convert.ToInt32(Console.ReadLine());
            if (convercao == 1)
            {
                double totalD = valor / 5.40;
                Console.WriteLine("Valor pós converção :" + totalD);
            }
            else if (convercao == 2)
            {
                double totalR = valor * 5.40;
                Console.WriteLine("Valor pós converção :" + totalR);
            }
            else
            {
                double totalE = valor / 6.20;
                Console.WriteLine("Valor pós converção :" + totalE);
            }
        }
    }
}
