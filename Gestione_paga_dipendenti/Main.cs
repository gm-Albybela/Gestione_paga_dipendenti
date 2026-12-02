using System;

namespace GestioneAzienda
{
    public class Program
    {
        static void Main(string[] args)
        {
            Azienda azienda = new Azienda("Belardinelli SRL)");
            azienda.addDipendente(new Operaio("Alberto", "Belardinelli"));
            azienda.addDipendente(new CapoTurno("Francesco", "Adriani"));
            azienda.addDipendente(new CapoArea("Gianluigi", "Buffon"));

            Console.WriteLine("Azienda: " + azienda);
            foreach (Dipendente dipendente in azienda.getDipendenti())
            {
                Console.WriteLine(dipendente);
            }
            Console.WriteLine("Costo totale giornaliero dipendenti: " + azienda.calcolaCostoTotaleGiornaliero() + " euro");
        }
    }
}
