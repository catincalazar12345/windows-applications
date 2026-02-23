using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace seminar2_paw
{
    public class Client
    {
        public string Nume { get; set; } //se poate apela cu = (setter)
        public string Prenume { get; set; }

        private string _email; //conventue de denumire
        public string Email { 
            get { return _email; }
            set { 
                if (value.Contains('@') && value.Contains('.')) _email = value;
                else
                    throw new ArgumentException("Adresa invalida");
            }
        }
        private string _telefon; //conventue de denumire
        public string Telefon
        {
            get { return _telefon; }
            set
            {
                if (value.Length != 10) 
                    throw new ArgumentException("Telefon invalid");
                _telefon = value;
            }
        }

        public Client (string nume, string prenume, string email, string telefon)
        {
            Nume = nume;
            Prenume = prenume;
            Email = email;
            Telefon = telefon;
        }

    }
}
