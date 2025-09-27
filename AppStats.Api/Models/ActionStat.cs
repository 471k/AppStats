using System;

namespace AppStats.Api.Models
{
    public class ActionStat
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string LlojiPajisjes { get; set; } 
        public string Rajoni { get; set; }    
        public string Aplikacioni { get; set; }   
        public DateTime DataOra { get; set; }

        public User User { get; set; }

    }
}
