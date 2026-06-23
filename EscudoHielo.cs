using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrimorioMagico
{
    public class EscudoHielo : Hechizo
    {
        public int GrosorCapas { get; set; }

        public EscudoHielo(string encantamiento, int grosorCapas)
            : base(encantamiento)
        {
            GrosorCapas = grosorCapas;
        }

        public override string Lanzar()
        {
            return $"{Encantamiento} crea un escudo de hielo con {GrosorCapas} capas de protección.";
        }
    }
}