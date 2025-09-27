using Microsoft.AspNetCore.Identity;
using System;

namespace AppStats.Api.Models
{
    public class User : IdentityUser<Guid>
    {
        public string Emri { get; set; }
        public DateTime Datelindja { get; set; }
        public string Roli { get; set; } 

        public ICollection<ActionStat> ActionStats { get; set; }

    }
}
