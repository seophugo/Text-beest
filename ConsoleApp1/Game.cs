using System;
using System.Threading;

namespace TekstAvontuur
{
    public static class Game
    {
        public static void PrintMetPauze(string tekst, int pauzeMs = 2000)
        {
            Console.WriteLine(tekst);
            Thread.Sleep(pauzeMs);
        }

        public static void StartSpel()
        {
            Console.Clear();
            Console.WriteLine("Je wordt wakker in een verlaten huis...");
            PrintMetPauze("Wat ga je doen?");

            PrintMetPauze("1. Ga naar buiten");
            PrintMetPauze("2. Ren direct naar boven");
            PrintMetPauze("3. Loop richting het geluid");
            PrintMetPauze("4. Ga naar de wc");
            PrintMetPauze("5. Zoek naar geheime deuren (alleen als je durft)");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    new RouteBuiten().Start();
                    break;
                case "2":
                    new RouteBoven().Start();
                    break;
                case "3":
                    new RouteGeluid().Start();
                    break;
                case "4":
                    new RouteWC().Start();
                    break;
                case "5":
                    new RouteGeheim().Start();
                    break;
                default:
                    StartSpel();
                    break;
            }
        }

        public static void EindigSpel(string eindeTekst, int eindeNummer)
        {
            Console.WriteLine();
            Console.WriteLine($"EINDE #{eindeNummer}: {eindeTekst}");
            Console.WriteLine();
            PrintMetPauze("Wat wil je nu doen?");
            PrintMetPauze("1. Opnieuw proberen?");
            PrintMetPauze("2. Krijg een hint naar dit einde");
            PrintMetPauze("3. Opgeven");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    StartSpel();
                    break;
                case "2":
                    GeefFakeHint();
                    break;
                case "3":
                    Console.Clear();
                    PrintMetPauze("Je kiest het zwijgen. Misschien is dat het slimste wat je kon doen.", 2000);
                    Environment.Exit(0);
                    break;
                default:
                    EindigSpel(eindeTekst, eindeNummer);
                    break;
            }
        }

        private static void GeefFakeHint()
        {
            Console.Clear();
            PrintMetPauze("Een hint? Je denkt dat dat gaat helpen?");
            PrintMetPauze("Luister, soms is de beste hint gewoon... je gevoel negeren en weer beginnen.");
            PrintMetPauze("Succes, of niet. Jij bepaalt.");
            PrintMetPauze("\nDruk op een toets om het nog eens te proberen...");
            Console.ReadKey();
            StartSpel();
        }
    }
}
