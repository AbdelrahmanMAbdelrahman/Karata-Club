using KarataClub.Tests.Common.Attendencies;

namespace KarataClub.Domain.Tests.People.Members.Attendencies;

public class AttendenceTests
{
    [Fact]
    public void CreateAttendence_ShouldPass_ForValidData()
    {
        Guid sessionId = Guid.NewGuid();
        var result=AttendenceFactory.Create(sessionId);
        Assert.True(result.IsSuccess);
        var session = result.Value;
        Assert.NotNull(session);
        Assert.Equal(sessionId, session.SessionId);
    }
    [Fact]
    public void CreateAttendence_ShouldFail_ForInValidData()
    {
        Guid sessionId = Guid.Empty;
        var result=AttendenceFactory.Create(sessionId);
        Assert.True(result.IsFailure);
        
    }
}
