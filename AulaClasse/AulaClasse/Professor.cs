using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Professor : Colaborador
    {
        public override double CalcularSalario(double salario)
        {
            return salario - (salario * 0.18);
        }
    }
}
