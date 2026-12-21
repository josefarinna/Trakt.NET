using System.Globalization;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

#if NET7_0_OR_GREATER
using System.Text.Json.Serialization.Metadata;
#endif

namespace TraktNET
{
    public static class TestUtility
    {
        private static string? _location;

        public static async Task<string> GetJsonFileContentAsync(string jsonFilename)
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using StreamReader reader = File.OpenText(filepath);
            return await reader.ReadToEndAsync();
        }

        /// <summary>
        /// Gets the content of a JSON file without indentation and white space, as the library serializes it,
        /// so that a readable fixture can be compared with a serialized object or a request content.
        /// </summary>
        public static async Task<string> GetMinifiedJsonFileContentAsync(string jsonFilename)
        {
            string content = await GetJsonFileContentAsync(jsonFilename);
            using JsonDocument document = JsonDocument.Parse(content);
            using var stream = new MemoryStream();

            using (var writer = new Utf8JsonWriter(stream))
            {
                document.WriteTo(writer);
            }

            return System.Text.Encoding.UTF8.GetString(stream.ToArray());
        }

        public static async Task<T?> DeserializeJsonAsync<T>(string jsonFilename) where T : class
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read);

#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<T>();
            return await JsonSerializer.DeserializeAsync(stream, typeof(T), jsonSerializerContext) as T;
#else
            return await JsonSerializer.DeserializeAsync<T>(stream, Constants.Json.JsonOptions);
#endif
        }

        public static async Task<IReadOnlyList<T>?> DeserializeJsonListAsync<T>(string jsonFilename) where T : class
        {
            string filepath = GetJsonFilepath(jsonFilename);
            using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read);

#if NET6_0_OR_GREATER
            JsonSerializerContext jsonSerializerContext = JsonSerializerContextFactory.GetContext<T>();
            return await JsonSerializer.DeserializeAsync(stream, typeof(IReadOnlyList<T>), jsonSerializerContext) as IReadOnlyList<T>;
#else
            return await JsonSerializer.DeserializeAsync<IReadOnlyList<T>>(stream, Constants.Json.JsonOptions);
#endif
        }

        /// <summary>Serializes an object as the library does: with the serializer context of <typeparamref name="T" />, where there is source generation.</summary>
        public static string SerializeObject<T>(T obj) where T : class
#if NET6_0_OR_GREATER
            => JsonSerializer.Serialize(obj, typeof(T), JsonSerializerContextFactory.GetContext<T>());
#else
            => JsonSerializer.Serialize<T>(obj, Constants.Json.JsonOptions);
#endif

        /// <summary>Deserializes an object as the library does: with the serializer context of <typeparamref name="T" />, where there is source generation.</summary>
        public static T? DeserializeObject<T>(string json) where T : class
#if NET6_0_OR_GREATER
            => JsonSerializer.Deserialize(json, typeof(T), JsonSerializerContextFactory.GetContext<T>()) as T;
#else
            => JsonSerializer.Deserialize<T>(json, Constants.Json.JsonOptions);
#endif

        /// <summary>
        /// Creates options to test a converter alone, e.g. with an enum or a DateTime as the root value. They enable the reflection
        /// explicitly, because the tests run without the reflection of System.Text.Json, like a Native AOT application.
        /// </summary>
        public static JsonSerializerOptions CreateConverterOptions(params JsonConverter[] converters)
        {
            var options = new JsonSerializerOptions
            {
#if NET7_0_OR_GREATER
                TypeInfoResolver = new DefaultJsonTypeInfoResolver()
#endif
            };

            foreach (JsonConverter converter in converters)
                options.Converters.Add(converter);

            return options;
        }

        public static DateTime ParseUTCDateTime(string dateTime)
            => DateTime.Parse(dateTime, CultureInfo.InvariantCulture).ToUniversalTime();

#if NET7_0_OR_GREATER
        public static DateOnly ParseDate(string date) => DateOnly.Parse(date, CultureInfo.InvariantCulture);

        public static TimeOnly ParseTime(string time) => TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
#endif

        // The fixture paths are written with '/' (e.g. "Users/profile.json"), which is a directory separator on every platform.
        private static string GetJsonFilepath(string jsonFilename)
            => Path.Combine(GetLocation(), "..", "..", "..", "..", "JsonData", jsonFilename);

        private static string GetLocation() => _location ??= GetExecutingAssemblyDirectory();

        private static string GetExecutingAssemblyDirectory()
        {
#if TRAKT_NET_4XX_FRAMEWORK_TARGET
            string assemblyPath = new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath;
#else
            string assemblyPath = Assembly.GetExecutingAssembly().Location;
#endif
            return Path.GetDirectoryName(assemblyPath)
                ?? throw new InvalidOperationException($"cannot determine the directory of '{assemblyPath}'");
        }

        public static async Task<string> BuildEncodedAuthorizeUrl(string clientID, string redirectUri, string? state = null,
                                                                   bool? showSignupPage = null, bool? forceLoginPrompt = null,
                                                                   string? codeChallenge = null)
        {
            const string baseUrl = Constants.Api.BaseAuthorizationURL;

            var uriParams = new Dictionary<string, string>
            {
                ["response_type"] = "code",
                ["client_id"] = clientID,
                ["redirect_uri"] = redirectUri
            };

            if (!string.IsNullOrEmpty(state))
                uriParams["state"] = state!;

            if (showSignupPage.HasValue)
                uriParams.Add("signup", showSignupPage.Value.ToString().ToLowerInvariant());

            if (forceLoginPrompt.HasValue && forceLoginPrompt.Value)
                uriParams.Add("prompt", "login");

            if (!string.IsNullOrEmpty(codeChallenge))
            {
                uriParams.Add("code_challenge", codeChallenge!);
                uriParams.Add("code_challenge_method", TraktPkce.S256);
            }

            var encodedUriContent = new FormUrlEncodedContent(uriParams);
            string encodedUri = await encodedUriContent.ReadAsStringAsync();

            return $"{baseUrl}oauth/authorize?{encodedUri}";
        }
    }
}
