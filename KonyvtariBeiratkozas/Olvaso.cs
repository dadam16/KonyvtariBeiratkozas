using System;
using System.Collections.Generic;
using System.Text;

namespace KonyvtariBeiratkozas
{
    class Olvaso
    {

        private string nev;
        private int kor;
        private string mufaj;
        private string feliratkozas;
        private string tipus;

        public Olvaso(string nev, int kor, string mufaj, string feliratkozas, string tipus)
        {
            this.nev = nev;
            this.kor = kor;
            this.mufaj = mufaj;
            this.feliratkozas = feliratkozas;
            this.tipus = tipus;
        }

        public string Nev { get => nev; set => nev = value; }
        public int Kor { get => kor; set => kor = value; }
        public string Mufaj { get => mufaj; set => mufaj = value; }
        public string Feliratkozas { get => feliratkozas; set => feliratkozas = value; }
        public string Tipus { get => tipus; set => tipus = value; }
    }
}
