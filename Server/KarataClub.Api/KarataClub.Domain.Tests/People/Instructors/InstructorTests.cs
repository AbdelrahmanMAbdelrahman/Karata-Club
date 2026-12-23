using KarataClub.Domain.People.Instructors;
using KarataClub.Tests.Common.People.Instructors;

namespace KarataClub.Domain.Tests.People.Instructors;

public class InstructorTests
{
    [Fact]
    public void CreateInstructor_ShouldPass_ForValidData()
    {
        string qualifications = "gold";
        Guid personId = Guid.NewGuid();
        var result = InstructorFactory.Create(personId,qualifications);
        Assert.True(result.IsSuccess);
        Instructor instructor = result.Value;
        Assert.NotNull(instructor);
        Assert.Equal(instructor.Qualifications,qualifications);
        Assert.Equal(instructor.PersonId,personId);
    }
    [Fact]
    public void UpdateInstructor_ShouldPass_ForValidData()
    {
        string? qualification ="gold";
        Instructor instructor = InstructorFactory.Create().Value;
        var result = instructor.Update(qualification);
        Assert.True(result.IsSuccess);
    }
    [Fact]
    public void UpdateInstructor_ShouldFail_ForInValidData()
    {
        string? qualification = "";
        Instructor instructor = InstructorFactory.Create().Value;
        var result = instructor.Update(qualification);
        Assert.True(result.IsFailure);
    }
    [Fact]
    public void CreateInstructor_ShouldFail_ForInQualifications()
    {
        string qualifications = "";
        Guid personId = Guid.NewGuid();
        var result = InstructorFactory.Create(personId,qualifications);
        Assert.True(result.IsFailure);
       
    }
    [Fact]
    public void CreateInstructor_ShouldFail_ForInvalidPersonId()
    {
        string qualifications = "gold";
        Guid personId = Guid.Empty;
        var result = InstructorFactory.Create(personId,qualifications);
        Assert.True(result.IsFailure);
  
    }
     
}
