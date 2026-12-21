namespace TraktNET
{
    /// <summary>Represents the avatar data to update for a user.</summary>
    public record class TraktUserAvatarPost
    {
        /// <summary>Gets or sets the user object containing the avatar.</summary>
        public TraktUserAvatarPostUser? User { get; set; }

        /// <summary>Validates this instance, before it is sent to the Trakt API.</summary>
        /// <exception cref="TraktPostValidationException">Thrown, if this instance is not valid.</exception>
        public void Validate()
        {
            ArgumentValidator.ThrowIfNull(User);
            ArgumentValidator.ThrowIfNullOrWhiteSpace(User!.Avatar, "user avatar must not be null or empty or only whitespace");
        }
    }
}
