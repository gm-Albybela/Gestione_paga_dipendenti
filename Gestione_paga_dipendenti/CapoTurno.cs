namespace GestioneAzienda
{
    public class CapoTurno : Dipendente
    {
        public CapoTurno(string nome, string cognome) : base(nome, cognome, 8, 16)
        {
        }

        public override string getRuolo()
        {
            return "CapoTurno";
        }
    }
}
