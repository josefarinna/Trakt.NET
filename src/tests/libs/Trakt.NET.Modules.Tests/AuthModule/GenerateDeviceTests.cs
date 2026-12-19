using System.Net;

namespace TraktNET.AuthModule
{
    public sealed class GenerateDeviceTests
    {
        private const string GetDeviceUri = "oauth/device/code";
        private const string RequestContent = """{"client_id":"traktClientID"}""";

        [Fact]
        public async Task TestGenerateDevice()
        {
            string deviceJson = TestUtility.SerializeObject(TestConstants.MockDevice);
            deviceJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(GetDeviceUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetDeviceUri, RequestContent, deviceJson);
            TraktResponse<TraktDevice> response = await client.Auth.GenerateDeviceAsync(TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Fact]
        public async Task TestGenerateDeviceWithClientID()
        {
            string deviceJson = TestUtility.SerializeObject(TestConstants.MockDevice);
            deviceJson.ShouldNotBeNullOrEmpty();

            TraktClient client = ModuleTestUtility.GetOAuthClient(GetDeviceUri);
            ModuleTestUtility.AddMockExpectationResponse(client, GetDeviceUri, RequestContent, deviceJson);
            TraktResponse<TraktDevice> response = await client.Auth.GenerateDeviceAsync(TestConstants.ClientID, TestContext.Current.CancellationToken);

            ValidateResponse(response, client);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotFound, typeof(TraktApiAuthenticationDeviceException))]
        public async Task TestGenerateDeviceThrowsApiException(HttpStatusCode statusCode, Type exceptionType)
        {
            TraktClient client = ModuleTestUtility.GetOAuthClient(GetDeviceUri, statusCode, true);

            Func<Task<TraktResponse<TraktDevice>>> act = () => client.Auth.GenerateDeviceAsync(TestContext.Current.CancellationToken);
            (await act.ShouldThrowAsync(exceptionType)).ShouldBeOfType(exceptionType);
        }

        private static void ValidateResponse(TraktResponse<TraktDevice> response, TraktClient client)
        {
            response.ShouldNotBeNull();
            response.IsSuccess.ShouldBeTrue();
            response.HasValue.ShouldBeTrue();
            response.Content.ShouldNotBeNull();

            TraktDevice responseDevice = response.Content;
            responseDevice.DeviceCode.ShouldBe(TestConstants.MockDevice.DeviceCode);
            responseDevice.UserCode.ShouldBe(TestConstants.MockDevice.UserCode);
            responseDevice.VerificationUrl.ShouldBe(TestConstants.MockDevice.VerificationUrl);
            responseDevice.ExpiresInSeconds.ShouldBe(TestConstants.MockDevice.ExpiresInSeconds);
            responseDevice.IntervalInSeconds.ShouldBe(TestConstants.MockDevice.IntervalInSeconds);

            responseDevice.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));

            responseDevice.IsExpiredUnused.ShouldBeFalse();
            responseDevice.IsValid.ShouldBeTrue();

            client.Device.ShouldNotBeNull();
            client.Device.DeviceCode.ShouldBe(responseDevice.DeviceCode);
            client.Device.UserCode.ShouldBe(responseDevice.UserCode);
            client.Device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        }
    }
}
