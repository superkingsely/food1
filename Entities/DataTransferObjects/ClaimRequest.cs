using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public class AddClaimDto 
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Alias { get; set; }
        public string Description { get; set;}
    }
     public class ClaimRequestForUser
    {
        public string UserId { get; set; }
        public List<string> Claims { get; set; }
    }

    public class GetClaimDto
    {
        public List<string> Claims { get; set; }
    }
    public class GetRoleWithClaimsDto
    {
        public string UserId { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public List<GetRoleClaimDto> Claims { get; set; }
    }

    public class GetRoleClaimDto
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public string Alias { get; set; }
    }

    public class RemoveOrAssignClaimsToRoleDto
    {
        public string RestaurantId { get; set; }
        public string RoleId { get; set; }
        public List<string> ClaimIds { get; set; }
    }
}