using Microsoft.AspNetCore.Identity;

namespace ITIMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Address { get; private set; }

        private ApplicationUser() { }

        public ApplicationUser(string address)
        {
            UpdateAddress(address);
        }

        public void UpdateAddress(string? address)
        {
            Address = address;
        }
    }
}
