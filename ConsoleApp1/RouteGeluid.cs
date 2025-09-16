using System;

namespace TekstAvontuur
{
    public class RouteGeluid
    {
        public void Start()
        {
            Console.Clear();
            Game.PrintMetPauze("Je volgt het vreemde geluid en komt in een kamer met een oude piano en een kat die erop ligt.");
            Game.PrintMetPauze("De kat kijkt je strak aan, het geluid lijkt te stoppen als je dichtbij komt.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Aaien");
            Game.PrintMetPauze("2. Jaag de kat weg");
            Game.PrintMetPauze("3. Negeer de kat en loop naar een deur aan de andere kant");
            Game.PrintMetPauze("4. Zoek het raam dat je hoorde fluiten");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    AaiKat();
                    break;
                case "2":
                    JaagKatWeg();
                    break;
                case "3":
                    LoopNaarDeur();
                    break;
                default:
                    Start();
                    break;
            }
        }

        private void AaiKat()
        {
            Console.Clear();
            Game.PrintMetPauze("De kat spint en wrijft tegen je been aan.");
            Game.PrintMetPauze("Plotseling verandert de kamer en zie je dat je in een andere dimensie bent.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Probeer de kat te volgen");
            Game.PrintMetPauze("2. Probeer terug te keren naar de piano");
            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    Console.Clear();
                    Game.PrintMetPauze("Je volgt de kat door een vreemd bos en uiteindelijk leidt hij je naar een poort.");
                    Game.EindigSpel("Je wordt gekroond tot Kattenkoning der Nacht. Raar, maar een soort overwinning!", 5);
                    break;
                case "2":
                    Console.Clear();
                    Game.PrintMetPauze("Je probeert terug te keren maar struikelt over iets onzichtbaars en valt.");
                    Game.EindigSpel("Je hoofd raakt iets hards. Het wordt zwart.", 6);
                    break;
                default:
                    AaiKat();
                    break;
            }
        }

        private void JaagKatWeg()
        {
            Console.Clear();
            Game.PrintMetPauze("De kat miauwt woedend en verdwijnt plotseling in een wolk van rook.");
            Game.PrintMetPauze("Je hoort gelach achter je, maar er is niemand te zien.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Zoek het geluid");
            Game.PrintMetPauze("2. Ga terug naar de piano en wacht");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    Console.Clear();
                    Game.EindigSpel("Je hebt de kat eenzaam laten voelen", 7);
                    break;
                case "2":
                    Console.Clear();
                    Game.PrintMetPauze("De kat verschijnt ineens op je schouder en fluistert iets in je oor.");
                    Game.PrintMetPauze("Je voelt je kalm en krijgt een vreemd gevoel van overwinning.");
                    Game.EindigSpel("Je wint op een heel rare manier... waarschijnlijk was het geluk.", 8);
                    break;
                default:
                    JaagKatWeg();
                    break;
            }
        }

        private void LoopNaarDeur()
        {
            Console.Clear();
            Game.PrintMetPauze("Je loopt naar de deur en probeert hem te openen, maar hij zit op slot.");
            Game.PrintMetPauze("Er ligt een sleutel op de grond vlakbij de piano.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Pak de sleutel en probeer de deur te openen");
            Game.PrintMetPauze("2. Negeer de sleutel en probeer de deur open te breken");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    Console.Clear();
                    Game.PrintMetPauze("De sleutel past perfect, je opent de deur en ziet een ladder naar beneden.");
                    Game.PrintMetPauze("Ga je naar beneden?");
                    Game.PrintMetPauze("1. Ja");
                    Game.PrintMetPauze("2. Nee, terug naar de piano");

                    string subkeuze = Console.ReadLine();
                    if (subkeuze == "1")
                    {
                        Console.Clear();
                        Game.EindigSpel("De ladder blijkt te gammel en breekt. Je valt hard.", 9);
                    }
                    else if (subkeuze == "2")
                    {
                        Console.Clear();
                        Game.EindigSpel("Terug bij de piano voel je iets onverwachts... je bent niet alleen.", 10);
                    }
                    else
                    {
                        LoopNaarDeur();
                    }
                    break;

                case "2":
                    Console.Clear();
                    Game.EindigSpel("Je breekt de deur niet open, maar het lawaai trekt iets aan... iets slechts.", 11);
                    break;

                default:
                    LoopNaarDeur();
                    break;
            }
        }
    }
}
