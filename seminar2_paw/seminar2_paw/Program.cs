using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace seminar2_paw
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Client c = new Client("Vilcea", "Lucian", "lucian.vilcea@ie.ase.ro", "4628361825");
            }
            catch(Exception e)//findca toate deriva din exception, le prind pe toate
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
