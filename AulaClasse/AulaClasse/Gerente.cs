using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaClasse
{
    public class Gerente : Empregado
    {
        private string area;
        public string AREA
        {
            get
            {
                return area;
            }
            set
            {
                area = value;
            }
        }
    }
}
