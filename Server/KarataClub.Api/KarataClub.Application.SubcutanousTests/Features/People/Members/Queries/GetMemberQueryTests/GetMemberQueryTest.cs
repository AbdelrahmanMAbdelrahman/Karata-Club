using KarataClub.Application.Common.Interfaces;
using KarataClub.Application.Features.People.Members.Commands.CreateMembers;
using KarataClub.Application.Features.People.Members.Queries.GetMembersQuery;
using KarataClub.Application.Tests.Common;
using KarataClub.Tests.Common.People;
using KarataClub.Tests.Common.People.Members;
using MediatR;
using System.Threading.Tasks;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Queries.GetMemberQueryTests;
[Collection(WebAppFactoryCollection.CollectionName)]
public class GetMemberQueryTest(WebAppFactory factory)
{
    private readonly IMediator mediator = factory.CreateMediator();
    private readonly IAppDbContext context = factory.CreateDbContext();
    [Fact]
    public async Task GetMember_ShouldPass_ForValidData()
    {
        var person =PersonFactory.Create();
        var member = MemberFactory.Create(person.Value.Id);
        await context.People.AddAsync(person.Value);
        await context.Members.AddAsync(member.Value);
        await context.SaveChangesAsync(CancellationToken.None);
        var query = new GetMemberQuery(member.Value.Id);
        var result =await mediator.Send(query);
        Assert.True(result.IsSuccess);
    }
    [Fact]
    public async Task GetMember_ShouldFail_ForInValidData()
    {

        var person = PersonFactory.Create();
        var member = MemberFactory.Create(person.Value.Id);
        await context.People.AddAsync(person.Value);
        await context.Members.AddAsync(member.Value);
        await context.SaveChangesAsync(CancellationToken.None);
        Guid fakeId= Guid.NewGuid();    
        var query = new GetMemberQuery(fakeId);
        var result = mediator.Send(query);
        Assert.False(result.IsCompletedSuccessfully);
    }
}
