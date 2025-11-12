using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
        public class Conta
        {
            public string agencia;
            public string conta;
            public string nomeTitular;
            public Conta(string agencia, string conta, string nomeTitular)
            {
                this.agencia = agencia;
                this.conta = conta;
                this.nomeTitular = nomeTitular;
            }
            public virtual double CalcularImposto(double valor)
            {
                return valor - (valor * 0.04);
            }
        }      
}
