using Microsoft.AspNetCore.Identity;

namespace Model.Entities.AppUsers
{
    public class AppUserRole:IdentityRole<Guid>
    {
        public string? Description { get; set; }
    }
}
