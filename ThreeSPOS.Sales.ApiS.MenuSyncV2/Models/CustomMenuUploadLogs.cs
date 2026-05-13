namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models
{
    public class CustomMenuUploadLogs
    {
        public int? SystemID { get; set; }

        public int? BranchID { get; set; }
        public string CustomProperty1 { get; set; }

        public string CustomProperty2 { get; set; }

    }

    public class CustomErrorLogs
    {
        public int? SystemID { get; set; }
        public string CustomProperty1 { get; set; }
    }

}
