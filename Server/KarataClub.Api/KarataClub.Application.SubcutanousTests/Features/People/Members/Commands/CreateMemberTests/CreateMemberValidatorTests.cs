using KarataClub.Application.Features.People.Members.Commands.CreateMembers;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Commands.CreateMemberTests;

public class CreateMemberValidatorTests
{
    private readonly CreateMemberValidator _validator ;
    public CreateMemberValidatorTests()
    {
        
        _validator = new CreateMemberValidator();
    }
    [Fact]
    public void CreateMember_ShouldPass_ForValidData()
    {
        var command =new CreateMemberCommand("abdo","01114308227","abdelrahman@gmail.com","Cairo,Egypt");
        var result = _validator.Validate(command);
        Assert.True(result.IsValid);

    }
    [Theory]
    [InlineData("", "01114308227", "abdelrahman@gmail.com", "Cairo,Egypt")]
    [InlineData("abdo", "", "abdelrahman@gmail.com", "Cairo,Egypt")]
    [InlineData("abdo", "01114308227", "abdelrahman@gmail.com", "")]
    public void CreateMember_ShouldFail_ForValidInData(string name,string phone,string email,string address)
    {
        var command =new CreateMemberCommand(name,phone,email,address);
        var result = _validator.Validate(command);
        Assert.False(result.IsValid);

    }
}
