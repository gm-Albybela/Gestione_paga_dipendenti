namespace GestioneAzienda
{
    public abstract class Dipendente
    {
        private string nome;
        private string cognome;
        private int oreGiornaliere;
        private int pagaOraria;

        protected Dipendente(string nome, string cognome, int oreGiornaliere, int pagaOraria)
        {
            this.nome = nome;
            this.cognome = cognome;
            this.oreGiornaliere = oreGiornaliere;
            this.pagaOraria = pagaOraria;
        }

        public string getNome()
        {
            return nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getCognome()
        {
            return cognome;
        }

        public void setCognome(string cognome)
        {
            this.cognome = cognome;
        }

        public int getOreGiornaliere()
        {
            return oreGiornaliere;
        }

        public void setOreGiornaliere(int oreGiornaliere)
        {
            this.oreGiornaliere = oreGiornaliere;
        }

        public int getPagaOraria()
        {
            return pagaOraria;
        }

        public void setPagaOraria(int pagaOraria)
        {
            this.pagaOraria = pagaOraria;
        }

        public void registraOre(int ore)
        {
            oreGiornaliere = oreGiornaliere + ore;
        }

        public virtual int calcolaPagaGiornaliera()
        {
            return oreGiornaliere * pagaOraria;
        }

        public abstract string getRuolo();

        public override string ToString()
        {
            return nome + " " + cognome + " (" + getRuolo() + ") - Ore: " + oreGiornaliere
                   + " - Prende: " + calcolaPagaGiornaliera() + " euro";
        }
    }
}
