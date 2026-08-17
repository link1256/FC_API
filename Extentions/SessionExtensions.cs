using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Cadastral.Extentions
{
    public static class SessionExtensions
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            if (value != null)
            {
                session.SetString(key, JsonSerializer.Serialize(value));
            }
            else
            {
                session.Remove(key);
            }
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }
    }
}
