using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    internal class Animalcs
    {
        public string sexo;
        public string raca;
        public string cor;
        public int idade;
        public string habitat;
        public string tamanho;
        public string porte;
        public string especie;

        public void Comer()
        {
            Console.WriteLine("o animal esta comendo");
        }
        public void Correr()
        {
            Console.WriteLine("o animal esta correndo");
        }
        public void Dormir()
        {
            Console.WriteLine("o animal esta dormindo");
        }

        public class Gato : Animalcs
        {
            public string castrado;
            public string deficiente;

            public void Miar()
            {

            }
            public void Lamber()
            {

            }
        }
    }
}
