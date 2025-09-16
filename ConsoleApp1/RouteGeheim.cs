using System;

namespace TekstAvontuur
{
    public class RouteGeheim
    {
        public void Start()
        {
            Console.Clear();
            Game.PrintMetPauze("Je vindt een verborgen deur achter een boekenkast.");
            Game.PrintMetPauze("De deur kraakt open en een koude wind blaast je tegemoet.");
            Game.PrintMetPauze("Je stapt naar binnen en de deur valt met een klap dicht.");
            Game.PrintMetPauze("Het lijkt een eindeloze gang, met alleen jouw ademhaling als gezelschap.");
            Game.EindigSpel("Je bent verloren in het niets. Niet elke deur is een uitweg.", 15);
        }
    }
}
