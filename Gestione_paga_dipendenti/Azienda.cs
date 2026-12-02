using System.Collections.Generic;

namespace GestioneAzienda
{
    public class Azienda
    {
        private readonly string nome;
        private readonly List<Dipendente> dipendenti = new List<Dipendente>();

        public Azienda(string nome)
        {
            this.nome = nome;
        }

        public string getNome()
        {
            return nome;
        }

        public IReadOnlyList<Dipendente> getDipendenti()
        {
            return dipendenti.AsReadOnly();
        }

        public void addDipendente(Dipendente dipendente)
        {
            dipendenti.Add(dipendente);
        }

        public int calcolaCostoTotaleGiornaliero()
        {
            int totale = 0;
            foreach (Dipendente dipendente in dipendenti)
            {
                totale = totale + dipendente.calcolaPagaGiornaliera();
            }
            return totale;
        }

        public override string ToString()
        {
            return nome;
        }
    }
}
