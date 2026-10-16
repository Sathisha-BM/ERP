using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V.SMART.Shared.Services.Helper
{
    public static class CustomNavigationHelper
    {
        public static string BuildUrl(string url, string? customId, string? customPath)
        {
            if (string.IsNullOrWhiteSpace(url))
                url = "/";

            // Preserve URL fragments such as #section
            var fragmentIndex = url.IndexOf('#');

            var fragment = fragmentIndex >= 0
                ? url[fragmentIndex..]
                : string.Empty;

            var baseUrl = fragmentIndex >= 0
                ? url[..fragmentIndex]
                : url;

            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(customId))
            {
                query.Add(
                    $"customId={Uri.EscapeDataString(customId)}");
            }

            if (!string.IsNullOrWhiteSpace(customPath))
            {
                query.Add(
                    $"customPath={Uri.EscapeDataString(customPath)}");
            }

            if (query.Count == 0)
                return url;

            var separator = baseUrl.Contains('?')
                ? "&"
                : "?";

            return $"{baseUrl}{separator}{string.Join("&", query)}{fragment}";
        }
    }
}
