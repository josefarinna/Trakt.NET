namespace TraktNET
{
    /// <summary>
    /// Exception, that will be thrown, if there is an error during authentication, and base class of
    /// <see cref="TraktApiAuthenticationOAuthException" /> and <see cref="TraktApiAuthenticationDeviceException" />,
    /// so that it catches every authentication error.
    /// </summary>
    public partial class TraktApiAuthenticationException : TraktApiException
    {
    }
}
