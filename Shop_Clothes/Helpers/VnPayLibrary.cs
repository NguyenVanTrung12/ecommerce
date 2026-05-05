using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Shop_Clothes.Helpers
{
    public static class VnPayHelper
    {
        // Build URL: sort key, FORM-ENCODE (space -> '+'), HMAC-SHA512
        public static string BuildPaymentUrl(string vnpBaseUrl, string hashSecret, IDictionary<string, string?> rawParams)
        {
            if (string.IsNullOrWhiteSpace(vnpBaseUrl)) throw new ArgumentNullException(nameof(vnpBaseUrl));
            if (string.IsNullOrWhiteSpace(hashSecret)) throw new ArgumentNullException(nameof(hashSecret));

            var data = rawParams
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .Where(kv => !kv.Key.Equals("vnp_SecureHash", StringComparison.OrdinalIgnoreCase) &&
                             !kv.Key.Equals("vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
                .OrderBy(kv => kv.Key, StringComparer.Ordinal)
                .ToList();

            static string EncodeForm(string v) =>
                string.IsNullOrEmpty(v) ? "" : WebUtility.UrlEncode(v).Replace("%20", "+");

            var signData = string.Join("&", data.Select(kv => $"{kv.Key}={EncodeForm(kv.Value!)}"));
            var secureHash = HmacSHA512(hashSecret.Trim(), signData).ToUpperInvariant();
            return $"{vnpBaseUrl}?{signData}&vnp_SecureHash={secureHash}";
        }

        // Verify Return/IPN: re-encode RFC3986, sort, HMAC-SHA512
        //public static bool ValidateFromRequest(HttpRequest request, string hashSecret,
        //    out string signData, out string calcHash, out string providedHash)
        //{
        //    if (string.IsNullOrWhiteSpace(hashSecret)) throw new ArgumentNullException(nameof(hashSecret));
        //    var kvs = request.Query
        //        .Where(kv => kv.Key.StartsWith("vnp_", StringComparison.Ordinal))
        //        .Where(kv => !kv.Key.Equals("vnp_SecureHash", StringComparison.OrdinalIgnoreCase) &&
        //                     !kv.Key.Equals("vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
        //        .Where(kv => !string.IsNullOrEmpty(kv.Value))
        //        .ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

        //    static string EncodeRfc(string v) => string.IsNullOrEmpty(v) ? "" : Uri.EscapeDataString(v);

        //    signData = string.Join("&", kvs.OrderBy(k => k.Key, StringComparer.Ordinal)
        //                                   .Select(kv => $"{kv.Key}={EncodeRfc(kv.Value)}"));
        //    calcHash = HmacSHA512(hashSecret.Trim(), signData).ToUpperInvariant();
        //    providedHash = request.Query["vnp_SecureHash"].ToString();
        //    return string.Equals(calcHash, providedHash, StringComparison.OrdinalIgnoreCase);
        //}
        public static bool ValidateFromRequest(
    HttpRequest request, string hashSecret,
    out string signDataUsed, out string calcHashUsed, out string providedHash)
        {
            if (string.IsNullOrWhiteSpace(hashSecret)) throw new ArgumentNullException(nameof(hashSecret));
            var secret = hashSecret.Trim();

            // Lấy tất cả vnp_* (trừ hash/type), bỏ value rỗng
            var kvs = request.Query
                .Where(kv => kv.Key.StartsWith("vnp_", StringComparison.Ordinal))
                .Where(kv => !kv.Key.Equals("vnp_SecureHash", StringComparison.OrdinalIgnoreCase) &&
                             !kv.Key.Equals("vnp_SecureHashType", StringComparison.OrdinalIgnoreCase))
                .Where(kv => !string.IsNullOrEmpty(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

            string BuildSign(Func<string, string> enc) =>
                string.Join("&", kvs.OrderBy(k => k.Key, StringComparer.Ordinal)
                                    .Select(kv => $"{kv.Key}={enc(kv.Value)}"));

            // 2 kiểu encode
            string EncRfc(string v) => string.IsNullOrEmpty(v) ? "" : Uri.EscapeDataString(v);                 // space -> %20
            string EncForm(string v) => string.IsNullOrEmpty(v) ? "" : WebUtility.UrlEncode(v).Replace("%20", "+"); // space -> +

            var signRfc = BuildSign(EncRfc);
            var signForm = BuildSign(EncForm);

            static string H512(string s, string d)
            {
                using var h = new HMACSHA512(Encoding.UTF8.GetBytes(s));
                var b = h.ComputeHash(Encoding.UTF8.GetBytes(d));
                var sb = new StringBuilder(b.Length * 2);
                foreach (var x in b) sb.AppendFormat("{0:x2}", x);
                return sb.ToString().ToUpperInvariant();
            }

            var hashRfc = H512(secret, signRfc);
            var hashForm = H512(secret, signForm);

            providedHash = request.Query["vnp_SecureHash"].ToString();

            // Ưu tiên RFC; nếu không khớp thì thử FORM
            if (hashRfc.Equals(providedHash, StringComparison.OrdinalIgnoreCase))
            {
                signDataUsed = signRfc; calcHashUsed = hashRfc; return true;
            }
            if (hashForm.Equals(providedHash, StringComparison.OrdinalIgnoreCase))
            {
                signDataUsed = signForm; calcHashUsed = hashForm; return true;
            }

            // Không khớp: trả bản RFC để hiển thị; controller có thể in thêm bản FORM
            signDataUsed = signRfc; calcHashUsed = hashRfc; return false;
        }


        public static string AmountToVnp(long vnd) =>
            (vnd * 100).ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static string HmacSHA512(string secret, string data)
        {
            using var h = new HMACSHA512(Encoding.UTF8.GetBytes(secret));
            var bytes = h.ComputeHash(Encoding.UTF8.GetBytes(data));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) sb.AppendFormat("{0:x2}", b);
            return sb.ToString();
        }
    }
}
