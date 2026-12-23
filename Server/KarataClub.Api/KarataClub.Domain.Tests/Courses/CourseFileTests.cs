
using KarataClub.Domain.Courses.CourseFiles;
using KarataClub.Tests.Common.Coursesك;

namespace KarataClub.Domain.Tests.Courses;

public class CourseFileTests
{
    [Fact]
    public void CreateCourseFile_ShouldPass_ForValidData()
    {
        Guid uploadedFileId = Guid.NewGuid();
        Guid courseId = Guid.NewGuid();
        var result = CourseFileFactory.Create(courseId, uploadedFileId);
        Assert.True(result.IsSuccess);
        CourseFile courseFile = result.Value;
        Assert.Equal(courseId, courseFile.CourseId);
        Assert.Equal(uploadedFileId, courseFile.UploadedFileId);
    }
    [Fact]
    public void CreateCourseFile_ShouldFail_ForInValidFileId()
    {
        Guid uploadedFileId = Guid.Empty;
        Guid courseId = Guid.NewGuid();
        var result = CourseFileFactory.Create(courseId, uploadedFileId);
        Assert.True(result.IsFailure);
         
    }
    [Fact]
    public void CreateCourseFile_ShouldPass_ForInValidCourseId()
    {
        Guid uploadedFileId = Guid.NewGuid();
        Guid? courseId = Guid.Empty;
        var result = CourseFileFactory.Create(courseId, uploadedFileId);
        Assert.True(result.IsFailure);
         
    }
}
