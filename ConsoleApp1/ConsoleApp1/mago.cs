using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Mago : Personaje
    {
       public int Mana {  get; set; }

        public Mago(string nombre, int mana) : base(nombre)
        {
            Mana = mana;
        }
        public override string Atacar()
        {
            return $"Mago {Nombre} lanza una bola de fuego. Mana: {Mana}";
        }
    }
}
