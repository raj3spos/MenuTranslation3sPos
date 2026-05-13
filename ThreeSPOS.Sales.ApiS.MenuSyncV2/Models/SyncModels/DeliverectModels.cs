using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels
{
    public class DeliverectModel
    {
        public string AccountId { get; set; }
        public string LocationId { get; set; }
        public IEnumerable<DeliverectProduct> Products { get; set; }
        public IEnumerable<DeliverectCategory> Categories { get; set; }
        public IEnumerable<DeliverectPriceLevels> PriceLevels { get; set; }
        [JsonIgnore]
        public long PosLocationID { get; set; }
    }

    public class DeliverectProduct
    {
        public int ProductType { get; set; }
        public string Plu { get; set; }
        public int Price { get; set; }
        public Dictionary<string, int> PriceLevels { get; set; }
        public string Name { get; set; }
        public string PosProductId { get; set; }
        public string PosCategoryIds { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public int DeliveryTax { get; set; }
        public int TakeawayTax { get; set; }
        public int EatInTax { get; set; }
        public List<int> ProductTags { get; set; }
        public IEnumerable<string> SubProducts { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public bool IsVariantGroup { get; set; }

        public bool IsVariant{ get; set; }
    }

    public class DeliverectCategory
    {
        public string Name { get; set; }
        public string PosCategoryId { get; set; }
        public string ImageUrl { get; set; }
    }

    public class DeliverectPriceLevels
    {
        public string PosId { get; set; }
        public string Name { get; set; }
    }

    public class DeliverectItemAvailability
    {
        public string Account { get; set; }
        public string Location { get; set; }
        public List<string> Plus { get; set;}
        public string SnoozeStart { get; set; }
        public string SnoozeEnd { get; set; }

        [JsonIgnore]
        public int PosLocationID { get; set; }


    }
}
