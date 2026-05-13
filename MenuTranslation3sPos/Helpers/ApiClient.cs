namespace MenuTranslation3sPos.Helpers
{
    public class ApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<string> SendAsyncCall(string apiUrl, string methodAndOrParamerters, object bodyObject, Dictionary<string, string> parameters, HttpMethod httpMethod, int timeoutSeconds=30, bool log = true)
        {

            var client = _httpClientFactory.CreateClient();
            client.Timeout =TimeSpan.FromSeconds( timeoutSeconds);

            if (parameters != null && httpMethod  == HttpMethod.Get)
            {
                var queryString = string.Join("&", parameters.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
                apiUrl += "?" + queryString;
            }

            var request = new HttpRequestMessage(httpMethod, apiUrl);

            if (parameters != null && httpMethod != HttpMethod.Get)
            {
                foreach (var kvp in parameters)
                {
                    request.Headers.Add(kvp.Key, kvp.Value);
                }
            }

            if(methodAndOrParamerters != null)
            {
                request.RequestUri = new Uri(request.RequestUri.ToString() + methodAndOrParamerters);
            }

            if (bodyObject != null && httpMethod != HttpMethod.Get)
            {
                var jsonContent = System.Text.Json.JsonSerializer.Serialize(bodyObject);
                request.Content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                if (log)
                {
                    Console.WriteLine($"Request Body: {jsonContent}");
                }
            }

            if(log)
            {
                Console.WriteLine($"Sending {httpMethod} request to {apiUrl}");
            }

            var response = await client.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (log)
            {
                Console.WriteLine($"Response Status Code: {response.StatusCode}");
                Console.WriteLine($"Response Content: {responseContent}");
            }

            return responseContent;
        }
    }
}
