using Microsoft.AspNetCore.Identity;

namespace PcmBackend.Core.Entities;

public class ApplicationUser : IdentityUser
{
    public Member? Member { get; set; }
}
