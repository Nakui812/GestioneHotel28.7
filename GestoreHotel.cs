using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneHotel
{
    using System;
    using System.Collections.Generic;

    public class GestoreHotel
    {
        // lista che conterrà tutte le prenotazioni
        private List<Prenotazione> elenco = new List<Prenotazione>();

        
        public void InserisciPrenotazione(Prenotazione p)
        {
            elenco.Add(p);
        }

        // Ricerca per Numero e Anno 
        public Prenotazione CercaPerNumero(int numero, int anno)
        {
            foreach (Prenotazione p in elenco)
            {
                if (p.NumeroProgressivo == numero && p.Anno == anno)
                {
                    return p;
                }
            }
            return null;
        }

        // Ricerca per Cliente 
        public List<Prenotazione> CercaPerCliente(string cognome)
        {
            List<Prenotazione> trovate = new List<Prenotazione>();
            foreach (Prenotazione p in elenco)
            {
                if (p.Cliente != null && p.Cliente.Cognome != null)
                {
                    if (p.Cliente.Cognome.ToLower().Contains(cognome.ToLower()))
                    {
                        trovate.Add(p);
                    }
                }
            }
            return trovate;
        }

        // Ricerca per Data 
        public List<Prenotazione> CercaPerData(DateTime data)
        {
            List<Prenotazione> trovate = new List<Prenotazione>();
            foreach (Prenotazione p in elenco)
            {
                if (p.DataPrenotazione.Date == data.Date)
                {
                    trovate.Add(p);
                }
            }
            return trovate;
        }
    }
}