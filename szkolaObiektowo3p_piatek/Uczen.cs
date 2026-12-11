using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szkolaObiektowo3p_piatek
{
    public class Uczen:Osoba
    {
        public static int LiczbaUczniow { get; set; }
        private int nrUcznia;
        public Uczen()
        {
            imie = "XXXX";
            nazwisko = "YYYY";
            LiczbaUczniow++;
            nrUcznia = LiczbaUczniow;
        }
        public Uczen(string imie, string nazwisko, int wiek) : base(imie, nazwisko, wiek)
        {
            LiczbaUczniow++;
            nrUcznia = LiczbaUczniow;
        }
        public override string? ToString()
        {
            return base.ToString()+" nr ucznia "+nrUcznia;
        }
    }
}
