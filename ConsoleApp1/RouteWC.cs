using System;

namespace TekstAvontuur
{
    public class RouteWC
    {
        public void Start()
        {
            Console.Clear();
            Game.PrintMetPauze("Je opent de wc-deur voorzichtig...");
            Game.PrintMetPauze("Je ziet een vieze wc, een raam dat op een kier staat en een oude kast.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Gebruik de wc");
            Game.PrintMetPauze("2. Kijk door het raam");
            Game.PrintMetPauze("3. Open de kast");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    GebruikWC();
                    break;
                case "2":
                    KijkRaam();
                    break;
                case "3":
                    OpenKast();
                    break;
                default:
                    Start();
                    break;
            }
        }

        private void GebruikWC()
        {
            Console.Clear();
            Game.PrintMetPauze("Je gaat op de wc zitten... maar hoort ineens gekraak onder je voeten.");
            Game.PrintMetPauze("De wc-bril breekt en je valt door het gat!");
            Game.EindigSpel("Je stort naar beneden en breekt iets zeer belangrijks... einde.", 3);
        }

        private void KijkRaam()
        {
            Console.Clear();
            Game.PrintMetPauze("Je kijkt voorzichtig door het raam.");
            Game.PrintMetPauze("Er zit een vreemde vogel op de vensterbank die je aanstaart.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Aai de vogel");
            Game.PrintMetPauze("2. Maak een foto");
            Game.PrintMetPauze("3. Sluit het raam snel");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    Console.Clear();
                    Game.EindigSpel("De vogel blijkt een demon in vermomming. Je wordt verslonden!", 5);
                    break;
                case "2":
                    Console.Clear();
                    Game.EindigSpel("Je maakt een foto en het licht flikkert... misschien niet zo slim.", 7);
                    break;
                case "3":
                    Console.Clear();
                    Game.EindigSpel("Je sluit het raam net op tijd. Rust keert terug.", 9);
                    break;
                default:
                    KijkRaam();
                    break;
            }
        }

        private void OpenKast()
        {
            Console.Clear();
            Game.PrintMetPauze("Je opent de oude kast en ziet een doos met iets glinsterends.");
            Game.PrintMetPauze("Wat doe je?");
            Game.PrintMetPauze("1. Pak het glinsterende voorwerp");
            Game.PrintMetPauze("2. Laat de doos dicht en sluit de kast");

            string keuze = Console.ReadLine();
            switch (keuze)
            {
                case "1":
                    Console.Clear();
                    Game.EindigSpel("Het was een vervloekt sieraad. Je voelt je wegzakken... einde.", 11);
                    break;
                case "2":
                    Console.Clear();
                    Game.EindigSpel("Je kiest het veilige pad en verlaat de kast. Voor nu ben je veilig.", 14);
                    break;
                default:
                    OpenKast();
                    break;
            }
        }
    }
}
