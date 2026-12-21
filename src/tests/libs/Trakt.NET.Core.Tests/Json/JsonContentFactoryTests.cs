#if TRAKT_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace TraktNET.Json
{
    public sealed class JsonContentFactoryTests
    {
        [Fact]
        public async Task TestCreateSerializesPayloadAsJson()
        {
            var post = new TraktListItemUpdatePost { Notes = "notes" };

            using HttpContent content = JsonContentFactory.Create(post);

            content.Headers.ContentType.ShouldNotBeNull().MediaType.ShouldBe("application/json");
            content.Headers.ContentType.CharSet.ShouldBe("utf-8");
#if TRAKT_NET_4XX_FRAMEWORK_TARGET
            string json = await content.ReadAsStringAsync();
#else
            string json = await content.ReadAsStringAsync(TestContext.Current.CancellationToken);
#endif
            json.ShouldBe("""{"notes":"notes"}""");
        }

        // The body is serialized with the metadata of its runtime type, not of the declared type (object).
        [Fact]
        public async Task TestCreateSerializesRuntimeTypeOfPayload()
        {
            object post = new TraktListItemUpdatePost();

            using HttpContent content = JsonContentFactory.Create(post);

#if TRAKT_NET_4XX_FRAMEWORK_TARGET
            string json = await content.ReadAsStringAsync();
#else
            string json = await content.ReadAsStringAsync(TestContext.Current.CancellationToken);
#endif
            json.ShouldBe("""{"notes":null}""");
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void TestCreateThrowsForTypeWithoutContext()
            => Should.Throw<NotSupportedException>(() => JsonContentFactory.Create(new JsonContentFactoryTests()))
                .Message.ShouldContain(typeof(JsonContentFactoryTests).FullName!);
#endif

#if NET8_0_OR_GREATER
        [Fact]
        public void TestGetTypeInfoFromContextOfType()
            => JsonContentFactory.GetTypeInfo(JsonSerializerContextFactory.GetContext<TraktListItemUpdatePost>(), typeof(TraktListItemUpdatePost))
                .Type.ShouldBe(typeof(TraktListItemUpdatePost));

        [Fact]
        public void TestGetTypeInfoThrowsForTypeNotInContext()
            => Should.Throw<NotSupportedException>(
                () => JsonContentFactory.GetTypeInfo(JsonSerializerContextFactory.GetContext<TraktGenre>(), typeof(TraktListItemUpdatePost)))
                .Message.ShouldContain(typeof(TraktListItemUpdatePost).FullName!);
#endif
    }
}
