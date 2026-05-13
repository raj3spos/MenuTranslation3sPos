using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models
{
    //public class AggregatorsIntegrationCredentials
    //{       
    //        public int SystemID { get; set; }
    //        [Column(TypeName = "tinyint")]
    //        public ThirdPartyType ThirdPartyType { get; set; }
    //        [Required]
    //        public string Key { get; set; }
    //        [Required]
    //        public string Value { get; set; }

    //        [Required]
    //        public int? BranchID { get; set; }

    //}
    public class IntegrationRequestDetails
    {
        public int IntegrationID { get; set; }

        public string IntegrationName { get; set; }
        public int SalesChannelID { get; set; }
        public int LocationId { get; set; }
        public int CompanyId { get; set; }

        public Dictionary<string, string> ChannelSettings { get; set; }
    }
    public enum ThirdPartyType
    {
        JustEat,
        Deliveroo,
        UberEats,
        Deliverect,
        ThreeSPOS,
    }
}
