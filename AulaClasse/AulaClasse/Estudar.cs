using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    internal class Estudar
    {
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
    }
}
