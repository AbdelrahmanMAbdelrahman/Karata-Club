

using KarataClub.Domain.Courses.Sessions;
using KarataClub.Tests.Common;
using KarataClub.Tests.Common.Courses;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;

namespace KarataClub.Domain.Tests.Courses;

public class SessionTests
{
    [Fact]
        public void CreateSession_ShouldPass_ForValidData()
    {
        Guid courseId=Guid.NewGuid();
        int numberOfHours = 10;
        FakeTimeProvider fakeTimeProvider = new FakeTimeProvider();
        DateTimeOffset sessionDate = fakeTimeProvider.GetUtcNow();
        var result = SessionFactory.Create(courseId,numberOfHours,sessionDate);
        Assert.True(result.IsSuccess);
        Session session = result.Value;
        Assert.Equal(session.CourseId,courseId);
        Assert.Equal(session.NumberOfHours,numberOfHours);
        Assert.Equal(session.SessionDate,sessionDate);
    }
  
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1001)]
    public void CreateSession_ShouldFail_ForInvalidNumberOfHours(int numberOfHours)
    {
        var courseId = Guid.NewGuid();
        DateTimeOffset sessionDate = DateTimeOffset.Now;
        var result = SessionFactory.Create(courseId, numberOfHours, sessionDate);
        Assert.True(result.IsFailure);
        
    }
}
