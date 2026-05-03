using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tenanto.Infrastructure.Identity
{
    //this class is used to represent the user in the identity system,
    //it inherits from IdentityUser and uses Guid as the primary key type
    //it should be authentication and authorization related properties
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
