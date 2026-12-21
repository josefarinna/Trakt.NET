namespace TraktNET.Json.Authentication
{
    public sealed class TraktAuthorizationPollPostTests
    {
        [Fact]
        public void TestTraktAuthorizationPollPostDefaultConstructor()
        {
            var post = new TraktAuthorizationPollPost();

            post.Device.ShouldBeNull();
            post.Code.ShouldBeNull();
            post.ClientID.ShouldBeNull();
            post.ClientSecret.ShouldBeNull();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostCodeProperty()
        {
            var post = new TraktAuthorizationPollPost();

            // When Device is null, Code returns the manually set value
            post.Code = "customCode";
            post.Code.ShouldBe("customCode");

            // When Device is set, Code returns Device.DeviceCode
            post.Device = new TraktDevice
            {
                DeviceCode = TestConstants.MockDeviceCode
            };
            post.Code.ShouldBe(TestConstants.MockDeviceCode);

            // When Device is cleared, Code returns the backing field value
            post.Device = null;
            post.Code.ShouldBe("customCode");
        }

        [Fact]
        public void TestTraktAuthorizationPollPostValidateSuccess()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldNotThrow();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsNull()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = null!,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsExpiredUnused()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = 0,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostValidateThrowsExceptionWhenDeviceIsInvalid()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = "",
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<TraktRequestValidationException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("client id with spaces")]
        public void TestTraktAuthorizationPollPostValidateThrowsExceptionWhenClientIDIsInvalid(string? clientId)
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = clientId,
                ClientSecret = TestConstants.ClientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<ArgumentException>();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostValidateSuccessWithoutClientSecret()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = null
            };

            Action act = () => post.Validate();
            act.ShouldNotThrow();
        }

        [Fact]
        public async Task TestTraktAuthorizationPollPostSerialization()
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = TestConstants.MockDevice,
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Authentication\\authorizationpollpost_request.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Fact]
        public async Task TestTraktAuthorizationPollPostSerializationOmitsNullClientSecret()
        {
            var post = new TraktAuthorizationPollPost
            {
                Code = TestConstants.MockDeviceCode,
                ClientID = TestConstants.ClientID,
                ClientSecret = null
            };

            string expectedJson = await TestUtility.GetMinifiedJsonFileContentAsync("Authentication\\authorizationpollpost_request_minimal.json");
            TestUtility.SerializeObject(post).ShouldBe(expectedJson);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("client secret with spaces")]
        public void TestTraktAuthorizationPollPostValidateThrowsExceptionWhenClientSecretIsInvalid(string? clientSecret)
        {
            var post = new TraktAuthorizationPollPost
            {
                Device = new TraktDevice
                {
                    DeviceCode = TestConstants.MockDeviceCode,
                    UserCode = TestConstants.MockUserCode,
                    VerificationUrl = TestConstants.DeviceVerificationURL,
                    ExpiresIn = TestConstants.DeviceExpiresIn,
                    Interval = TestConstants.DeviceInterval
                },
                ClientID = TestConstants.ClientID,
                ClientSecret = clientSecret
            };

            Action act = () => post.Validate();
            act.ShouldThrow<ArgumentException>();
        }

        [Fact]
        public void TestTraktAuthorizationPollPostToStringRedactsSecrets()
        {
            var post = new TraktAuthorizationPollPost
            {
                Code = "deviceCode",
                ClientID = TestConstants.ClientID,
                ClientSecret = TestConstants.ClientSecret
            };

            post.ToString().ShouldBe($"TraktAuthorizationPollPost {{ Device = , Code = ***, ClientID = {TestConstants.ClientID}, ClientSecret = *** }}");

            post.Device = new TraktDevice { DeviceCode = "deviceCode" };
            post.ToString().ShouldNotContain("deviceCode");
        }
    }
}

