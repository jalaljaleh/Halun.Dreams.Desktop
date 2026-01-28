using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace Halun.Dreams.Desktop
{
    /// <summary>
    /// High-performance static wrapper for the Binjie GPT endpoint.
    /// Reuses a single HttpClient and minimizes allocations.
    /// </summary>
    public static class AiChatService
    {
        private const string BaseUrl = "https://api.binjie.fun/";
        private static readonly string[] _origins = new[]
        {
            "https://c2.binjie.fun/",
            "https://c.binjie.fun/",
            "https://cht18.aichatosd2.com",
            "https://chat18.aichatos68.com/"
        };

        private static readonly HttpClient _http;
        private static readonly JsonSerializerOptions _jsonOptions;

        static AiChatService()
        {
            _http = new HttpClient();
            _http.BaseAddress = new Uri(BaseUrl);
            _http.DefaultRequestHeaders.Accept.Clear();
            _http.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _http.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.5");
            _http.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
            _http.DefaultRequestHeaders.Add("Access-Control-Allow-Origin", "*");

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        // ── Rate-limiting state ───────────────────────────────────────────
        // Holds the UTC timestamps of the last 60 requests.
        /// <summary>
        /// Sliding-window rate limiter: max 60 requests in any 60-minute span.
        /// </summary>
        private static readonly object _rateLock = new object();
        private static readonly Queue<DateTimeOffset> _timestamps = new Queue<DateTimeOffset>();
        private static DateTimeOffset _lastSuccess = DateTimeOffset.MinValue;

        public static bool TryAcquireSlot()
        {
            var now = DateTimeOffset.UtcNow;

            lock (_rateLock)
            {
                // Remove timestamps older than 60 minutes
                while (_timestamps.Count > 0 && now - _timestamps.Peek() > TimeSpan.FromMinutes(60))
                {
                    _timestamps.Dequeue();
                }


                // Rule 2: no more than 60 in the last 60 minutes
                if (_timestamps.Count >= 60)
                {
                    return false;
                }

                // Passed both checks → success
                _timestamps.Enqueue(now);
                _lastSuccess = now;
                return true;
            }
        }

        /// <summary>
        /// Posts system+user prompts to Binjie and returns the AI’s raw text.
        /// </summary>
        /// <param name="systemPrompt">Your system instructions.</param>
        /// <param name="userPrompt">The user’s message.</param>
        /// <param name="userId">Unique Chat ID (default “1”).</param>
        public static async Task<string> QueryAsync(string systemPrompt, string userPrompt, string userId)
        {
            if (!TryAcquireSlot())
            {
                return null;
            }

            try
            {
                Random random = new Random();
                var aiReply = await PostQueryAsync(systemPrompt, userPrompt, random.Next(9999999) + userId);

                if (aiReply == null)
                {
                    return null;
                }

                return aiReply;
            }
            catch
            {
                return null;
            }
        }

        private static async Task<string> PostQueryAsync(string systemPrompt, string userPrompt, string userId)
        {
            // Pick a random Origin header per request
            string origin = _origins[Random.Shared.Next(_origins.Length)];

            // Build payload
            var payload = new
            {
                system = systemPrompt,
                prompt = systemPrompt + "\n" + userPrompt,
                userId = $"#/chat/{userId}",
                network = true,
                stream = false
            };
            string json = JsonSerializer.Serialize(payload, _jsonOptions);

            // Prepare HTTP request
            using var request = new HttpRequestMessage(
                HttpMethod.Post, "api/generateStream");
            request.Headers.UserAgent.ParseAdd(
                UserAgentGenerator.GenerateUserAgent());
            request.Headers.Add("Origin", origin);
            request.Content = new StringContent(
                json, Encoding.UTF8, "application/json");

            // Send and read
            using var response = await _http
                .SendAsync(request)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadAsStringAsync()
                .ConfigureAwait(false);
        }

    }
    public static class UserAgentGenerator
    {
        private static readonly Random _rnd = new Random();

        // Common platform tokens
        private static readonly string[] Platforms = new[]
        {
            "Windows NT 10.0; Win64; x64",
            "Windows NT 10.0; WOW64",
            "Windows NT 6.1; Win64; x64",
            "Macintosh; Intel Mac OS X 10_15_7",
            "X11; Linux x86_64",
            "Android 11; Mobile",
            "Android 12; Mobile",
            "iPhone; CPU iPhone OS 14_0 like Mac OS X",
            "iPad; CPU OS 14_0 like Mac OS X"
        };

        // Browser version formats
        private static readonly Func<string>[] BrowserFormats = new Func<string>[]
        {
            () => $"Chrome/{Version(70, 99)}.{Version(0, 9999)}.{Version(0, 999)}",
            () => $"Firefox/{Version(60, 100)}.0",
            () => $"Safari/{Version(13, 15)}.0",
            () => $"Edge/{Version(80, 115)}.{Version(0, 999)}"
        };

        // WebKit / Gecko engine fragments
        private static readonly string[] EngineFragments = new[]
        {
            "AppleWebKit/537.36 (KHTML, like Gecko)",
            "Gecko/20100101"
        };

        /// <summary>
        /// Generates a random User-Agent string combining platform, engine, and browser tokens.
        /// </summary>
        public static string GenerateUserAgent()
        {
            // Pick random components
            var platform = Platforms[_rnd.Next(Platforms.Length)];
            var engine = EngineFragments[_rnd.Next(EngineFragments.Length)];
            var browser = BrowserFormats[_rnd.Next(BrowserFormats.Length)]();

            // Assemble final UA
            return $"Mozilla/5.0 ({platform}) {engine} {browser}";
        }

        /// <summary>
        /// Helper to generate a random integer in [min, max].
        /// </summary>
        private static int Version(int min, int max)
        {
            return _rnd.Next(min, max + 1);
        }
    }
}