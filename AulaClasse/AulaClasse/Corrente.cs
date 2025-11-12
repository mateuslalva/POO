using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Corrente : Conta
    {
        public Corrente(string agencia, string conta, string nomeTitular)
            : base(agencia, conta, nomeTitular)
        {
        }

        public override double CalcularImposto(double valor)
        {
            return valor - (valor * 0.15);
        }
    }
}
