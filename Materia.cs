using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ead_11._12
{
    public class Materia
    {
        private string name;
        private double note;

        public Materia(string nomeMateria)
        {
            name = nomeMateria; 
            note = 0.0;
        }

        public string Nome { get { return name; } }
        public double Nota { get { return note; } set { note = value; } }
    }

}