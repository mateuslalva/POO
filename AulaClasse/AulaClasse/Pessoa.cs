using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Pessoa
    {
        public string nome;
        public int idade;
        public string cor;
        public double altura;

        private string rg;
        private string cpf;
        private string cidade;
        private string estado;

        public void ApresentarPessoa()
        {
            Console.WriteLine($"nome{nome}");
            Console.WriteLine($"idade{idade}");
            Console.WriteLine($"cor{cor}");
            Console.WriteLine($"altura{altura}");
            Console.WriteLine($"rg{rg}");
            Console.WriteLine($"cpf{cpf}");
            Console.WriteLine($"cidade{cidade}");
            Console.WriteLine($"estado{estado}");
        }


        public string Rg
        {
            get
            {
                return rg;
            }
            set
            {
                rg = value;
            }
        }

               public string Cpf
        {
            get
            {
                return cpf;
            }
            set
            {
                cpf = value;
            }
        }
        public string Cidade
        {
            get
            {
                return cidade;
            }
            set
            {
                cidade = value;
            }
        }
        public string Estado
        {
            get
            {
                return estado;
            }
            set
            {
                estado = value;
            }
        }
    }

}
    

