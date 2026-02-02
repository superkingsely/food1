namespace Entities.DataTransferObjects
{
    public class NombaRevDto
    {
        public string RevenueCenterId { get; set; }

        public string NombaAccountId { get; set; }
        public string SubAccountId { get; set;}
        public string OrganizationMappingId { get; set; }
    }
    public class AddNombaAccountDto
    {
        public string RestaurantId { get; set; }
        public List <NombaRevDto> RevenueCenters { get; set; }
        public List <NombaRevDto> FlwRevenueCenters { get; set; }
        public List <NombaRevDto> PayStackRevCenters { get; set; }
        public List <NombaRevDto> WemaRevCenters { get; set; }
        public List <NombaRevDto> EmbedlyRevCenters { get; set; }
        public string AccountId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public bool IsSubAccount { get; set; }
    }
    
    public class GetNombaAccountDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Restaurant { get; set; }
        public string AccountId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public bool IsSubAccount { get; set; }
    }
}
