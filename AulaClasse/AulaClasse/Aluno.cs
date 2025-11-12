using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Aluno : Pessoa
    {
        private string ra;
   
        public string RA
        { get 
            {
                return ra;
            } 
            set 
            {
                ra = value;
            } 
        }
        public void ApresentarAluno()
        {
            Console.WriteLine($"Nome{nome}");
            Console.WriteLine($"Idade{idade}");
            Console.WriteLine($"Cor{cor}");
            Console.WriteLine($"Altura{nome}");
            Console.WriteLine($"RA{ra}");
        }

    }

    
}
