using System.Text;
using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>Represents the payload to retrieve an authorization token with an authorization code.</summary>
    public record class TraktAuthorizationPost
    {
        /// <summary>Gets or sets the authorization code.</summary>
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>Gets or sets the PKCE code verifier.</summary>
        [JsonPropertyName("code_verifier")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CodeVerifier { get; set; }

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
        public string GrantType { get; set; } = "authorization_code";

        /// <summary>Validates the post data.</summary>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNullOrWhiteSpace(Code, "code not valid", true);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientID, "client id not valid", true);

            if (CodeVerifier is null)
            {
                // Classic flow: the client secret is required.
                ArgumentValidator.ThrowIfNullOrWhiteSpace(ClientSecret, "client secret not valid", true);
            }
            else
            {
                // PKCE flow: any non-null verifier (also empty or whitespace) must be valid, because it will be sent.
                TraktPkce.ThrowIfInvalidCodeVerifier(CodeVerifier, nameof(CodeVerifier));

                ArgumentValidator.ThrowIfProvidedAndInvalid(ClientSecret, "client secret not valid");
            }

            ArgumentValidator.ThrowIfNullOrWhiteSpace(RedirectUri, "redirect uri not valid", true);
        }

        /// <summary>
        /// Prints the members for <see cref="object.ToString" />, with the code, code verifier and client secret replaced by <c>***</c>, so that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, because members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("Code = ").Append(SecretFormatter.Redact(Code))
                .Append(", CodeVerifier = ").Append(SecretFormatter.Redact(CodeVerifier))
                .Append(", ClientID = ").Append(ClientID)
                .Append(", ClientSecret = ").Append(SecretFormatter.Redact(ClientSecret))
                .Append(", RedirectUri = ").Append(RedirectUri)
                .Append(", GrantType = ").Append(GrantType);
            return true;
        }
    }
}
