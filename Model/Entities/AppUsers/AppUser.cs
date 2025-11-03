using Microsoft.AspNetCore.Identity;

namespace Model.Entities.AppUsers
{
    public class AppUser:IdentityUser<Guid>
    {
        public string? Address { get; set; }

        public ICollection<Order> Orders { get; set; }

      
    }
}
