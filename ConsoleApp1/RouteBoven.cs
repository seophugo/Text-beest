using System;

namespace TekstAvontuur
{
    public class RouteBoven
    {
        public void Start()
        {
            Console.Clear();
            Game.PrintMetPauze("Je rent naar boven...");
            Game.PrintMetPauze("maar struikelt op de eerste trede.....");
            Game.PrintMetPauze("Hoe doe je dat?");
            Game.EindigSpel("Je hoofd slaat tegen de tweede trede.", 2);
        }
    }
}
