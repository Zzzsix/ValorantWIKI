using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ValorantWIKI.Server
{
    public class API
    {
        public static string URL = "https://valorant-api.com";

        private static readonly HttpClient client = new HttpClient();

        public static string CreateGetURL(string api, Dictionary<string, string> content)
        {
            if (string.IsNullOrEmpty(api))
                throw new ArgumentException("Base URL 不能为空", nameof(api));

            if (content == null || content.Count == 0)
                return api;

            List<string> queryParts = new List<string>();
            foreach (var kv in content)
            {
                string encodedKey = Uri.EscapeDataString(kv.Key);
                string encodedValue = Uri.EscapeDataString(kv.Value);
                queryParts.Add($"{encodedKey}={encodedValue}");
            }

            string queryString = string.Join("&", queryParts);

            // 检查 api 是否已有 ?，决定用 ? 还是 &
            string separator = api.Contains("?") ? "&" : "?";
            return URL + api + separator + queryString;
        }

        public static async Task<JObject> httpGet(string api)
        {
            var response = await client.GetAsync(api);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            return JObject.Parse(json);
        }
    }
}
