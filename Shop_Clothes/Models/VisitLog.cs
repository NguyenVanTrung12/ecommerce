namespace Shop_Clothes.Models
{
    public class VisitLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string PageUrl { get; set; }
        public DateTime VisitTime { get; set; }
    }
}
