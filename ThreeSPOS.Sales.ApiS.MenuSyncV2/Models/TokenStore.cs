using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ThreeSPos.Sales.Apis.MenuSyncV2.Models
{
    public class TokenStore
    {
        public Dictionary<string, Token> Tokens { get; set; } = new Dictionary<string, Token>();
    }

    public class Token
    {
        public string TokenValue { get; set; }
        public DateTime Expiry { get; set; }
    }
}
