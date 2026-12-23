using KarataClub.Domain.People.Members;
using KarataClub.Tests.Common.People.Members;

namespace KarataClub.Domain.Tests.People.Members;

public class MemberTests
{
    [Fact]
    public void CreateMember_ShouldPass_ForValidData()
    {
        Guid personId= Guid.NewGuid();
        Guid lastBeltRankId=Guid.NewGuid();
        var result = MemberFactory.Create(personId,lastBeltRankId);
        Assert.True(result.IsSuccess);
        var member = result.Value;
        Assert.NotNull(member);
        Assert.Equal(personId, member.PersonId);
        Assert.Equal(lastBeltRankId, member.LastBeltRankId);
    }
    [Fact]
    public void UpdateMemberLastBeltRank_ShouldPass_ForValidData()
    {
        Guid lastBeltRankId=Guid.NewGuid();
        Member member=MemberFactory.Create().Value;
        var result = member.UpdateLastBeltRank (lastBeltRankId);
        Assert.True(result.IsSuccess);
    }
    [Fact]
    public void UpdateMemberLastBeltRank_ShouldFail_ForInValidData()
    {
        Guid lastBeltRankId=Guid.Empty;
        Member member = MemberFactory.Create().Value;
        var result = member.UpdateLastBeltRank(lastBeltRankId);
        Assert.True(result.IsSuccess);
    }
    [Fact]
    public void CreateMember_ShouldFail_ForInValidPersonId()
    {
        Guid personId = Guid.Empty;
        Guid lastBeltRankId = Guid.NewGuid();
        var result = MemberFactory.Create(personId, lastBeltRankId);
        Assert.True(result.IsFailure);
    }
    
    }
