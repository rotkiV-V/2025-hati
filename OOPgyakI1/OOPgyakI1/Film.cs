using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOPgyakI1
{
    abstract internal class Film:IFilm 
    {
        private string cim;
        private string ev;
        private string kategoria;

        public string Karegoria;
        public string Cim { 
            get 
            {
                return "Csak a B";
            }
            set 
            {
            
            } 
        }
        public string Ev { get { return "1981"; } set { } }
        public string Kategoria { get { return "vígjáték"; } set { } }
        public abstract void MegjelenitInfo();

    }
}
