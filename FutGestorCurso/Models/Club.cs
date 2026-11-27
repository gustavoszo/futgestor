using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FutGestorCurso.Models
{
    public class Club
    {
        public Club() { }

        public Club(int id, string name, string city, string stadium, int foundation)
        {
            this.Id = id;
            this.Name = name;
            this.City = city;
            this.Stadium = stadium;
            this.Foundation = foundation;
        }

        public Club(string name, string city, string stadium, int foundation)
        {
            this.Name = name;
            this.City = city;
            this.Stadium = stadium;
            this.Foundation = foundation;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Stadium { get; set; }
        public int Foundation { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
