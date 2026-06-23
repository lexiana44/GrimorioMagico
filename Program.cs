using System;
using System.Collections.Generic;

namespace GrimorioMagico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Hechizo> hechizos = new List<Hechizo>();

            hechizos.Add(new BolaFuego(
                "Maximustio",
                1200));

            hechizos.Add(new EscudoHielo(
                "Glinde",
                5));

            Console.WriteLine("Grimorio Mágico");
            Console.WriteLine("");

            foreach (Hechizo hechizo in hechizos)
            {
                Console.WriteLine(hechizo.Lanzar());
            }

            Console.WriteLine("");
            Console.WriteLine("Fin del lanzamiento");

            Console.ReadKey();
        }
    }
}