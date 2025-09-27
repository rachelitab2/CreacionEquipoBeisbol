using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreacionEquipoBeisbol
{
    public class Teams
    {
        public string NombreTeams { get; set; }
        public List<Players> Players { get; set; }

        public Teams(string nombreTeams)
        {
            NombreTeams = nombreTeams;
            Players = new List<Players>();
        }

        public void AgregarEquipos(string LosNuevos)
        {
            NombreTeams = LosNuevos;
            Players = new List<Players>();

        }

        public void AgregarJugador(Players players)
        {
            if (Players.Count > 0)
            {
                Players.Add(players);
                Console.WriteLine($"");
            }
        }
        
    }
}
