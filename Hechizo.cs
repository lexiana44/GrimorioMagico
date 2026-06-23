using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrimorioMagico
{
    public class Hechizo
    {
        private string _encantamiento;

        public string Encantamiento
        {
            get { return _encantamiento; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _encantamiento = "Encantamiento desconocido";
                }
                else
                {
                    _encantamiento = value;
                }
            }
        }

        public Hechizo(string encantamiento)
        {
            Encantamiento = encantamiento;
        }

        public virtual string Lanzar()
        {
            return $"{Encantamiento} genera un efecto mágico básico.";
        }
    }
}