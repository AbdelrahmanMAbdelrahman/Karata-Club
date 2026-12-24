

using KarataClub.Application.Features.People.Members.Queries.GetMembersQuery;
using System.Security.Principal;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Queries.GetMemberQueryTests;

public class GetMemberValidatorTest
{
    private GetMemberValidator _validator;
    public GetMemberValidatorTest()
    {
        _validator=new GetMemberValidator();
    }
    [Fact]
    public void GetMember_ShouldPass_ForValidData()
    {
        Guid Id=Guid.NewGuid();
        var query =new GetMemberQuery(Id);
        var result = _validator.Validate(query);
        Assert.True(result.IsValid);
    }
    [Fact]
    public void GetMember_ShouldFail_ForInValidData()
    {
        Guid Id=Guid.Empty;
        var query =new GetMemberQuery(Id);
        var result = _validator.Validate(query);
        Assert.False(result.IsValid);
    }
}
