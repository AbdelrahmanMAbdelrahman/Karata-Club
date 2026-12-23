using KarataClub.Tests.Common;
using KarataClub.Tests.Common.Courses;

namespace KarataClub.Domain.Tests.Courses;

public class EnrollmentsTests
{
     

    [Fact]
    public void CreateEnrollment_ShouldPass_ForValidData()
    {
        Guid courseId = Guid.NewGuid();
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset enrollmentDate = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = fakeTimeProvider.GetUtcNow().AddDays(1);
        var result = EnrollmentFactory.Create(courseId,memberId,paymentId,enrollmentDate,endDate);
        Assert.True(result.IsSuccess);
        var enrol = result.Value;
        Assert.Equal(enrol.CourseId,courseId);
        Assert.Equal(enrol.MemberId,memberId);
        Assert.Equal(enrol.PaymentId,paymentId);
        Assert.Equal(enrol.EnrollmentDate,enrollmentDate);
        Assert.Equal(enrol.EndDate,endDate);
    }
    [Fact]
    public void CreateEnrollment_ShouldFail_ForInValidCourseId()
    {
        Guid courseId = Guid.Empty;
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset enrollmentDate = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = fakeTimeProvider.GetUtcNow().AddDays(1);
        var result = EnrollmentFactory.Create(courseId,memberId,paymentId,enrollmentDate,endDate);
        Assert.True(result.IsFailure);
         
    }
    [Fact]
    public void CreateEnrollment_ShouldFail_ForInValidMemberId()
    {
        Guid courseId = Guid.NewGuid();
        Guid memberId = Guid.Empty;
        Guid paymentId = Guid.NewGuid();
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset enrollmentDate = fakeTimeProvider.GetUtcNow();
        DateTimeOffset endDate = fakeTimeProvider.GetUtcNow().AddDays(1);
        var result = EnrollmentFactory.Create(courseId,memberId,paymentId,enrollmentDate,endDate);
        Assert.True(result.IsFailure);
         
    }
   
    [Fact]
    public void CreateEnrollment_ShouldFail_ForInValidEndDate()
    {
        Guid courseId = Guid.NewGuid();
        Guid memberId = Guid.NewGuid();
        Guid paymentId = Guid.NewGuid();
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        var date =fakeTimeProvider.GetUtcNow();
        DateTimeOffset enrollmentDate = date;
        DateTimeOffset endDate = date;
        var result = EnrollmentFactory.Create(courseId,memberId,paymentId,enrollmentDate,endDate);
        Assert.True(result.IsFailure);
         
    }
     
}
