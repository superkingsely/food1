namespace Entities.DataTransferObjects
{
    public class AddRoleDto
    {
        public string RoleName { get; set; }
        public string RestaurantId { get; set; }
        public string Alias { get; set; }
    }

    public class UpdateRoleDto
    {
        //public string RoleId { get; set; }
        public string RoleName { get; set; }
    }

    public class GetRoleDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string Name { get; set; }
        public string Alias { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class RoleClaimReportDto
    {
        public string Role { get; set; }
        public GetRoleWithClaimsDto RoleClaims { get; set; }
        public List<GetRoleClaimsDto> Roles { get; set; }
        public GetRoleClaimsDto Response { get; set; }
    }

    public class ToReturnRoleDto
    {
        public List<RoleClaimReportDto> Role { get; set; }
        public GetRoleClaimsDto Total { get; set; }
    }

     public class RoleFilterDto
    {
        public string RestaurantId { get; set; }

    }

    public class GetRoleClaimsDto
    {
        public string Id { get; set; }
        public string RestaurantId { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string ClaimId { get; set; }
        public string Claim { get; set; }
        //public DateTime DateCreated { get; set; }
    }

    public class ListRoleDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}