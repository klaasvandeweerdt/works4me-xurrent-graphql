using System;
using System.Threading;
using System.Threading.Tasks;
using Works4me.Xurrent.GraphQL.Utilities;
using Xunit;

namespace Works4me.Xurrent.GraphQL.Tests.Unit.Utilities
{
    public class RateLimiterSpecs
    {
        [Fact]
        public void Configure_Throws_WhenMaxRequestsIsZero()
        {
            ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                RateLimiter.Configure(0, TimeSpan.FromSeconds(1)));

            Assert.Equal("maxRequestsPerToken", exception.ParamName);
        }

        [Fact]
        public void Configure_Throws_WhenWindowIsZero()
        {
            ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                RateLimiter.Configure(1, TimeSpan.Zero));

            Assert.Equal("window", exception.ParamName);
        }

        [Fact]
        public async Task WaitForToken_Throws_WhenTokenIsNull()
        {
            CancellationTokenSource cts = new();

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                RateLimiter.Instance.WaitForToken(null, cts.Token));
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
        }

        [Fact]
        public async Task WaitForToken_AllowsFirstRequestImmediately()
        {
            AuthenticationToken token = new("my-token#1");
            CancellationTokenSource cts = new();

            await RateLimiter.Instance.WaitForToken(token, cts.Token);

            Assert.True(true);
        }

        [Fact]
        public async Task WaitForToken_RespectsRetryAfter()
        {
            AuthenticationToken token = new("my-token#2");
            token.UpdateRetryAfter(1);

            CancellationTokenSource cts = new();
            DateTimeOffset start = DateTimeOffset.UtcNow;

            await RateLimiter.Instance.WaitForToken(token, cts.Token);

            TimeSpan elapsed = DateTimeOffset.UtcNow - start;
            Assert.True(elapsed >= TimeSpan.FromSeconds(1), $"Elapsed: {elapsed.TotalMilliseconds}ms, expected at least 1000ms.");
        }

        [Fact]
        public async Task WaitForToken_RechecksRetryAfter_WhenSetDuringWindowWait()
        {
            AuthenticationToken token = new($"my-token#{Guid.NewGuid():N}");
            RateLimiter rateLimiter = RateLimiter.Instance;

            for (int i = 0; i < 19; i++)
                await rateLimiter.WaitForToken(token, TestContext.Current.CancellationToken);

            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
            Task waitTask = rateLimiter.WaitForToken(token, cts.Token);
            await Task.Delay(TimeSpan.FromMilliseconds(100), TestContext.Current.CancellationToken);
            token.UpdateRetryAfter(30);

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);
                Assert.False(waitTask.IsCompleted, "The wait should observe RetryAfter updated while it was waiting for a rate-limit permit.");
            }
            finally
            {
                cts.Cancel();
            }

            await Assert.ThrowsAsync<OperationCanceledException>(() => waitTask);
        }

        [Fact]
        public async Task WaitForToken_RespectsCancellation_WhenRetryAfterIsSet()
        {
            AuthenticationToken token = new("my-token#3");
            token.UpdateRetryAfter(5); 

            CancellationTokenSource cts = new();
            cts.Cancel();

            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                RateLimiter.Instance.WaitForToken(token, cts.Token));
        }
    }
}
