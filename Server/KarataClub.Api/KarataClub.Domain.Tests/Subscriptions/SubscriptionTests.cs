using KarataClub.Tests.Common;
using KarataClub.Tests.Common.Subscriptions;

namespace KarataClub.Domain.Tests.Subscriptions;

public class SubscriptionTests
{
    [Fact]
    public void CreateSubscription_ShouldPass_ForValidData()
    {
        decimal fees = 10;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = date.AddDays(10);
        DateTimeOffset startDate = date;
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        var result = SubscriptionFactory.Create(paymentId, memberId, startDate, endDate, fees);
        Assert.True(result.IsSuccess);
        var subscription = result.Value;
        Assert.NotNull(subscription);
        Assert.Equal(subscription.Fees, fees);
        Assert.Equal(subscription.EndDate, endDate);
        Assert.Equal(subscription.StartDate, startDate);
        Assert.Equal(subscription.MemberId, memberId);
        Assert.Equal(subscription.PaymentId, paymentId);
    }
    [Fact]
    public void CreateSubscription_ShouldFail_ForInValidDate()
    {
        decimal fees = 10;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = date;
        DateTimeOffset startDate = date;
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        var result = SubscriptionFactory.Create(paymentId, memberId, startDate, endDate, fees);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public void CreateSubscription_ShouldFail_ForInValidMemberId()
    {
        decimal fees = 10;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = date;
        DateTimeOffset startDate = date;
        Guid memberId = Guid.Empty;
        Guid paymentId = Guid.NewGuid();
        var result = SubscriptionFactory.Create(paymentId, memberId, startDate, endDate, fees);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public void CreateSubscription_ShouldFail_ForInValidPaymentId()
    {
        decimal fees = 10;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = date;
        DateTimeOffset startDate = date;
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.Empty;
        var result = SubscriptionFactory.Create(paymentId, memberId, startDate, endDate, fees);
        Assert.True(result.IsFailure);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(100000)]
    public void CreateSubscription_ShouldFail_ForInValidFees(decimal fees)
    {
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = date;
        DateTimeOffset startDate = date;
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        var result = SubscriptionFactory.Create(paymentId, memberId, startDate, endDate, fees);
        Assert.True(result.IsFailure);
    }
}