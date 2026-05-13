using System.ComponentModel;

namespace MenuTransaction3sPos.Models
{

        public class Category
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public List<Item> Items { get; set; }
            public int Position { get; set; }
            public object Colour { get; set; }
            public bool Enabled { get; set; }

            public string TranslationText { get; set; } //New Property
            public string TranslationLanguage { get; set; }//New Property
    }

        public class CoverChargeItem
        {
            public Item CoverItemInfo { get; set; }
        }

        public class CoverChargePeriod
        {
            public string StartAt { get; set; }
            public string EndAt { get; set; }
        }

        public class Currency
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Code { get; set; }
            public string Symbol { get; set; }
            public int Number { get; set; }
        }

        public class DepositItem
        {
            public Item DepositItemInfo { get; set; }
        }

        public class Gallery
        {
            public string Url { get; set; }
        }

        public class HiddenInOrderType
        {
            public int SalesChannelID { get; set; }
            public int ServiceModeID { get; set; }
        }

        public class InGroupPrice
        {
            public int PricePointID { get; set; }
            public double Price { get; set; }
        }

        public class Item
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Plu { get; set; }
            public List<Modifier> Modifiers { get; set; }
            public object Includes { get; set; }
            public List<Prices> Prices { get; set; }
            public List<InGroupPrice> InGroupPrices { get; set; }
            public object Ingredients { get; set; }
            public object Reference { get; set; }
            public List<Gallery> Gallery { get; set; }
            public object Colour { get; set; }
            public bool Enabled { get; set; }
            public bool ApplyServiceCharge { get; set; }
            public List<VatRate> VatRates { get; set; }
            public List<Mapping> Mappings { get; set; }
            public List<int> HiddenInOutletIDs { get; set; }
            public List<HiddenInOrderType> HiddenInOrderTypes { get; set; }

        //new properties
        public bool IsAlcoholic { get; set; }
        public int? Servings { get; set; }
        public int? Kcal { get; set; }
        public int? Kj { get; set; }
        public bool IsBundle { get; set; } = false;
        public bool HFSS { get; set; } // High in Fat, Salt, Sugar
        public string TranslationText { get; set; }
        public string TranslationLanguage { get; set; }
        //new properties
    }

        public class Mapping
        {
            public List<int> ForOptionIDs { get; set; }
            public int MapToID { get; set; }
        }

        public class Menu
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public object Reference { get; set; }
            public object Type { get; set; }

            public SalesChannelOrderType salesChannelOrderType { get; set; } //New Property
        public List<Category> Categories { get; set; }
            public List<MenuAvailabilityOnline> MenuAvailabilitiesOnline { get; set; }
        }

    public class BranchMenus
    {
        public List<Menu> menus { get; set; }=new List<Menu>();
    }

    public class Integrations
    {
        public int IntegrationID { get; set; }
        public string IntegrationName { get; set; }        
        public int SalesChannelID { get; set; }  
        public bool Enabled { get; set; }
        public int LocationId { get; set; } 
        public int CompanyId { get; set; }        
    }
    public class IntegrationChannelSettings
    {
        public int IntegrationID { get; set; }     

        public string KeyName { get; set; }     

        public string Value { get; set; }

    }

    public class ChannelSettingsDisplay
    {
        public int IntegrationID { get; set; }
        public int SalesChannelID { get; set; }
        public string KeyName { get; set; }
        public string DisplayName { get; set; }

        public string Value { get; set; }
    }

    public class ChannelConfigurationDefinitions
    {
        
        public int SalesChannelID { get; set; }
        public string KeyName { get; set; }
        public string DisplayName { get; set; }
    }
        public class MenuAvailability
        {
            public int MenuID { get; set; }
            public string FromTime { get; set; }
            public object AggrigatorToTime { get; set; }
        }

        public class MenuScheduleItem
        {
            public string FromDate { get; set; }
            public List<MenuAvailability> MenuAvailabilities { get; set; }
        }

        public class Modifier
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public List<Prices> Prices { get; set; }
            public object Description { get; set; }
            public List<Item> Options { get; set; }
            public Pick Pick { get; set; }

            public int Position { get; set; } //New Property
            public string ModifierType { get; set; }

    }

        public class Option
        {
            public Item OptionItemInfo { get; set; }
            public int Position { get; set; } //new property
        }

        public class OrderType
        {
            public string Name { get; set; }
            public int SalesChannelID { get; set; }
            public int ServiceModeID { get; set; }
            public int PricePointID { get; set; }
            public int PricePointVatMode { get; set; }
            public bool ApplyServiceCharge { get; set; }
            public bool ApplyCoverCharge { get; set; }
            public string KdsColour { get; set; }
            public object NominalCode { get; set; }
            public string IconName { get; set; }
            public object IconColour { get; set; }
            public object ImageURL { get; set; }
            public List<int> PaymentMethodIDs { get; set; }
            public List<ServiceChargePeriod> ServiceChargePeriods { get; set; }
            public List<CoverChargePeriod> CoverChargePeriods { get; set; }
            public List<PricePointChange> PricePointChanges { get; set; }
        }

        public class PaymentMethodButton
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public object ImageURL { get; set; }
            public int PaymentTypeID { get; set; }
            public int CurrencyID { get; set; }
        }

        public class Pick
        {
            public bool PickSameOption { get; set; }
            public int Min { get; set; }
            public int? Max { get; set; }
        }

        public class Prices
        {
            public int PricePointID { get; set; }
            public decimal Price { get; set; }
        }

        public class PricePointChange
        {
            public int PricePointID { get; set; }
            public int VatMode { get; set; }
            public DateTime ChangeAt { get; set; }
        }

        public class SourceModel
        {
            public List<OrderType> OrderTypes { get; set; }
            public List<Currency> Currencies { get; set; }
            public List<PaymentMethodButton> PaymentMethodButtons { get; set; }
            public List<MenuScheduleItem> MenuScheduleItems { get; set; }
            public ServiceChargeItem ServiceChargeItem { get; set; }
            public CoverChargeItem CoverChargeItem { get; set; }
            public DepositItem DepositItem { get; set; }
            public List<Menu> Menus { get; set; }
          
        }

        public class ServiceChargeItem
        {
            public Item ServiceItemInfo { get; set; }
        }

        public class ServiceChargePeriod
        {
            public string StartAt { get; set; }
            public string EndAt { get; set; }
        }

        public class VatRate
        {
            public int ServiceModeID { get; set; }
            public int VatCodeID { get; set; }
            public double VatRateVal { get; set; }
        }

    public class  MenuAvailabilityOnline
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
            
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }
        public bool Sunday { get; set; }
    }

    public enum SalesChannelOrderType
    {
       Delivery = 1,
       Collection = 2,
       TableService = 3,
    }

    public class IntegrationRequestDetails
    {
        public int IntegrationID { get; set; }

        public string IntegrationName { get; set; }
        public int SalesChannelID { get; set; }
        public int LocationId { get; set; }
        public int CompanyId { get; set; }

        public Dictionary<string, string> ChannelSettings { get; set; }
    }
}

