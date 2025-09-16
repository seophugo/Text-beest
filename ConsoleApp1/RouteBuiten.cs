using System;

namespace TekstAvontuur
{
    public class RouteBuiten
    {
        public void Start()
        {
            Console.Clear();
            Game.PrintMetPauze("Je stapt buiten en ziet een donkere tuin en een vervallen schuur.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Loop naar de tuin");
            Game.PrintMetPauze("2. Ga naar de schuur");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    LoopTuin();
                    break;
                case "2":
                    GaNaarSchuur();
                    break;
                default:
                    Start();
                    break;
            }
        }

        private void LoopTuin()
        {
            Console.Clear();
            Game.PrintMetPauze("In de tuin hoor je iets ritselen in de struiken...");
            Game.EindigSpel("Een struik blijkt een giftige slang. Je bent gebeten!", 13);
        }

        private void GaNaarSchuur()
        {
            Console.Clear();
            Game.PrintMetPauze("Je gaat naar de schuur en vindt een oud werktuig.");
            Game.EindigSpel("Het werktuig trilt en ontploft bijna. Je rent weg, geschrokken maar ongedeerd.", 12);
        }
    }
}
