using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneHotel
{
    public class Servizio
    {
        public string Descrizione { get; set; }
        public double Prezzo { get; set; }
        public string Unita { get; set; } 
    }

    public class ServizioPrenotato
    {
        public DateTime Data { get; set; }
        public int Quantita { get; set; }
        public double PrezzoApplicato { get; set; }
        public Servizio ServizioDettaglio { get; set; }

        public double TotaleServizio
        {
            get { return PrezzoApplicato * Quantita; }
        }
    }
}

