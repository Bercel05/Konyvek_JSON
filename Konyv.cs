using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Konyvek_JSON
{
    public class Kiado
    {
        public string nev {  get; set; }
        
        public int kiadas_ev { get; set; }
        
        public string orszag { get; set; }

        public override string ToString()
        {
            return $"{nev} {kiadas_ev}, {orszag}";
        }

        public Kiado() { }
        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
    }
    public class Konyv
    {
        public string cim {  get; set; }

        public List<string> szerzok { get; set; } = new List<string>();

        public Kiado kiado { get; set; } = new Kiado();
         public int oldalszam { get; set; }

        public List<string> kategoriak { get; set; } = new List<string>();

        public int ar {  get; set; }

        public bool elkeszult { get; set; }

        public Konyv () { }

        public Konyv(
            string cim,
            List<string> szerzok,
            Kiado kiado,
            int oldalszam,
            List<string> kategoriak,
            int ar,
            bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
       
    }
    public class KonyvtarRoot
    {
        public List<Konyv> konyvtar { get; set; } = new List<Konyv>();
    }
}
