using GrabAndBonkV2.Factories.UiFactory.Interfaces;
using GrabAndBonkV2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrabAndBonkV2.Factories.UiFactory.Classes
{
    public class UIFactoryHandler
    {
        public static IFactory Initialzize(int navCounter, ListViewNumbersModel[] listViews)
        {
            return navCounter switch
            {
                1 => new WeaponFactory(listViews[0]),
                2 => new ItemFactory(listViews[1]),
                3 => new TomeFactory(listViews[2]),
                4 => new MiscFactory(listViews[3]),
                _ => throw new NotImplementedException(),
            };
        }
    }
}
