#if NET8_0_OR_GREATER
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
#elif NET6_0_OR_GREATER
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
#else
using System.Net.Http.Json;
#endif

namespace TraktNET
{
    /// <summary>Creates the JSON content of the request bodies.</summary>
    internal static class JsonContentFactory
    {
        /// <summary>
        /// Creates the JSON content of <paramref name="payload"/>, serialized with the metadata
        /// of the source generation context in which its runtime type is registered.
        /// </summary>
        /// <param name="payload">The object sent as request body.</param>
        /// <returns>The JSON content of <paramref name="payload"/>.</returns>
        /// <exception cref="NotSupportedException">The runtime type of <paramref name="payload"/> is not registered in any serializer context.</exception>
        internal static HttpContent Create(object payload)
        {
            Type payloadType = payload.GetType();

#if NET8_0_OR_GREATER
            JsonTypeInfo typeInfo = GetTypeInfo(JsonSerializerContextFactory.GetContext(payloadType), payloadType);
            return JsonContent.Create(payload, typeInfo);
#elif NET6_0_OR_GREATER
            // JsonContent has no overload with source generation metadata before .NET 8.
            JsonSerializerContext context = JsonSerializerContextFactory.GetContext(payloadType);

            var content = new ByteArrayContent(JsonSerializer.SerializeToUtf8Bytes(payload, payloadType, context));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
            return content;
#else
            return JsonContent.Create(payload, payloadType, options: Constants.Json.JsonOptions);
#endif
        }

#if NET8_0_OR_GREATER
        /// <summary>Gets the metadata of <paramref name="type"/> from <paramref name="context"/>.</summary>
        /// <param name="context">The serializer context in which <paramref name="type"/> is registered.</param>
        /// <param name="type">The type to serialize.</param>
        /// <returns>The metadata of <paramref name="type"/>.</returns>
        /// <exception cref="NotSupportedException"><paramref name="context"/> has no metadata of <paramref name="type"/>.</exception>
        internal static JsonTypeInfo GetTypeInfo(JsonSerializerContext context, Type type)
            => context.GetTypeInfo(type)
                ?? throw new NotSupportedException($"Json type {type.FullName} has no metadata in its json serializer context.");
#endif
    }
}
