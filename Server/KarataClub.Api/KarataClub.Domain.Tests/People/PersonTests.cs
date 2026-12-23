using KarataClub.Tests.Common.People;
using System.Net;
using System.Numerics;
using System.Xml.Linq;

namespace KarataClub.Domain.People;

public class PersonTests
{
    [Fact]
    public void CreatePerson_ShouldPass_ForValidData()
    {
        string address = "demo";
        string phone = "01114308227";
        string email = "demo@gmail.com";
        string name = "demo";
        var result = PersonFactory.Create(name, email, phone, address);
        Assert.True(result.IsSuccess);
        var person = result.Value;
        Assert.NotNull(person);
        Assert.Equal(address, person.Address);
        Assert.Equal(name, person.Name);
        Assert.Equal(email, person.Email);
        Assert.Equal(phone, person.Phone);
    }
    [Fact]
    public void UpdatePerson_ShouldPass_ForValidData()
    {
        string address = "demo";
        string phone = "01114308227";
        string email = "demo@gmail.com";
        string name = "demo";
        var person = PersonFactory.Create().Value;
        var result = person.Update(name, email, phone, address);
        Assert.True(result.IsSuccess);
    }
        [Theory]
    [InlineData("", "01114308227", "demo")]
    [InlineData("demo", "", "demo")]
    [InlineData("demo", "01114308227", "")]
    public void CreatePerson_ShouldFail_ForInValidData(string name, string phone, string address)
    {
        var result = PersonFactory.Create(name,"", phone, address);
        Assert.True(result.IsFailure);
    }
        [Theory]
    [InlineData("", "01114308227", "demo")]
    [InlineData("demo", "", "demo")]
    [InlineData("demo", "01114308227", "")]
    public void UpdatePerson_ShouldFail_ForInValidData(string name, string phone, string address)
    {
        var person = PersonFactory.Create().Value;
        var result = person.Update(name, "", phone, address);
        Assert.True(result.IsFailure);
    }
}
