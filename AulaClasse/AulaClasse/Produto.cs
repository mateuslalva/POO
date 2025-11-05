using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    internal class Produto
    {
        public void Item()
        {
            Console.WriteLine("Digite o nome do seu produto: ");
            string nomeProduto = Console.ReadLine();
            Console.WriteLine("Digite a marca do seu produto: ");
            string marca= Console.ReadLine();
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
            else if(quantidade < 20 ) 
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
    }
}
