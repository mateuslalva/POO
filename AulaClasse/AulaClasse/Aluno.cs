using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Aluno
    {
        public string nome;
        public string rm;
        public int idade;
        public string email;
        public string cpf;
        public string serie;
        public string responsavel;
        public double peso;
        public double altura;
        public string telefone;
        public string cor;

        public void estudar()
        {
            Console.WriteLine("o aluno esta estudando");
        }
        public void escrever()
        {
            Console.WriteLine("o aluno esta escrevendo");
        }
        public void ler()
        {
            Console.WriteLine("o aluno esta lendo");
        }
        public void falar()
        {
            Console.WriteLine("o aluno esta falando");
        }
        public void andar()
        {
            Console.WriteLine("o aluno esta andando");
        }
        public void aprender()
        {
            Console.WriteLine("o aluno esta aprendndo");
        }

        //--------------------------------------------------------------------------------------------------------------------------------------
        //static void Main(string[] args)
        //{


        //    Aluno aluno = new Aluno();
        //    aluno.nome = "mateus";
        //    aluno.rm = "3035";
        //    aluno.idade = 16;
        //    aluno.email = "seinao@gmail.com";
        //    aluno.cpf = "123.456.789.00";
        //    aluno.serie = "2°em";
        //    aluno.responsavel = "pai";
        //    aluno.peso = 80;
        //    aluno.altura = 1.80;
        //    aluno.telefone = "12345678900";
        //    aluno.cor = "branco";
        //}
    }



}
