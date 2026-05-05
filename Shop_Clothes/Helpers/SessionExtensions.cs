using System.Text.Json;

namespace Project_Shop.Helpers
{
    public static class SessionExtensions
    {
        // Lưu đối tượng vào Session dưới dạng JSON
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            var json = JsonSerializer.Serialize(value);
            session.SetString(key, json);
        }

        // Lấy đối tượng từ Session và chuyển đổi từ JSON
        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
