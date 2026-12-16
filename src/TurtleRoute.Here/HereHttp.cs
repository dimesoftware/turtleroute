using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace TurtleRoute.Here
{
    internal static class HereHttp
    {
        public static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            // 400 invalid request, 401 invalid key, 403 not entitled, 429 rate limited, 5xx unavailable.
            if (!response.IsSuccessStatusCode)
                throw CreateError(response, await TryReadAsync<HereError>(response, cancellationToken));

            return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        }

        /// <summary>
        /// For a caller that read the error body itself: the body can be read only once.
        /// </summary>
        public static HttpRequestException CreateError(HttpResponseMessage response, HereError error)
        {
            string message = error?.Cause ?? error?.Title ?? error?.ErrorDescription ?? error?.Errors?.FirstOrDefault() ?? response.ReasonPhrase;
            return new HttpRequestException($"HERE returned {(int)response.StatusCode}: {message}", null, response.StatusCode);
        }

        /// <summary>
        /// Builds a query string; a key may occur more than once, e.g. HERE's repeated "via" parameter.
        /// </summary>
        public static string Query(IEnumerable<KeyValuePair<string, string>> parameters)
            => string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));

        public static string Format(GeoCoordinate coordinate)
            => string.Create(CultureInfo.InvariantCulture, $"{coordinate.Latitude},{coordinate.Longitude}");

        public static async Task<T> TryReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken) where T : class
        {
            try
            {
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                return null;
            }
        }
    }
}
