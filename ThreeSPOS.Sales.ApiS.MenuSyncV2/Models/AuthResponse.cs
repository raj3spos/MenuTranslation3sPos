namespace ThreeSPOS.Sales.Apis.MenuSyncV2.Models
{
    public class AuthResponse
    {
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public DateTime ExpireDate { get; set; }
        public int SystemID { get; set; }
        public string error { get; set; }
        public string error_description { get; set; }
    }
}
