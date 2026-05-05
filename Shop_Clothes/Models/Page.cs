using System;
using System.Collections.Generic;

namespace Shop_Clothes.Models
{
    public partial class Page
    {
        public Page()
        {
            Advertises = new HashSet<Advertise>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Tag { get; set; }
        public string? Content { get; set; }
        public string? Detail { get; set; }
        public string? Level { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? Active { get; set; }
        public int? Ord { get; set; }
        public string? Target { get; set; }
        public int? Index { get; set; }
        public int? Position { get; set; }
        public string? Link { get; set; }

        public virtual ICollection<Advertise> Advertises { get; set; }
    }
}
