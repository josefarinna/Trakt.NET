using System.Text;
using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>Represents the payload to revoke an authorization token.</summary>
    public record class TraktAuthorizationRevokePost
    {
        /// <summary>Gets or sets the token to revoke.</summary>
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        /// <summary>Gets or sets the client ID.</summary>
        [JsonPropertyName("client_id")]
        public string? ClientID { get; set; }

        /// <summary>Gets or sets the client secret.</summary>
        [JsonPropertyName("client_secret")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ClientSecret { get; set; }

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(Token, "access token not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);

            ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");
        }

        /// <summary>
        /// Prints the members for <see cref="object.ToString" />, with the token and client secret replaced by <c>***</c>, so that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, because members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("Token = ").Append(SecretFormatter.Redact(Token))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret));
            return true;
        }
    }
}
