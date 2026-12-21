using System.Text;
using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>A Trakt device response.</summary>
    public record class TraktDevice
    {
        /// <summary>The actual device code.</summary>
        public string? DeviceCode { get; set; }

        /// <summary>The user code.</summary>
        public string? UserCode { get; set; }

        /// <summary>The verification URL.</summary>
        public string? VerificationUrl { get; set; }

        /// <summary>The seconds, after which this device will expire.</summary>
        public uint? ExpiresIn { get; set; }

        /// <summary>The interval, at which the access token should be polled.</summary>
        public uint? Interval { get; set; }

        /// <summary>The seconds, after which this device will expire.</summary>
        [JsonIgnore]
        public uint ExpiresInSeconds => ExpiresIn ?? 0;

        /// <summary>The interval, at which the access token should be polled.</summary>
        [JsonIgnore]
        public uint IntervalInSeconds => Interval ?? 0;

        /// <summary>The UTC DateTime, when this device was created.</summary>
        [JsonIgnore]
        public DateTime CreatedAt { get; }

        /// <summary>Gets, whether this device is expired without actually using it for polling for an access token.</summary>
        [JsonIgnore]
        public bool IsExpiredUnused => CreatedAt.AddSeconds(ExpiresInSeconds) <= DateTime.UtcNow;

        /// <summary>
        /// Returns, whether this device is valid.
        /// <para>
        /// A Trakt device is valid, as long as the actual <see cref="DeviceCode" />
        /// is neither null nor empty and as long as this device is not expired.
        /// <para>See also <seealso cref="ExpiresInSeconds" />.<para /></para>
        /// See also <seealso cref="IsExpiredUnused" />.
        /// </para>
        /// </summary>
        [JsonIgnore]
        public bool IsValid => !string.IsNullOrWhiteSpace(DeviceCode) && !string.IsNullOrWhiteSpace(UserCode)
            && !string.IsNullOrWhiteSpace(VerificationUrl) && !IsExpiredUnused && IntervalInSeconds > 0;

        /// <summary>Initializes a new <see cref="TraktDevice" />, created now (UTC).</summary>
        public TraktDevice() => CreatedAt = DateTime.UtcNow;

        /// <summary>
        /// Gets a string representation of the device with its user code, which is shown to the user, and without its device code,
        /// so that it can be logged (e.g. "ABCD1234 (valid until ...)").
        /// </summary>
        /// <returns>A string representation of the device.</returns>
        public override string ToString()
        {
            string value = IsValid ? UserCode! : "no valid device code";
            value += IsExpiredUnused ? " (expired unused)" : $" (valid until {CreatedAt.AddSeconds(ExpiresInSeconds)})";
            return value;
        }

        /// <summary>
        /// Prints the members for the <see cref="object.ToString" /> of a derived record, with the device code replaced by <c>***</c>,
        /// so that it can be logged.
        /// </summary>
        /// <param name="builder">The builder of the string representation.</param>
        /// <returns><see langword="true" />, because members were printed.</returns>
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            builder.Append("DeviceCode = ").Append(SecretFormatter.Redact(DeviceCode))
                .Append(", UserCode = ").Append(UserCode)
                .Append(", VerificationUrl = ").Append(VerificationUrl)
                .Append(", ExpiresIn = ").Append(ExpiresIn)
                .Append(", Interval = ").Append(Interval)
                .Append(", CreatedAt = ").Append(CreatedAt);
            return true;
        }

        [JsonIgnore]
        internal uint IntervalInMilliseconds => IntervalInSeconds * 1000;
    }
}
