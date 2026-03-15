using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recap_sem2
{
    internal class Client
    {
        public string Nume { get; set; }
        public string Prenume { get; set; }
        private string _email;
        public string Email { 
            get
            {
                return _email;
            }
            set
            {
                if (value.Contains("@") && value.Contains("."))
                    _email = value;
                else
                    throw new ArgumentException("Adresa invalida");
            }
        }
        private string _telefon;
        public string Telefon
        {
            get     
            {
                return _telefon;
            }
            set
            {
                if (value.Length==10)
                    _telefon = value;
                else
                    throw new ArgumentException("Numar invalid");
            }
        }
        public Client(string nume, string prenume, string email, string telefon)
        {
            Nume = nume;
            Prenume = prenume;
            Email = email;
            Telefon = telefon;
        }

    }
}
