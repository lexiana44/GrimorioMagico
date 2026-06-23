using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrimorioMagico
{
    public class BolaFuego : Hechizo
    {
        public int TemperaturaC { get; set; }

        public BolaFuego(string encantamiento, int temperaturaC)
            : base(encantamiento)
        {
            TemperaturaC = temperaturaC;
        }

        public override string Lanzar()
        {
            return $"{Encantamiento} invoca una bola de fuego a {TemperaturaC} °C.";
        }
    }
}