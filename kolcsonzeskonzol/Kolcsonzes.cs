using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolcsonzeskonzol
{
    public class Kolcsonzes
    {
        public int Id { get; set; }
        public string ugyfel { get; set; }
        public string rendszam { get; set; }
        public string automarka { get; set; }
        public string automodell { get; set; }
        public int napidij { get; set; }
        public DateTime kolcsonzeskezdete { get; set; }
        public DateTime kolcsonzesvege { get; set; }

        public Kolcsonzes(int id, string ugyfel, string rendszam, string automarka, string automodell, int napidij, DateTime kolcsonzeskezdete, DateTime kolcsonzesvege)
        {
            Id = id;
            this.ugyfel = ugyfel;
            this.rendszam = rendszam;
            this.automarka = automarka;
            this.automodell = automodell;
            this.napidij = napidij;
            this.kolcsonzeskezdete = kolcsonzeskezdete;
            this.kolcsonzesvege = kolcsonzesvege;
        }
    }
}
