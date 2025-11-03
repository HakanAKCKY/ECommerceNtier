using Newtonsoft.Json;

namespace MVC.SessionHelpers
{
    public static class SessionHelper
    {
        public static void SetJsonProduct(this ISession _session, string _key, object _value)
        {
            var jsonFormat = JsonConvert.SerializeObject(_value);
            _session.SetString(_key, jsonFormat);
        }

        public static T GetProductFromJson<T>(this ISession _session, string _key)
        {
            var result = _session.GetString(_key);
            if(result == null)
            {
                return default(T);
            }
            else
            {
                var deserilizeJson = JsonConvert.DeserializeObject<T>(result);
                return deserilizeJson;
            }
        }
    }
}
