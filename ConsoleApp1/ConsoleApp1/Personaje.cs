using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Personaje
    {
        private string nombre;
        
        public string Nombre
        {
            get { return nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) nombre = value;
            }
        }
        public Personaje ( string nombre)
        {
            Nombre = nombre;
        }
        public virtual string Atacar()
        {
            return $"{Nombre} realiza un ataque basico";
        }
    }
}
