namespace Shop_Clothes
{
    public sealed class VnpayConfig
    {
        public string Url { get; set; } = "";
        public string TmnCode { get; set; } = "";
        public string HashSecret { get; set; } = "";
        public string ReturnUrl { get; set; } = "";
        public string NotifyUrl { get; set; } = "";
    }
}
