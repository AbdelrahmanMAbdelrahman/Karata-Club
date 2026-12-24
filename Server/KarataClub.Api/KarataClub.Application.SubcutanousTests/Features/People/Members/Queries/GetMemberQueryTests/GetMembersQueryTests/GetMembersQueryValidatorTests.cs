using KarataClub.Application.Features.People.Members.Queries.GetMembers;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Queries.GetMemberQueryTests.GetMembersQueryTests;

public class GetMembersQueryValidatorTests
{
    private readonly GetMembersValidator _validator;
    public GetMembersQueryValidatorTests()
    {
        _validator= new GetMembersValidator();
    }
    [Fact]
    public void GetMembers_ShouldPass_ForValidData()
    {
        var query = new GetMembersQuery(1,10);
        var result = _validator.Validate(query);
        Assert.True(result.IsValid);
    }
    [Theory]
    [InlineData(-1,10)]
    [InlineData(0,10)]
    [InlineData(1,0)]
    [InlineData(1,-1)]
    public void GetMembers_ShouldFail_ForInValidData(int pageNumber,int pageSize)
    {
        var query = new GetMembersQuery(pageNumber,pageSize);
        var result = _validator.Validate(query);
        Assert.False(result.IsValid);
    }
}
