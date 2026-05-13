using ThreeSPOS.Sales.Apis.MenuSyncV2.Models;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos
{
   
    public class DataUpload
    {
        public string Data { get; set; }
        public DataType DataType { get; set; }
        public IntegrationRequestDetails IntegrationRequestDetails { get; set; }

        public string ImagebaseURL { get; set; }

    }
    public class DataUploadResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }      
    }
    public enum DataType
    {
       
        JustEatMenuSnapshot = 0,
        DeliverooMenuSnapshot =1,
        UberEatsSnapshot = 2,
        DeliverectSnapshot = 3,
        ThreeSPOSOOSnapshot = 4,
      
        JustEatAvailability = 100,        
        DeliverooAvailability = 101,
        UberEatsAvailability = 102,
        DeliverectAvailability = 103,
        ThreeSPOSOOAvailability = 104

    }
}
