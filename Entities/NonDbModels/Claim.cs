using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;

namespace Entities.NonDbModels
{
    public static class ClaimStore
    {
        public static List<Claim> DefaultClaims = new List<Claim>()
        {
            new Claim("Can Print Bill",""),
            new Claim("Can Settle Bill","Can Print Bill"),
            new Claim("Can Split Order","Can Settle Bill"),
            new Claim("Can Void Order","Can Delete Order"),
            new Claim("Can ReOpen Sessions","Can ReOpen Sessions"),
            new Claim("Can Create Stock Request","Can Create Stock Request"),
            new Claim("Can Approve Stock Request","Can Approve Stock Request"),
            new Claim("Can Approve Stock Receipt","Can Approve Stock Receipt"),
            new Claim("Can Approve Stock Transfer Receipt","Can Approve Stock Transfer Receipt"),
        };
    }
}
