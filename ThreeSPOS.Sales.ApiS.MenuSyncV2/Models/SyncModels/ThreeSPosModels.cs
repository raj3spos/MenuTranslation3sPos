using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels
{
    public class ThreeSPosModel
    {
        public List<ThreeSPosMenu> Menus { get; set; }

        [JsonIgnore]
        public int MenusHash { get; set; }
        public List<string> Restaurants { get; set; }
    }

    public class ThreeSPosMenu
    {
        public string Name { get; set; }
        public string ID { get; set; }
        public string Type { get; set; }
        public ThreeSPosAvailability Availability { get; set; }
        public List<ThreeSPosCategory> Categories { get; set; }
    }

    public class ThreeSPosAvailability
    {
        public List<ThreeSPosOpeningTime> Monday { get; set; }
        public List<ThreeSPosOpeningTime> Tuesday { get; set; }
        public List<ThreeSPosOpeningTime> Wednesday { get; set; }
        public List<ThreeSPosOpeningTime> Thursday { get; set; }
        public List<ThreeSPosOpeningTime> Friday { get; set; }
        public List<ThreeSPosOpeningTime> Saturday { get; set; }
        public List<ThreeSPosOpeningTime> Sunday { get; set; }
    }

    public class ThreeSPosOpeningTime
    {

        public TimeSpan? From { get; set; }
        public TimeSpan? To { get; set; }
    }

    public class ThreeSPosModifierOption
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PLU { get; set; }
        public List<ThreeSPosItemModifier> Modifiers { get; set; }
        //public List<object> Includes { get; set; }
        public int Price { get; set; }
        //public List<object> Ingredients { get; set; }

        public string ItemID { get; set; }
        public List<ThreeSPosImage> Images { get; set; }
        public bool IsAlcoholic { get; set; }
        public ThreeSPosNutritionalInfo NutritionalInfo { get; set; }
        public int Servings { get; set; }
    }

    //public class ThreeSPosPick
    //{
    //    public bool AllowMultiple { get; set; }
    //    public int Exactly { get; set; }
    //}

    public class ThreeSPosItemModifier
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ThreeSPosModifierOption> Options { get; set; }
        public bool AllowMultiple { get; set; }
        public int Exactly { get; set; }
    }

    public class ThreeSPosItem
    {
        public string Name { get; set; }
        public string Description { get; set; }


        public string PLU { get; set; }

        public List<ThreeSPosItemModifier> Modifiers { get; set; }

        //public List<object> Includes { get; set; }
        public int Price { get; set; }

        //public List<object> Ingredients { get; set; }
        public string ItemID { get; set; }
        public List<ThreeSPosImage> Images { get; set; }
        public bool IsAlcoholic { get; set; }
        public ThreeSPosNutritionalInfo NutritionalInfo { get; set; }
        public int Servings { get; set; }
    }

    public class ThreeSPosNutritionalInfo
    {
        public int kcal { get; set; }
        public int kj { get; set; }
    }

    public class ThreeSPosCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ThreeSPosItem> Items { get; set; }
    }

    public class ThreeSPosItemAvailability
    {
        public string restaurant { get; set; }

        public List<string> plus { get; set; }

        public bool isavailable { get; set; }
        [JsonIgnore]
        public int LgcyLocationID { get; set; }

    }

    public class ThreeSPosImage
    {
        public string Url { get; set; }
    }
}
