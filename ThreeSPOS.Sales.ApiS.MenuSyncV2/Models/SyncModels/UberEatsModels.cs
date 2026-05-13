using Newtonsoft.Json;
using System.Collections.Generic;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels
{
    public class UberEatsModel
    {
        public List<UberEatsMenu> Menus { get; set; }
        public List<UberEatsCategory> Categories { get; set; }
        public List<UberEatsItem> Items { get; set; }
        public List<UberEatsModifierGroup> Modifier_groups { get; set; }
        public UberEatsDisplayOptions Display_options { get; set; }
        public string Menu_type { get; set; } // "MENU_TYPE_FULFILLMENT_DELIVERY" "MENU_TYPE_FULFILLMENT_PICK_UP"
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? SyncBranchID { get; internal set; }
    }
    public class UberEatsMenu
    {
        public string Id { get; set; }
        public UberEatsMultiLanguageText Title { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UberEatsMultiLanguageText Subtitle { get; set; }
        public List<UberEatsServiceAvailability> Service_availability { get; set; }
        public List<string> Category_ids { get; set; }
    }

    public class UberEatsCategory
    {
        public string Id { get; set; }
        public UberEatsMultiLanguageText Title { get; set; }
        public UberEatsMultiLanguageText Subtitle { get; set; }
        public List<UberEatsMenuEntity> Entities { get; set; }
    }

    public class UberEatsItem
    {
        public string Id { get; set; }
        public string External_data { get; set; }
        public UberEatsMultiLanguageText Title { get; set; }
        public UberEatsMultiLanguageText Description { get; set; }
        public string Image_url { get; set; }
        public UberEatsPriceRules Price_info { get; set; }
        public UberEatsQuantityConstraintRules Quantity_info { get; set; }
        public UberEatsSuspensionRules Suspension_info { get; set; }
        public UberEatsModifierGroupsRules Modifier_group_ids { get; set; }
        public UberEatsTaxInfo Tax_info { get; set; }
        public UberEatsNutritionalInfo Nutritional_info { get; set; }
        public UberEatsDishInfo Dish_info { get; set; }
        public UberEatsVisibilityInfo Visibility_info { get; set; }
        public UberEatsTaxLabelsRuleSet Tax_label_info { get; set; }
        public UberEatsProductInfo Product_info { get; set; }
    }

    public class UberEatsModifierGroup
    {
        public string Id { get; set; }
        public string External_data { get; set; }
        public UberEatsMultiLanguageText Title { get; set; }
        public UberEatsQuantityConstraintRules Quantity_info { get; set; }
        public List<UberEatsMenuEntity> Modifier_options { get; set; }
        public string Display_type { get; set; } // “expanded” “collapsed”
    }

    public class UberEatsDisplayOptions
    {
        public bool Disable_item_instructions { get; set; }
    }
    public class UberEatsMenuEntity
    {
        public string Id { get; set; }
        public string Type { get; set; } // “ITEM” “MODIFIER_GROUP”

    }

    public class UberEatsPriceRules
    {
        public int Price { get; set; }
        public List<UberEatsPriceOverride> Overrides { get; set; }
    }

    public  class UberEatsQuantityConstraintRules
    {
        public UberEatsQuantityConstraint Quantity { get; set; }
        public List<UberEatsQuantityConstraintOverride> Overrides { get; set; }
    }

    public class UberEatsSuspensionRules
    {
        public UberEatsSuspension Suspension { get; set; }
        public List<UberEatsSuspensionOverride> Overrides { get; set; }
    }

    public class UberEatsModifierGroupsRules
    {
        public List<string> Ids { get; set; }
        public List<UberEatsModifierGroupsOverride> Overrides { get; set; }

    }

    public class UberEatsTaxInfo
    {
        public float? Tax_rate { get; set; } // 0.0 ≤ float ≤ 100.0
        public float? Vat_rate_percentage { get; set; } // 0.0 ≤ float ≤ 100.0
    }

    public class UberEatsNutritionalInfo
    {
        public UberEatsEnergyInfo Calories { get; set; }
        public UberEatsEnergyInfo Kilojoules { get; set; }
        public int number_of_servings { get; set; }

        //public UberEatsMeasurementInterval serving_size { get; set; }
    }
    public class UberEatsDishInfo
    {
        public UberEatsClassifications Classifications { get; set; }
    }

    public class UberEatsVisibilityInfo
    {
        public UberEatsVisibilityHours Hours { get; set; }
    }

    /*public class UberEatsMeasurementInterval
    {
        public UberEatsInterval interval { get; set; }
        public UberEatsUnit unit { get; set; }
    }

    public class UberEatsInterval
    {
        public int? lower { get; set; }
        public int? upper { get; set; }

    }

    public class UberEatsUnit
    {
        public string measurement_type { get; set; }
        public object weight { get; set; }
        public object volume { get; set; }

        public UberEatsCount count { get; set;}

    }

    public class UberEatsCount
    {
        public string unit_type { get; set; }
        public string custom_unit { get; set; }
    }*/

    public class UberEatsClassifications
    {
        public bool Can_serve_alone { get; set; }
        public bool Is_vegetarian { get; set; }
        public int Alcoholic_items { get; set; }
        public UberEatsDietaryLabelInfo Dietary_label_info { get; set; }
    }

    public class UberEatsDietaryLabelInfo
    {
        public List<string> Labels { get; set; } //"VEGAN" "VEGETARIAN" "GLUTEN_FREE"
    }

    public class UberEatsTaxLabelsRuleSet
    {
        public UberEatsTaxLabelsInfo Default_value { get; set; }
    }

    public class UberEatsProductInfo
    {
        public int Target_market { get; set; } // arget market for the product. Values could be ISO 3166 Numeric code: https://en.wikipedia.org/wiki/ISO_3166-1. In addition value 1 for Global and 97 for European Union.
        public string Gtin { get; set; }
        public string Plu { get; set; }
        public string Merchant_id { get; set; } // If product doesn’t have gtin or plu, item can be identified using merchant’s internal id.
    }
    public class UberEatsSuspension
    {
        public long Suspend_until { get; set; }
        public string  Reason { get; set; }
    }

    public class UberEatsSuspensionOverride
    {
        public string Context_type { get; set; } // “MENU” “ITEM” “MODIFIER_GROUP”
        public string Context_value { get; set; }
        public UberEatsSuspension Suspension { get; set; }
    }

    public class UberEatsPriceOverride
    {
        public string Context_type { get; set; } // “MENU” “ITEM” “MODIFIER_GROUP”
        public string Context_value { get; set; }
        public int Price { get; set; }
    }

    public class UberEatsQuantityConstraint
    {
        public int? Min_permitted { get; set; }
        public int? Max_permitted { get; set; }
        public int? Default_quantity { get; set; }
        public int? Charge_above { get; set; }
        public int? Refund_under { get; set; }
        public int? Min_permitted_unique { get; set; }
        public int? Max_permitted_unique { get; set; }
    }

    public class UberEatsQuantityConstraintOverride
    {
        public string Context_type { get; set; } // “MENU” “ITEM” “MODIFIER_GROUP”
        public string Context_value { get; set; }
        public UberEatsQuantityConstraint Quantity { get; set; }
    }

    public class UberEatsModifierGroupsOverride
    {
        public string Context_type { get; set; } // “MENU” “ITEM” “MODIFIER_GROUP”
        public string Context_value { get; set; }
        public List<string> Ids { get; set; }
    }

    public class UberEatsEnergyInfo
    {
        public int? Lower_range { get; set; }
        public int? Upper_range { get; set; }
        // “single_item”: takes the value of lower_range as is (e.g. “10”)
        // “double_items”: takes both lower_range and upper_range(e.g. “10/20”)
        // “additive_item”: takes the value of lower_range and prepends a plus(e.g. “+10”)
        // “multiple_items”: takes the value of lower_range and upper_range as a range(e.g. “10-20)
        public string Display_type { get; set; }
    }

    public class UberEatsServiceAvailability
    {
        public string Day_of_week { get; set; } //“monday” “tuesday” “wednesday” “thursday” “friday” “saturday” “sunday”
        public List<UberEatsTimePeriod> Time_periods { get; set; }
    }
    public class UberEatsVisibilityHours
    {
        public string Start_date { get; set; } // An ISO 8601 formatted date string specifying the start of the period when an item should be visible. For example 2019-12-29. Omitting this value means current day.
        public string End_date { get; set; } // An ISO 8601 formatted date string specifying the end of the period when an item should be visible. For example 2019-12-30. Omitting this value means end of time.
        public UberEatsHoursOfWeek Hours_of_week { get; set; }
    }
    public class UberEatsHoursOfWeek
    {
        public string Day_of_week { get; set; } //“monday” “tuesday” “wednesday” “thursday” “friday” “saturday” “sunday”
        public List<UberEatsTimePeriod> Time_periods { get; set; }
    }
    public class UberEatsTimePeriod
    {
        public string Start_time { get; set; }
        public string end_time { get; set; }
    }

    public class UberEatsTaxLabelsInfo
    {
        public List<string> labels { get;  set; } // “CAT_PREPACKAGED_FOOD”, “CAT_SNACK”, “TEMP_UNHEATED”
        public string source { get; set; } ="MANUAL";
    }

    public class UberEatsMultiLanguageText
    {
        public UberEatsTranslation Translations { get; set; }
    }

    public class UberEatsTranslation
    {
        public string En_us { get; set; }
    }

    public class UberEatsItemAvailabilty
    {
        public UberEatsSuspensionRules suspension_info { set; get; }
        public UberEatsPriceRules PriceRules { get; set; }
        public string Menu_type { get; set; }
        public UberEatsProductInfo ProductInfo { get; set; }
        public long? SyncBranchID { get; internal set; }
        public string ItemID { get; internal set; }
    }

}
