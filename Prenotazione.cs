using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneHotel
{
        public class Prenotazione
        {
            public int NumeroProgressivo { get; set; }
            public int Anno { get; set; }
            public DateTime DataPrenotazione { get; set; }
            public DateTime Dal { get; set; }
            public DateTime Al { get; set; }
            public double Caparra { get; set; }
            public double TariffaApplicata { get; set; }
            public string? Trattamento { get; set; }

            public Cliente Cliente { get; set; }
            public Camera Camera { get; set; }
            public List<ServizioPrenotato> ServiziAggiuntivi { get; set; } = new List<ServizioPrenotato>();

            // Calcoli
            public int GiorniSoggiorno
            {
                get { return (Al - Dal).Days; }
            }
            public double TotaleSoggiorno
            {
                get
                {
                    int giorni = GiorniSoggiorno;
                    if (giorni <= 0) giorni = 1; // Minimo un giorno
                    return TariffaApplicata * giorni;
                }
            }
           public double TotaleServizi
            {
                get
                {
                    double somma = 0;
                    foreach (var s in ServiziAggiuntivi)
                    {
                        somma += s.TotaleServizio;
                    }
                    return somma;
                }
            }
            public double CostoTotale
            {
                get { return TotaleSoggiorno + TotaleServizi; }
            }
            public double SaldoFinale
            {
                get { return CostoTotale - Caparra; }
            }
        }
    }
