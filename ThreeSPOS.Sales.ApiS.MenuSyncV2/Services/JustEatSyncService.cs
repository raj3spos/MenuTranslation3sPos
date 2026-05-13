using Flurl;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using ThreeSPos.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Controllers;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Helpers;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models.SyncModels;


namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Services
{
    public class JustEatSyncService : BaseIntegrationService
    {
        public JustEatSyncService(ILogger<MenuSyncV2Controller> logger, TokenStore tokenStore) : base(logger, tokenStore)
        {
        }

        protected override Task<object> MapToIntegrationObject(DataType dataType, SyncMenuDto.BranchMenus branchMenu, IntegrationRequestDetails integrationRequestDetails)
        {
            throw new NotImplementedException();
        }

        protected override Task<DataUploadResponse> PushAsync(object mappedObject, DataType dataType, IntegrationRequestDetails integrationRequestDetails)
        {
            throw new NotImplementedException();
        }
    }
}
