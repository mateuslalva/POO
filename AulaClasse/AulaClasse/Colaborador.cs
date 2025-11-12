using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Colaborador
    {
        public virtual double CalcularSalario(double salario)
        {
            return salario - (salario * 0.14);
        }
        public double CalcularIRRF(double salario)
        {
            return salario - (salario * 0.02);
        }
    }

}
