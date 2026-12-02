namespace GestioneAzienda
{
    public class CapoArea : Dipendente
    {
        public CapoArea(string nome, string cognome) : base(nome, cognome, 6, 22)
        {
        }

        public override string getRuolo()
        {
            return "CapoArea";
        }
    }
}