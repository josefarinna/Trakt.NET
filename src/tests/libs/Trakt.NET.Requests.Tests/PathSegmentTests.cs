namespace TraktNET
{
    // The values of the URI path (placeholders and string request parameters) are escaped, so they can't add path segments,
    // a query or a fragment, and dot segments are rejected, as they would remove segments of the path even escaped.
    public sealed class PathSegmentTests
    {
        [Theory]
        [InlineData("the-dark-knight-2008", null, "movies/the-dark-knight-2008/releases")]
        [InlineData("me/../../sync", null, "movies/me%2F..%2F..%2Fsync/releases")]
        [InlineData("a?b=c&d#e", null, "movies/a%3Fb%3Dc%26d%23e/releases")]
        [InlineData("123", "us", "movies/123/releases/us")]
        [InlineData("123", "us/../../sync?x=1#y", "movies/123/releases/us%2F..%2F..%2Fsync%3Fx%3D1%23y")]
        public void TestPlaceholderAndParameterAreEscaped(string id, string? country, string expectedURIPath)
        {
            var request = new MovieReleasesGetRequest
            {
                Id = id,
                Country = country
            };

            request.Validate();
            request.BuildUri();
            request.RequestUri.ShouldNotBeNull().OriginalString.ShouldBe(expectedURIPath);
        }

        [Fact]
        public void TestRequiredParameterIsEscaped()
        {
            var request = new SearchIDLookupGetRequest
            {
                IdType = TraktSearchIDType.ImDB,
                LookupId = "tt0468569/../../sync"
            };

            request.Validate();
            request.BuildUri();
            request.RequestUri.ShouldNotBeNull().OriginalString.ShouldBe("search/imdb/tt0468569%2F..%2F..%2Fsync");
        }

        [Theory]
        [InlineData(".")]
        [InlineData("..")]
        public void TestPlaceholderDotSegmentThrowsValidationException(string id)
        {
            var request = new MovieReleasesGetRequest { Id = id };
            Should.Throw<TraktRequestValidationException>(request.Validate);
        }

        [Theory]
        [InlineData(".")]
        [InlineData("..")]
        public void TestOptionalParameterDotSegmentThrowsValidationException(string country)
        {
            var request = new MovieReleasesGetRequest { Id = "123", Country = country };
            Should.Throw<TraktRequestValidationException>(request.Validate);
        }

        [Theory]
        [InlineData(".")]
        [InlineData("..")]
        public void TestRequiredParameterDotSegmentThrowsValidationException(string lookupID)
        {
            var request = new SearchIDLookupGetRequest { IdType = TraktSearchIDType.ImDB, LookupId = lookupID };
            Should.Throw<TraktRequestValidationException>(request.Validate);
        }

        [Fact]
        public void TestUnverifiedPlaceholderDotSegmentThrowsValidationException()
        {
            var request = new CalendarUserShowsGetRequest { StartDate = "..", Days = 7 };
            Should.Throw<TraktRequestValidationException>(request.Validate);
        }
    }
}
