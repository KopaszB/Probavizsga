using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace probavizsga
{
    public class Telefon
    {
        public Telefon(int telefon_id, int marka_id, string modell, string leiras, int uj_ar, int hasznalt_ar, double kijelzo_merete, int okostelefon)
        {
            this.telefon_id = telefon_id;
            this.marka_id = marka_id;
            this.modell = modell;
            this.leiras = leiras;
            this.uj_ar = uj_ar;
            this.hasznalt_ar = hasznalt_ar;
            this.kijelzo_merete = kijelzo_merete;
            this.okostelefon = okostelefon;
        }

        public int telefon_id { get; set; }
        public int marka_id { get; set; }
        public string modell { get; set; }
        public string leiras { get; set; }
        public int uj_ar { get; set; }
        public int hasznalt_ar { get; set; }
        public double kijelzo_merete { get; set; }
        public int okostelefon { get; set; }
        public string marka_nev { get; set; }
        public int SzokozNelkul { get
            {
                return leiras.Replace(" ", "").Length;
            }
        }
        public string talalat {
            get
            {
                return $"{marka_nev} {modell} ({kijelzo_merete} col): {uj_ar} Ft";
            }
                }
    }
}
