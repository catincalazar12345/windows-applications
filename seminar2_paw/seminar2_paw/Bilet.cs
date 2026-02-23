using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace seminar2_paw
{
    public abstract class Bilet : IPretCalculabil, IValidabil
    {
        public string NumeFilm { get; set; }
        public int NumarSala { get; set; }
        public TipFilm TipFilm { get; set; }
        public DateTime ExpiraLa { get; set;}

        private int _numarLoc;
        public int NumarLoc { 
            get { return _numarLoc; }
            set
            {
                if (value < 1 || value > 200)
                    throw new ArgumentOutOfRangeException("Numarul locului invalid");
                else
                    _numarLoc = value;
            }
        }

        public double _pretBaza;
        public double PretBaza { get { return _pretBaza; }
            set
            {
                if(value<=0)
                    throw new ArgumentOutOfRangeException("Pretul necorespunzator");
                _pretBaza = value;
            }
        }
        public Bilet(string numeFilm, int numarSala, TipFilm tipFilm, DateTime expiraLa, 
            Client client, int numarLoc, int pretBaza)
        {
            NumeFilm= numeFilm;
            NumarSala= numarSala;
            TipFilm TipFilm= tipFilm;
            DateTime ExpiraLa = expiraLa;
            Client Client = client;
            NumarLoc = numarLoc;
            PretBaza = pretBaza;
        }
        public virtual double CalculeazaPretFinal()
        {
            return PretBaza - GetReducere();
        }
        public virtual double GetReducere()
        {
            return 0;
        }
        public virtual bool EsteValid()
        {
            return ExpiraLa > DateTime.Now;
        }
    }
}
