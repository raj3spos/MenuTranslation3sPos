using Newtonsoft.Json;
using System.Collections.Generic;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels
{
    public class DeliverooModel
    {
        public string Name { get; set; }
        public DeliverooMenu Menu { get; set; }
        public List<string> Site_ids { get; set; }

        [JsonIgnore]
        public int MenusHash { get; set; }
    }

    public class DeliverooModifierName
    {
        public string En { get; set; }
    }

    public class DeliverooMealtimeDescription
    {
        public string En { get; set; }
    }

    public class DeliverooMealtimeSeoDescription
    {
        public string En { get; set; }
    }

    public class DeliverooMealtimeImage
    {
        public string Url { get; set; }
    }

    public class DeliverooMealtime
    {
        public string Id { get; set; }
        public DeliverooModifierName Name { get; set; }
        public DeliverooMealtimeDescription Description { get; set; }
        public DeliverooMealtimeSeoDescription Seo_description { get; set; }
        public DeliverooMealtimeImage Image { get; set; }
        public List<string> Category_ids { get; set; }

        public List<DeliverooSchedule> Schedule { get; set; }
    }


    public class DeliverooSchedule
    {
        public int day_of_week { get; set; }
        public List<DeliverooTimePeriod> time_periods { get; set; }
    }

    public class DeliverooTimePeriod
    {
        public string start { get; set; }
        public string end { get; set; }
    }

    public class DeliverooCategory
    {
        public string Id { get; set; }
        public DeliverooModifierName Name { get; set; }
        public DeliverooMealtimeDescription Description { get; set; }
        public List<string> Item_ids { get; set; }
    }

    public class DelverooItemPriceInfoOverride
    {
        public string Type { get; set; }
        public string Id { get; set; }
        public int Price { get; set; }
    }

    public class DelverooItemPriceInfo
    {
        public int Price { get; set; }
        public List<DelverooItemPriceInfoOverride> Overrides { get; set; }
    }

    public class DeliverooEnergyKcal
    {
        public int? Low { get; set; }
        public int? High { get; set; }
    }

    public class DeliverooNutritionalInfo
    {
        public DeliverooEnergyKcal Energy_kcal { get; set; }

        public int number_of_servings { get; set; }
    }

    public class DelverooItem
    {
        public string Id { get; set; }
        public DeliverooModifierName Name { get; set; }
        public DeliverooMealtimeDescription Description { get; set; }
        public DelverooItemPriceInfo Price_info { get; set; }
        public string Plu { get; set; }
        public DeliverooMealtimeImage Image { get; set; }
        public double Tax_rate { get; set; }
        public List<string> Modifier_ids { get; set; }
        public List<string> Allergies { get; set; }
        public DeliverooNutritionalInfo Nutritional_info { get; set; }
        public bool Contains_alcohol { get; set; }
        public string Operational_name { get; set; }

        public List<string> Diets { get; set; }
        public string Type { get; set; }
        
        [JsonIgnore]
        public int? party_size { get; set; }

        public List<string> classifications { get; set; }
    }

    public class DeliverooModifier
    {
        public string Id { get; set; }
        public DeliverooModifierName Name { get; set; }
        public DeliverooMealtimeDescription Description { get; set; }
        public int Min_selection { get; set; }
        public int Max_selection { get; set; }
        public bool Repeatable { get; set; }
        public List<string> Item_ids { get; set; }
        public string Type { get; set; }
    }

    public class DeliverooMenu
    {
        public List<DeliverooMealtime> Mealtimes { get; set; }
        public List<DeliverooCategory> Categories { get; set; }
        public List<DelverooItem> Items { get; set; }
        public List<DeliverooModifier> Modifiers { get; set; }
    }

    public class DeliverooItemAvailabilty
    {
        //public List<string> Unavailable_ids { set; get; }
        //public List<string> Hidden_ids { set; get; }

        public List<DeliverooItemAvailabiltyItem> item_unavailabilities { get; set; }
 
        public long ContextID { get; internal set; }
    }

    public class DeliverooItemAvailabiltyItem
    {
        public string item_id { get; set; }
        public string status { get; set; }
    }

    public class DeliverroItemAvailabilitiesGet
    {
        public List<string> unavailable_ids { get; set; }
        public List<string> hidden_ids { get; set; }
        

    }
    public class DeliverooBrandId
    {
        public string Id { get; set; }         
        public List<string> brand_id { get; set; }  
    }
}
