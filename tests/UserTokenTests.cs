using System;
using FluentAssertions;
using NUnit.Framework;
using StreamChat.Clients;

namespace StreamChatTests
{
    /// <summary>Tests for the user token guard in <see cref="UserClient"/>. They need no server.</summary>
    [TestFixture]
    public class UserTokenTests
    {
        private readonly IUserClient _userClient =
            new StreamClientFactory("key", "a-test-secret-of-at-least-32-bytes").GetUserClient();

        [Test]
        public void TestTokenIsCreatedForUser()
            => _userClient.CreateToken("jane").Split('.').Should().HaveCount(3);

        [TestCase(null)]
        [TestCase("")]
        public void TestTokenRequiresUserId(string userId)
        {
            Action withoutExpiration = () => _userClient.CreateToken(userId);
            Action withExpiration = () => _userClient.CreateToken(userId, expiration: DateTimeOffset.UtcNow.AddHours(1));

            withoutExpiration.Should().Throw<ArgumentException>();
            withExpiration.Should().Throw<ArgumentException>();
        }
    }
}
