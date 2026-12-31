namespace TraktNET.Json.Syncs
{
    public sealed class TraktSyncPeopleLastActivitiesTests
    {
        [Fact]
        public void TestTraktSyncPeopleLastActivitiesDefaultConstructor()
        {
            var peopleLastActivities = new TraktSyncPeopleLastActivities();

            peopleLastActivities.FollowedAt.ShouldBeNull();
            peopleLastActivities.HiddenAt.ShouldBeNull();
        }
    }
}

