using System.Text.Json.Serialization;

namespace TraktNET
{
    /// <inheritdoc />
    public record class TraktPerson : TraktPersonMinimal
    {
        /// <summary>
        /// The collection of social IDs for the person for various web services.
        /// See also <seealso cref="TraktPersonSocialIDs" />.
        /// </summary>
        [JsonPropertyName("social_ids")]
        public TraktPersonSocialIDs? SocialIDs { get; set; }

        /// <summary>
        /// The biography of the person.
        /// <para>Includes markdown links to movies and shows only when requesting extended info <see cref="TraktExtendedInfo.Markdown"/>.</para>
        /// </summary>
        public string? Biography { get; set; }

#if NET7_0_OR_GREATER
        /// <summary>The date when the person was born.</summary>
        public DateOnly? Birthday { get; set; }
#else
        /// <summary>The UTC datetime when the person was born.</summary>
        public DateTime? Birthday { get; set; }
#endif

#if NET7_0_OR_GREATER
        /// <summary>The date when the person died.</summary>
        public DateOnly? Death { get; set; }
#else
        /// <summary>The UTC datetime when the person died.</summary>
        public DateTime? Death { get; set; }
#endif

        /// <summary>Returns the age of the person, if <see cref="Birthday" /> is set, otherwise zero.</summary>
        [JsonIgnore]
        public int Age
        {
            get
            {
                if (Birthday.HasValue)
                {
                    if (Death.HasValue)
                        return Birthday.YearsBetween(Death);

                    // The birthday is a calendar date, so the age changes with the local date, not with the date in UTC.
#if NET7_0_OR_GREATER
                    return Birthday.YearsBetween(DateOnly.FromDateTime(DateTime.Today));
#else
                    return Birthday.YearsBetween(DateTime.Today);
#endif
                }

                return 0;
            }
        }

        /// <summary>The birthplace of the person.</summary>
        public string? Birthplace { get; set; }

        /// <summary>The web address of the homepage of the person.</summary>
        public string? Homepage { get; set; }

        /// <summary>The known department of the person. See also <seealso cref="TraktKnownForDepartment" />.</summary>
        public TraktKnownForDepartment? KnownForDepartment { get; set; }

        /// <summary>The gender of the person. See also <seealso cref="TraktGender" />.</summary>
        public TraktGender? Gender { get; set; }

        /// <summary>Gets or sets when the person was lastly updated.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Gets or sets whether users can follow this person. Only returned when getting a single person.</summary>
        public bool? Followable { get; set; }
    }
}
