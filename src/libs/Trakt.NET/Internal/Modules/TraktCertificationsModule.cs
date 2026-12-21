namespace TraktNET
{
    /// <summary>
    /// Provides access to data retrieving methods specific to certifications.
    /// <para>This module contains all methods of the "Trakt API Documentation - Certification" section.</para>
    /// </summary>
    public sealed partial class TraktCertificationsModule
    {
        private readonly TraktContext _context;

        internal TraktCertificationsModule(TraktContext context)
        {
            ArgumentValidator.ThrowIfNull(context);
            _context = context;
        }

        private Task<TraktResponse<TraktCertifications>> GetMovieCertificationsImplAsync(CancellationToken cancellationToken = default)
        {
            var request = new CertificationsMoviesGetRequest();
            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCertifications>(_context, request, cancellationToken);
        }

        private Task<TraktResponse<TraktCertifications>> GetShowCertificationsImplAsync(CancellationToken cancellationToken = default)
        {
            var request = new CertificationsShowsGetRequest();
            return RequestHandler.ExecuteSingleItemRequestAsync<TraktCertifications>(_context, request, cancellationToken);
        }
    }
}
