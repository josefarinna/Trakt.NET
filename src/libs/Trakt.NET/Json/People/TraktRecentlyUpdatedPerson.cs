using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <summary>An updated Trakt person.</summary>
    public record class TraktRecentlyUpdatedPerson
    {
        /// <summary>Gets or sets the UTC datetime, when the <see cref="Person" /> was updated.</summary>
        [JsonPropertyName("updated_at")]
        public DateTime? RecentlyUpdatedAt { get; set; }

        /// <summary>Gets or sets the Trakt person. See also <seealso cref="TraktPerson" />.<para>Nullable</para></summary>
        public TraktPerson? Person { get; set; }

        /// <inheritdoc cref="TraktPersonMinimal.Name" />
        [JsonIgnore]
        public string? Name
        {
            get => Person?.Name;
            set => Person?.Name = value;
        }

        /// <inheritdoc cref="TraktPersonMinimal.IDs" />
        [JsonIgnore]
        public TraktPersonIDs? IDs
        {
            get => Person?.IDs;
            set => Person?.IDs = value;
        }

        /// <inheritdoc cref="TraktPerson.Biography" />
        [JsonIgnore]
        public string? Biography
        {
            get => Person?.Biography;
            set => Person?.Biography = value;
        }

#if NET7_0_OR_GREATER
        /// <inheritdoc cref="TraktPerson.Birthday" />
        [JsonIgnore]
        public DateOnly? Birthday
        {
            get => Person?.Birthday;
            set => Person?.Birthday = value;
        }
#else
        /// <inheritdoc cref="TraktPerson.Birthday" />
        [JsonIgnore]
        public DateTime? Birthday
        {
            get => Person?.Birthday;
            set => Person?.Birthday = value;
        }
#endif

#if NET7_0_OR_GREATER
        /// <inheritdoc cref="TraktPerson.Death" />
        [JsonIgnore]
        public DateOnly? Death
        {
            get => Person?.Death;
            set => Person?.Death = value;
        }
#else
        /// <inheritdoc cref="TraktPerson.Death" />
        [JsonIgnore]
        public DateTime? Death
        {
            get => Person?.Death;
            set => Person?.Death = value;
        }
#endif

        /// <inheritdoc cref="TraktPerson.Age" />
        [JsonIgnore]
        public int Age => Person != null ? Person.Age : 0;

        /// <inheritdoc cref="TraktPerson.Birthplace" />
        [JsonIgnore]
        public string? Birthplace
        {
            get => Person?.Birthplace;
            set => Person?.Birthplace = value;
        }

        /// <inheritdoc cref="TraktPerson.Homepage" />
        [JsonIgnore]
        public string? Homepage
        {
            get => Person?.Homepage;
            set => Person?.Homepage = value;
        }

        /// <inheritdoc cref="TraktPerson.Gender" />
        [JsonIgnore]
        public TraktGender? Gender
        {
            get => Person?.Gender;
            set => Person?.Gender = value;
        }

        /// <inheritdoc cref="TraktPerson.KnownForDepartment" />
        [JsonIgnore]
        public TraktKnownForDepartment? KnownForDepartment
        {
            get => Person?.KnownForDepartment;
            set => Person?.KnownForDepartment = value;
        }

        /// <inheritdoc cref="TraktPerson.SocialIDs" />
        [JsonIgnore]
        public TraktPersonSocialIDs? SocialIDs
        {
            get => Person?.SocialIDs;
            set => Person?.SocialIDs = value;
        }

        /// <inheritdoc cref="TraktPerson.UpdatedAt" />
        [JsonIgnore]
        public DateTime? UpdatedAt
        {
            get => Person?.UpdatedAt;
            set => Person?.UpdatedAt = value;
        }

        /// <inheritdoc cref="TraktPersonMinimal.Images" />
        [JsonIgnore]
        public TraktPersonImages? Images
        {
            get => Person?.Images;
            set => Person?.Images = value;
        }
    }
}
