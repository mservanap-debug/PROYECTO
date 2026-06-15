using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCI_Biblioteca
{
    public class RegistroRevision
    {
        public DateTime hora;
        public int[] temperaturas;
        public bool hubo_riesgo;

        public RegistroRevision(DateTime h, int[] temps, bool riesgo)
        {
            hora = h;
            temperaturas = temps;
            hubo_riesgo = riesgo;
        }
    }
}

