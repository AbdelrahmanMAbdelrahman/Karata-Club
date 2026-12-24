using KarataClub.Application.Common.Interfaces;
using KarataClub.Application.Features.People.Members.Queries.GetMembers;
using KarataClub.Application.Tests.Common;
using KarataClub.Tests.Common.People;
using KarataClub.Tests.Common.People.Members;
using MediatR;
using System.Threading.Tasks;

namespace KarataClub.Application.SubcutanousTests.Features.People.Members.Queries.GetMemberQueryTests.GetMembersQueryTests;
[Collection(WebAppFactoryCollection.CollectionName)]
public class GetMembersQueryTests(WebAppFactory factory)
{
    private readonly IMediator _mediator=factory.CreateMediator();
    private readonly IAppDbContext _context=factory.CreateDbContext();
    [Fact]
    public async Task GetMembers_ShouldPass_ForValidData()
    {
        var person = PersonFactory.Create();
        var member = MemberFactory.Create(person.Value.Id);
        await _context.People.AddAsync(person.Value);
        await _context.Members.AddAsync(member.Value);
        await _context.SaveChangesAsync(CancellationToken.None);
        var query = new GetMembersQuery();
        var result =await _mediator.Send(query);
        Assert.True(result.IsSuccess);
        Assert.True(result.Value.Items.Count>0);
    }
    [Theory]
    [InlineData(-1,10)]
    [InlineData(1,-1)]
    [InlineData(0,10)]
    [InlineData(1,0)]
    public async Task GetMembers_ShouldFail_ForInValidData(int pageNumber,int pageSize)
    {
        var person = PersonFactory.Create();
        var member = MemberFactory.Create(person.Value.Id);
        await _context.People.AddAsync(person.Value);
        await _context.Members.AddAsync(member.Value);
        await _context.SaveChangesAsync(CancellationToken.None);
        var query = new GetMembersQuery(pageNumber,pageSize);
        var result = _mediator.Send(query);
        Assert.False(result.IsCompletedSuccessfully);
    }

}
