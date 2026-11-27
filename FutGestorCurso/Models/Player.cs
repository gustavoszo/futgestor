using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FutGestorCurso.Models
{
    public class Player
    {
        public Player(int id, string name, POSITION pos, int number, DateTime date, Club club)
        {
            Id = id;
            Name = name;
            Position = pos;
            Number = number;
            Date = date;
            Club = club;
        }

        public Player(string name, POSITION pos, int number, DateTime date, Club club)
        {
            Name = name;
            Position = pos;
            Number = number;
            Date = date;
            Club = club;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public POSITION Position { get; set; }
        public int Number { get; set; }
        public DateTime Date { get; set; }
        public Club Club { get; set; }

        public enum POSITION
        {
            GOLEIRO, DEFENSOR, MEIOCAMPO, ATACANTE
        }

    }
}
