using KarataClub.Application.Common.Interfaces;
using KarataClub.Application.Features.People.Members.Commands.CreateMembers;
using KarataClub.Application.Features.People.Members.Commands.UpdateMembers;
using KarataClub.Application.Tests.Common;
using KarataClub.Domain.People.Members;
using KarataClub.Infrastructure.Data;
using KarataClub.Tests.Common.People;
using KarataClub.Tests.Common.People.Members;
using MediatR;
using System.Threading.Tasks;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Commands.UpdateMemberTests;
[Collection(WebAppFactoryCollection.CollectionName)]
public class UpdateMemberHandlerTests(WebAppFactory factory)
{
        private readonly IMediator mediator=factory.CreateMediator();
    private readonly IAppDbContext dbContext=factory.CreateDbContext();

    [Fact]
    public async Task UpdateMember_ShouldPass_ForValidData()
    {
        string address = "Abdelrahman";
        string phone = "01114308227";
        string email = "Abdelrahman2@gmail.com";
        string name = "Abdelrahman";
        var person = PersonFactory.Create(name,email,phone,address).Value;
        var member = MemberFactory.Create(person.Id).Value;
        await dbContext.People.AddAsync(person);
        await dbContext.Members.AddAsync(member);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        address = address + "2";
        var command = new UpdateMemberCommand(member.Id,name,phone,email,address);
        var result =await mediator.Send(command);
        Assert.True(result.IsSuccess);
    }
    [Fact]
    public async Task UpdateMember_ShouldFail_ForInalidAddress()
    {
        string address = "Abdelrahman";
        string phone = "01114308227";
        string email = "Abdelrahman2@gmail.com";
        string name = "Abdelrahman";
        var person = PersonFactory.Create(name,email,phone,address).Value;
        var member = MemberFactory.Create(person.Id).Value;
        await dbContext.People.AddAsync(person);
        await dbContext.Members.AddAsync(member);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        address = "";
        var command = new UpdateMemberCommand(member.Id,name,phone,email,address);
        var result =await mediator.Send(command);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public async Task UpdateMember_ShouldFail_ForInalidPhone()
    {
        string address = "Abdelrahman";
        string phone = "01114308227";
        string email = "Abdelrahman2@gmail.com";
        string name = "Abdelrahman";
        var person = PersonFactory.Create(name,email,phone,address).Value;
        var member = MemberFactory.Create(person.Id).Value;
        await dbContext.People.AddAsync(person);
        await dbContext.Members.AddAsync(member);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        phone = "";
        var command = new UpdateMemberCommand(member.Id,name,phone,email,address);
        var result =await mediator.Send(command);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public async Task UpdateMember_ShouldFail_ForInalidName()
    {
        string address = "Abdelrahman";
        string phone = "01114308227";
        string email = "Abdelrahman2@gmail.com";
        string name = "Abdelrahman";
        var person = PersonFactory.Create(name,email,phone,address).Value;
        var member = MemberFactory.Create(person.Id).Value;
        await dbContext.People.AddAsync(person);
        await dbContext.Members.AddAsync(member);
        await dbContext.SaveChangesAsync(CancellationToken.None);
        name = "";
        var command = new UpdateMemberCommand(member.Id,name,phone,email,address);
        var result =await mediator.Send(command);
        Assert.True(result.IsFailure);
    }

   
}
