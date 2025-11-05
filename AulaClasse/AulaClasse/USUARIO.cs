using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class USUARIO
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

            Console.WriteLine("Nome :"+nome);
            Console.WriteLine("Sobrenome :"+sobrenome);
            Console.WriteLine("Endereco :"+endereco);
            Console.WriteLine("Cidade :"+cidade);
            Console.WriteLine("Estado :"+estado);
            Console.WriteLine("Pais :"+pais);
            
        }

    }
}
