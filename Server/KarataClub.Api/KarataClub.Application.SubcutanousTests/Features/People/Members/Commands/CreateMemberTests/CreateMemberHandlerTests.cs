using KarataClub.Application.Common.Interfaces;
using KarataClub.Application.Features.People.Members.Commands.CreateMembers;
using KarataClub.Application.Features.People.Members.Dtos;
using KarataClub.Application.Tests.Common;
using KarataClub.Domain.People.Members;
using MediatR;
using System.Threading.Tasks;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Commands.CreateMemberTests;
[Collection(WebAppFactoryCollection.CollectionName)]
public class CreateMemberHandlerTests(WebAppFactory factory)
{
    private readonly IMediator mediator=factory.CreateMediator();
    private readonly IAppDbContext appDbContext = factory.CreateDbContext();
    [Fact]
    public async Task CreateMember_ShouldPass_ForValidData()
    {
        string address ="Egypt,Cairo";
        string email = "abdelrahman@gmail.com";
        string phone = "01114308227";
        string name = "abdo";
        var command =new CreateMemberCommand(name,phone,email,address);
        var result=await mediator.Send(command);
        //await appDbContext.SaveChangesAsync(CancellationToken.None);
        Assert.True(result.IsSuccess);
        MemberDto member = result.Value;
        Assert.NotNull(member);
        Assert.Equal(member.person.Address,address);
        Assert.Equal(member.person.Email,email);
        Assert.Equal(member.person.Phone,phone);
        Assert.Equal(member.person.Name,name);
    }
    [Theory]
    [InlineData("", "abdelrahman@gmail.com", "01114308227", "abdo")]
    [InlineData("Egypt,Cairo", "abdelrahman@gmail.com", "", "abdo")]
    [InlineData("Egypt,Cairo", "abdelrahman@gmail.com", "01114308227", "")]
    public async Task CreateMember_ShouldFail_ForInValidData(string address, string email,
        string phone, string name)
    {
       
        var command =new CreateMemberCommand(name,phone,email,address);
        var result=await mediator.Send(command);
        //await appDbContext.SaveChangesAsync(CancellationToken.None);
        Assert.True(result.IsFailure);
 
    }
}
