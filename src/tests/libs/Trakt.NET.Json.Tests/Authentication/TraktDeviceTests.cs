namespace TraktNET.Json.Authentication
{
    public sealed class TraktDeviceTests
    {
        [Fact]
        public void TestTraktDeviceConstructor()
        {
            var device = new TraktDevice();

            device.DeviceCode.ShouldBeNull();
            device.UserCode.ShouldBeNull();
            device.VerificationUrl.ShouldBeNull();
            device.ExpiresIn.ShouldBeNull();
            device.ExpiresInSeconds.ShouldBe(0U);
            device.Interval.ShouldBeNull();
            device.IntervalInMilliseconds.ShouldBe(0U);
            device.IntervalInSeconds.ShouldBe(0U);
            device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            device.IsValid.ShouldBeFalse();
            device.IsExpiredUnused.ShouldBeTrue();
        }

        [Fact]
        public async Task TestTraktDeviceFromJson()
        {
            TraktDevice? device = await TestUtility.DeserializeJsonAsync<TraktDevice>("Authentication\\device.json");

            device.ShouldNotBeNull();

            device.DeviceCode.ShouldBe("d9c126a7706328d808914cfd1e40274b6e009f684b1aca271b9b3f90b3630d64");
            device.UserCode.ShouldBe("5055CC52");
            device.VerificationUrl.ShouldBe("https://trakt.tv/activate");
            device.ExpiresIn.ShouldBe(600U);
            device.ExpiresInSeconds.ShouldBe(600U);
            device.Interval.ShouldBe(5U);
            device.IntervalInMilliseconds.ShouldBe(5000U);
            device.IntervalInSeconds.ShouldBe(5U);
            device.CreatedAt.ShouldBe(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            device.IsValid.ShouldBeTrue();
            device.IsExpiredUnused.ShouldBeFalse();
        }

        [Fact]
        public void TestTraktDeviceIsValid()
        {
            var device = new TraktDevice();

            device.IsValid.ShouldBeFalse();

            device.DeviceCode = "deviceCode";
            device.IsValid.ShouldBeFalse();

            device.UserCode = "userCode";
            device.IsValid.ShouldBeFalse();

            device.VerificationUrl = "verificationUrl";
            device.IsValid.ShouldBeFalse();

            device.Interval = 1;
            device.IsValid.ShouldBeFalse();

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
            device.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void TestTraktDeviceIsExpiredUnused()
        {
            var device = new TraktDevice();

            device.IsExpiredUnused.ShouldBeTrue();

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
        }

        [Fact]
        public void TestTraktDeviceToString()
        {
            var device = new TraktDevice();

            device.ToString().ShouldBe("no valid device code (expired unused)");

            device.DeviceCode = "deviceCode";
            device.UserCode = "userCode";
            device.VerificationUrl = "https://trakt.tv/activate";
            device.Interval = 5;
            device.ToString().ShouldBe("no valid device code (expired unused)");

            device.ExpiresIn = 600;
            device.IsExpiredUnused.ShouldBeFalse();
            device.ToString().ShouldBe($"{device.UserCode} (valid until {device.CreatedAt.AddSeconds(device.ExpiresInSeconds)})");
            device.ToString().ShouldNotContain("deviceCode");
        }

        // A derived record prints the members of the base record with its PrintMembers, which must not show the device code.
        [Fact]
        public void TestTraktDeviceDerivedRecordToStringRedactsDeviceCode()
        {
            var device = new DerivedDevice
            {
                DeviceCode = "deviceCode",
                UserCode = "userCode",
                VerificationUrl = "https://trakt.tv/activate",
                ExpiresIn = 600,
                Interval = 5,
                Name = "custom"
            };

            device.ToString().ShouldBe("DerivedDevice { DeviceCode = ***, UserCode = userCode, VerificationUrl = https://trakt.tv/activate, "
                + $"ExpiresIn = 600, Interval = 5, CreatedAt = {device.CreatedAt}, Name = custom }}");
        }

        private sealed record class DerivedDevice : TraktDevice
        {
            public string? Name { get; set; }
        }
    }
}
