using KarataClub.Tests.Common.Attendencies;

namespace KarataClub.Domain.Tests.People.Members.MemberAttendencies;

public class MemberAttendenceTests
{
    [Fact]
    public void CreateMemberAttendence_ShouldPass_ForValidData()
    {
        bool exist =true;
        Guid attendenceId = Guid.NewGuid();
        Guid sessionId = Guid.NewGuid();
        Guid memberId = Guid.NewGuid();
        var result=MemberAttendenceFactory.Create(memberId,sessionId,attendenceId,exist);
        Assert.True(result.IsSuccess);
        var memAtt = result.Value;
        Assert.NotNull(memAtt);
        Assert.Equal(memAtt.Exist, exist);
        Assert.Equal(memAtt.AttendenceId, attendenceId);
        Assert.Equal(memAtt.SessionId, sessionId);
        Assert.Equal(memAtt.MemberId, memberId);
    }
    [Fact]
    public void CreateMemberAttendence_ShouldFail_ForInValidAttendenceId()
    {
        bool exist = true;
        Guid attendenceId =Guid.Empty;
        Guid sessionId = Guid.NewGuid();
        Guid memberId = Guid.NewGuid();
        var result = MemberAttendenceFactory.Create(memberId, sessionId, attendenceId, exist);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public void CreateMemberAttendence_ShouldFail_ForInValidSessionId()
    {
        bool exist = true;
        Guid attendenceId =Guid.NewGuid();
        Guid sessionId = Guid.Empty;
        Guid memberId = Guid.NewGuid();
        var result = MemberAttendenceFactory.Create(memberId, sessionId, attendenceId, exist);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public void CreateMemberAttendence_ShouldFail_ForInValidMemberId()
    {
        bool exist = true;
        Guid attendenceId =Guid.NewGuid();
        Guid sessionId = Guid.NewGuid();
        Guid memberId = Guid.Empty;
        var result = MemberAttendenceFactory.Create(memberId, sessionId, attendenceId, exist);
        Assert.True(result.IsFailure);
    }
    }
