using Microsoft.AspNetCore.Mvc;
using ThreeSPos.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Services;
namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuSyncV2Controller : Controller
    {

        ILogger<MenuSyncV2Controller> _logger;
        TokenStore _tokenStore;

        public MenuSyncV2Controller(ILogger<MenuSyncV2Controller> logger, TokenStore tokenStore)
        {
            _logger = logger;
            _tokenStore = tokenStore;
        }

        [HttpPost]
        public async Task<ActionResult<DataUploadResponse>> PostMenus([FromBody] DataUpload upload)
        {
            DataUploadResponse response = new DataUploadResponse { Message = "Invalid request" };
            if (upload != null)
            {
                switch (upload.DataType)
                {
                    // menu

                    case DataType.DeliverooMenuSnapshot:
                        var deliverooService = new DeliverooSyncService(_logger, _tokenStore);
                        deliverooService.ProcessAsync(upload.DataType, upload.Data, upload.IntegrationRequestDetails).Wait();
                        response = new DataUploadResponse { IsSuccess = true, Message = "Deliveroo menu processed successfully" };
                        break;

                }
                return response;
            }
            else
            {
                return BadRequest(response);
            }
        }
    }
}