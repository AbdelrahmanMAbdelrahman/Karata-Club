
using KarataClub.Tests.Common;
using KarataClub.Tests.Common.Payments;

namespace KarataClub.Domain.Tests.Payments;

public class PaymentTests
{
    [Fact]
    public void CreatePayment_ShouldPass_ForValidData()
    {
        string notes = "notes";
        decimal amount = 100;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset paymentDate = fakeTimeProvider.GetUtcNow();
        Guid memberId = Guid.NewGuid();
        var result = PaymentFactory.Create(memberId, paymentDate, amount, notes);
        Assert.True(result.IsSuccess);
        var payment = result.Value;
        Assert.NotNull(payment);
        Assert.Equal(payment.Notes, notes);
        Assert.Equal(payment.Amount, amount);
        Assert.Equal(payment.PaymentDate, paymentDate);
        Assert.Equal(payment.MemberId, memberId);
    }
    [Fact]
    public void CreatePayment_ShouldFail_ForInValidMemberId()
    {
        string notes = "notes";
        decimal amount = 100;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset paymentDate =fakeTimeProvider.GetUtcNow();
        Guid memberId = Guid.Empty;
        var result = PaymentFactory.Create(memberId,paymentDate,amount,notes);
        Assert.True(result.IsFailure);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10.001)]
    public void CreatePayment_ShouldFail_ForInValidAmount(decimal amount)
    {
        string notes = "notes";
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset paymentDate =fakeTimeProvider.GetUtcNow();
        Guid memberId = Guid.Empty;
        var result = PaymentFactory.Create(memberId,paymentDate,amount,notes);
        Assert.True(result.IsFailure);
    }


}
