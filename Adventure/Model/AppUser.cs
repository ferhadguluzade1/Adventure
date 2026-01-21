using Microsoft.AspNetCore.Identity;

namespace Adventure.Model
{
    public class AppUser:IdentityUser
    {
        string Name { get; set; }
        string Surname { get; set; }
    }
}
