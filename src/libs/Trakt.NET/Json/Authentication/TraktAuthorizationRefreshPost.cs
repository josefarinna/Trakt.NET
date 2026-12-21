using System.Text;
using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>Represents the payload to refresh an authorization token.</summary>
    public record class TraktAuthorizationRefreshPost
    {
        /// <summary>Gets or sets the refresh token.</summary>
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret.</summary>
        [JsonPropertyName("client_secret")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ClientSecret { get; set; }

        /// <summary>Gets or sets the redirect URI.</summary>
        [JsonPropertyName("redirect_uri")]
        public string? RedirectUri { get; set; }

        /// <summary>Gets or sets the grant type.</summary>
        [JsonPropertyName("grant_type")]
        public string GrantType { get; set; } = "refresh_token";

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(RefreshToken, "refresh token not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);

            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");

            ArgumentValidator.ThrowIfNullOrWhiteSpace(RedirectUri, "redirect uri not valid", true);
        }

        /// <summary>
        /// Prints the members for <see cref="object.ToString" />, with the refresh token and client secret replaced by <c>***</c>, so that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, because members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("RefreshToken = ").Append(SecretFormatter.Redact(RefreshToken))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret))
                .Append(", RedirectUri = ").Append(RedirectUri)
                .Append(", GrantType = ").Append(GrantType);
            return true;
        }
    }
}
