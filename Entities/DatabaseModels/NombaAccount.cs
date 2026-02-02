using System;
using System.ComponentModel.DataAnnotations;

namespace Entities.DatabaseModels
{
    public class NombaAccount : DbEntity
    {
        [Required]
        public string RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }

        //Nomba Subaccounts
        public List<NombaRevenueCenter> RevenueCenters { get; set; }
        
        //FlwSubAccounts
        public List<FlwRevenueCenter> FlwRevenueCenters { get; set; }

        //Pay Stack Sub Accounts
        public List<PayStackRevCenter> PayStackRevCenters { get; set; }
        public List<WemaRevCenter> WemaRevCenters { get; set; }
        public List<EmbedlyRevCenter> EmbedlyRevCenters { get; set; }

        //Paystack Auth Token/ secret key 
        public string AuthToken { get; set; }
        public string FlwToken { get; set; }
       
        public string AccountId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public bool IsSubAccount { get; set; }
        //Embedly orgId 
        public string OrganizationId { get; set; }

        //FireBase Credentials
       
    }
}


