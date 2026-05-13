using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Policy;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels
{
    public class JustEatModel
    {
        public List<JustEatMenu> Menus { get; set; }

        [JsonIgnore]
        public int MenusHash { get; set; }
        public List<string> Restaurants { get; set; }
    }

    public class JustEatMenu
    {
        public string Name { get; set; }
        public string Reference { get; set; }
        public string Type { get; set; }
        public JustEatAvailability Availability { get; set; }
        public List<JustEatCategory> Categories { get; set; }
    }

    public class JustEatAvailability
    {
        public List<string> Monday { get; set; }
        public List<string> Tuesday { get; set; }
        public List<string> Wednesday { get; set; }
        public List<string> Thursday { get; set; }
        public List<string> Friday { get; set; }
        public List<string> Saturday { get; set; }
        public List<string> Sunday { get; set; }
    }

    public class JustEatModifierOption
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Plu { get; set; }
        public List<JustEatItemModifier> Modifiers { get; set; }
        public List<object> Includes { get; set; }
        public int Price { get; set; }
        public List<object> Ingredients { get; set; }
        public string Reference { get; set; }
        public List<object> Gallery { get; set; }
        public bool Is_alcoholic { get; set; }
        public JustEatNutritionalInfo nutritional_info { get; set; }
        public int Servings { get; set; }
    }

    public class JustEatPick
    {
        public bool Pick_same_option { get; set; }
        public int Exactly { get; set; }
    }

    public class JustEatItemModifier
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<JustEatModifierOption> Options { get; set; }
        public JustEatPick Pick { get; set; }
    }

    public class JustEatItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Plu { get; set; }
        public List<JustEatItemModifier> Modifiers { get; set; }
        public List<object> Includes { get; set; }
        public int Price { get; set; }
        public List<object> Ingredients { get; set; }
        public string Reference { get; set; }
        public List<JustEatGallery> Gallery { get; set; }
        public bool Is_alcoholic { get; set; }
        public JustEatNutritionalInfo nutritional_info { get; set; }
        public int Servings { get; set; }
    }

    public class JustEatNutritionalInfo
    {
        public int kcal { get; set; }
        public int kj { get; set; }
    }

    public class JustEatCategory
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<JustEatItem> Items { get; set; }
    }

    public class JustEatItemAvailability
    {
        public string Restaurant { get; set; }

        public List<string> ItemReferences { get; set; }

        public string Event { get; set; }

        public DateTime HappenedAt { get; set; }

        [JsonIgnore]
        public int LgcyLocationID { get; set; }
    }
  
    public class JustEatGallery
    {
        public string Url { get; set; }
    }

}
