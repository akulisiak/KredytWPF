using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KredytWPF
{
    internal class Kredyt
    {
        private double kwotaPoczatkowa;
        private double oprocentowanie = 7.77;
        private double rata;
        private double pozostalaKwota;
        private double aktualneOdsetki;
        private int iloscRat;
        private double sumaOdsetek = 0;

        public Kredyt(double kwotaPoczatkowa, double rata)
        {
            this.kwotaPoczatkowa = kwotaPoczatkowa;
            this.rata = rata;
        }

        public string AlgorytmObliczajacy()
        {
            aktualneOdsetki = kwotaPoczatkowa;
            pozostalaKwota = kwotaPoczatkowa;
            while (aktualneOdsetki > 0)
            {
                if (pozostalaKwota == 0) break;
                aktualneOdsetki = pozostalaKwota * ((oprocentowanie / 100) / 12);
                aktualneOdsetki = Math.Round(aktualneOdsetki, 2);

                if (pozostalaKwota + aktualneOdsetki < rata)
                {
                    rata = (aktualneOdsetki + pozostalaKwota);
                }

                pozostalaKwota = pozostalaKwota - (rata - aktualneOdsetki);
                pozostalaKwota = Math.Round(pozostalaKwota, 1);

                sumaOdsetek = sumaOdsetek + aktualneOdsetki;
                sumaOdsetek = Math.Round(sumaOdsetek, 2);
                iloscRat++;
            }
            return $"Pozostała kwota do spłaty: {pozostalaKwota} zł, Suma odsetek: {sumaOdsetek} zł, Ilość rat: {iloscRat}";
        }
    }
}
