namespace GestioneAzienda
{
    public class Operaio : Dipendente
    {
        public Operaio(string nome, string cognome) : base(nome, cognome, 8, 12)
        {
        }

        public override string getRuolo()
        {
            return "Operaio";
        }
    }
}
