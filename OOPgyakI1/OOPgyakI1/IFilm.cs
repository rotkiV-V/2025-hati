using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPgyakI1
{
    internal interface IFilm
    {
        public string Cím { get; set; }
        public int Ev { get; set; }

        public void MegjelenitInfo();
    }
}
