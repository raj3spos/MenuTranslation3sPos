using Flurl.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;
using ThreeSPos.Sales.Apis.MenuSyncV2.Helpers;
using ThreeSPos.Sales.Apis.MenuSyncV2.Models;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Controllers;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Dtos;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models;

namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Services
{
    public abstract class BaseIntegrationService
    {
        protected ILogger<MenuSyncV2Controller> _logger;
        private TokenStore _tokenStore;
        private static DefaultContractResolver _contractResolver = null;
        public BaseIntegrationService(ILogger<MenuSyncV2Controller> logger, TokenStore tokenStore)
        {
            _tokenStore = tokenStore;
            _logger = logger;
        }

        public async Task<DataUploadResponse> ProcessAsync(DataType dataType,string data,IntegrationRequestDetails integrationRequestDetails)
        {
            try
            {
              
                var branchMenu = StringCompression.DecompressTo<SyncMenuDto.BranchMenus>(data);

                var mappedObject =await MapToIntegrationObject(dataType, branchMenu, integrationRequestDetails);
                var response = await PushAsync(mappedObject, dataType, integrationRequestDetails);
                return response;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use any logging framework)
                Console.WriteLine($"Error processing data: {ex.Message}");
                return new DataUploadResponse
                {
                    IsSuccess = false,
                    Message = $"Error processing data: {ex.Message}"
                };
            }
        }

        protected abstract Task<object> MapToIntegrationObject(DataType dataType, SyncMenuDto.BranchMenus branchMenu, IntegrationRequestDetails integrationRequestDetails);
        protected abstract Task<DataUploadResponse> PushAsync(object mappedObject, DataType dataType, IntegrationRequestDetails integrationRequestDetails);

        protected async Task<string> GetAuth2TokenDeliveroo(string clientId, string clientSecret)
        {
            // Sandbox    auth-sandbox.developers.deliveroo.com
            //Production auth.developers.deliveroo.com
            // string url = "https://auth-sandbox.developers.deliveroo.com/oauth2/token";

            string url = "https://auth.developers.deliveroo.com/oauth2/token";
            int expiryMinutes = 5;
            // Check if the token is available and not expired
            if (_tokenStore.Tokens.ContainsKey(clientId))
            {
                if (_tokenStore.Tokens[clientId].Expiry > DateTime.UtcNow)
                {
                    return _tokenStore.Tokens[clientId].TokenValue;
                }
                else
                {
                    _tokenStore.Tokens.Remove(clientId);
                }
            }
            // Encode clientId and clientSecret in Base64
            var credentials = $"{clientId}:{clientSecret}";
            var encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

            var uri = new Uri(url);
            Dictionary<string, string> req = new Dictionary<string, string>
                {
                    {"grant_type", "client_credentials" }
                };
            try
            {
              
                using (var flurlResponse = await uri
                    .WithHeader("Authorization", $"Basic {encodedCredentials}")  // Adds the Base64 Authorization header
                    .WithHeader("Accept", "application/json")                    // Adds Accept header
                    .PostUrlEncodedAsync(req))                                   // Ensure it's a POST request with form data
                {
                    var resp = await flurlResponse.GetJsonAsync<AuthResponse>();

                    // Store the token with expiry time
                    _tokenStore.Tokens.Add(clientId, new Token { TokenValue = resp.access_token, Expiry = DateTime.UtcNow.AddMinutes(expiryMinutes) });

                    return resp.access_token;
                }
            }
            catch (FlurlHttpException ex)
            {
                _logger.LogError($"Failed to obtain Deliveroo token (Flurl): {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to obtain Deliveroo token: {ex.Message}");
            }

            return "";
        }

        protected async Task<DataUploadResponse> SendRequestAsync(string callDescription, Uri url, object requestData, HttpMethod httpMethod = null, object headers = null, string basicUsername = null, string basicPassword = null, int systemID = 0, int branchID = 0, string thirdPartySiteId = null, bool captureResponse = false)
        {
            string data = "";
            DataUploadResponse response = new DataUploadResponse { IsSuccess = false };

            try
            {
                var method = httpMethod ?? HttpMethod.Post;

                if (_contractResolver == null)
                {
                    _contractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    };
                }

                data = JsonConvert.SerializeObject(requestData, new JsonSerializerSettings
                {
                    ContractResolver = _contractResolver,
                    Formatting = Formatting.None
                });


                StringContent stringContent = new StringContent(data, Encoding.UTF8, "application/json");

                _logger.LogInformation($"Sending to url: {url}, method: {method}");

                FlurlRequest flurlRequest = new FlurlRequest(url);
                flurlRequest.WithHeader("User-Agent", "flurl");
                if (headers != null)
                    flurlRequest.WithHeaders(headers, true);
                if (basicUsername != null && basicPassword != null)
                    flurlRequest.WithBasicAuth(basicUsername, basicPassword);

                using (var flurlResponse = await flurlRequest.SendAsync(method, stringContent))
                {
                    var res = await flurlResponse.GetStringAsync();

                    if (flurlResponse.ResponseMessage.IsSuccessStatusCode)
                    {
                        response.IsSuccess = true;

                        if (captureResponse)
                        {
                            response.Message = res.ToString();
                        }
                    }
                    else
                    {
                        response.Message = $"{callDescription} failed (Menu Sync Server - Flurl): {flurlResponse.ResponseMessage.Content}";
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is FlurlHttpException)
                {
                    var er = await (ex as FlurlHttpException).GetResponseStringAsync();
                    response.Message = $"{callDescription} failed (Menu Sync Server): " + er;
                }
                else
                {
                    response.Message = $"{callDescription} failed (Menu Sync Server): " + ex.Message;
                }
            }

            if (response.IsSuccess)
            {             
                _logger.LogInformation($"{callDescription} succeeded: {data}", new CustomMenuUploadLogs { SystemID = systemID, BranchID = branchID, CustomProperty1 = "Success", CustomProperty2 = thirdPartySiteId });
            }
            else
            {
                _logger.LogInformation($"{callDescription} failed: ({response.Message}): {data} ", new CustomMenuUploadLogs { SystemID = systemID, BranchID = branchID, CustomProperty1 = "Failure", CustomProperty2 = thirdPartySiteId });
            }

            return response;
        }

    }
}
