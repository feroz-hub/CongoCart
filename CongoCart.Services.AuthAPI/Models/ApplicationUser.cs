using Microsoft.AspNetCore.Identity;

namespace CongoCart.Services.AuthAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }
    }
}
