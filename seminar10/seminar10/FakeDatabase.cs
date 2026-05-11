using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace seminar10
{
    public static class FakeDatabase
    {
        public static List<IntrareJurnal> Intrari = new List<IntrareJurnal>() { 
            new IntrareJurnal()
            {
                Data=DateTime.Now,
                Titlu="Am castigat o competitie",
                Continut="Ma simt foarte mandra!!",
                Dispozitie=Dispozitie.Fericit,
                EstePrivata=false
            },
            new IntrareJurnal()
            {
                Data=DateTime.Now.AddDays(-1),
                Titlu="Am cazut la volei",
                Continut="Ma doare :(",
                Dispozitie=Dispozitie.Trist,
                EstePrivata=true
            }
        };

    }
}
