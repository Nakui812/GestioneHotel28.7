using System;
using GestioneHotel;


class Program
    {
        static GestoreHotel hotel = new GestoreHotel();

        static void Main(string[] args)
        {
            bool continua = true;

            while (continua)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIONALE HOTEL ===");
                Console.WriteLine("1. Inserisci Nuova Prenotazione");
                Console.WriteLine("2. Cerca per Numero e Anno");
                Console.WriteLine("3. Cerca per Cognome Cliente");
                Console.WriteLine("4. Esci");
                Console.Write("\nScegli un'opzione: ");

                string scelta = Console.ReadLine();

                switch (scelta)
                {
                    case "1":
                        NuovaPrenotazione();
                        break;
                    case "2":
                        RicercaPerNumero();
                        break;
                    case "3":
                        RicercaPerCognome();
                        break;
                    case "4":
                        continua = false;
                        break;
                    default:
                        Console.WriteLine("Opzione non valida. Premi un tasto...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void NuovaPrenotazione()
        {
            Console.Clear();
            Console.WriteLine("--- INSERIMENTO NUOVA PRENOTAZIONE ---");

            Prenotazione p = new Prenotazione();
            p.Cliente = new Cliente();
            p.Camera = new Camera();

            // Dati Cliente
            Console.Write("Cognome Cliente: ");
            p.Cliente.Cognome = Console.ReadLine();
            Console.Write("Nome Cliente: ");
            p.Cliente.Nome = Console.ReadLine();

            // Dati Camera
            Console.Write("Numero Camera: ");
            p.Camera.Numero = int.Parse(Console.ReadLine());
            Console.Write("Tipologia (Singola/Doppia): ");
            p.Camera.Tipologia = Console.ReadLine();

            // Dati Prenotazione
            Console.Write("Numero Progressivo Prenotazione: ");
            p.NumeroProgressivo = int.Parse(Console.ReadLine());
            Console.Write("Anno: ");
            p.Anno = int.Parse(Console.ReadLine());

            Console.Write("Data Inizio (gg/mm/aaaa): ");
            p.Dal = DateTime.Parse(Console.ReadLine());
            Console.Write("Data Fine (gg/mm/aaaa): ");
            p.Al = DateTime.Parse(Console.ReadLine());

            Console.Write("Tariffa Giornaliera (€): ");
            p.TariffaApplicata = double.Parse(Console.ReadLine());
            Console.Write("Caparra Versata (€): ");
            p.Caparra = double.Parse(Console.ReadLine());

            p.DataPrenotazione = DateTime.Now;

            hotel.InserisciPrenotazione(p);
            Console.WriteLine("\nPrenotazione inserita con successo! Premi un tasto...");
            Console.ReadKey();
        }

        static void RicercaPerNumero()
        {
            Console.Clear();
            Console.WriteLine("--- RICERCA PER NUMERO E ANNO ---");
            Console.Write("Inserisci Numero: ");
            int num = int.Parse(Console.ReadLine());
            Console.Write("Inserisci Anno: ");
            int anno = int.Parse(Console.ReadLine());

            Prenotazione trovata = hotel.CercaPerNumero(num, anno);

            if (trovata != null)
                MostraDettagli(trovata);
            else
                Console.WriteLine("Nessuna prenotazione trovata.");

            Console.ReadKey(); // Attende input prima di tornare al menu
    }

        static void RicercaPerCognome()
        {
            Console.Clear();
            Console.WriteLine("--- RICERCA PER COGNOME ---");
            Console.Write("Inserisci il cognome da cercare: ");
            string cognome = Console.ReadLine();

            List<Prenotazione> risultati = hotel.CercaPerCliente(cognome);

            if (risultati.Count > 0)
            {
                foreach (var p in risultati)
                {
                    MostraDettagli(p);
                    Console.WriteLine("------------------------");
                }
            }
            else
            {
                Console.WriteLine("Nessun cliente trovato con questo cognome.");
            }
            Console.ReadKey();
        }

        static void MostraDettagli(Prenotazione p)
        {
            Console.WriteLine("\n>> PRENOTAZIONE TROVATA <<");
            Console.WriteLine("Cliente: " + p.Cliente.Cognome + " " + p.Cliente.Nome);
            Console.WriteLine("Camera: " + p.Camera.Numero + " - Giorni: " + p.GiorniSoggiorno);
            Console.WriteLine("Totale Soggiorno: " + p.TotaleSoggiorno + " €");
            Console.WriteLine("Saldo da pagare: " + p.SaldoFinale + " €");
        }
    }
