

using KarataClub.Tests.Common.UploadedFiles;

namespace KarataClub.Domain.Tests.UploadedFiles;

public class UploadedFileTests
{
    [Fact]
    public void CreateUploadedFile_ShouldPass_ForValidData()
    {
        decimal size = 1024;
        string extension = ".jpg";
        string storedFileName = "image1";
        string contentType = "image/jpg";
        string fileName = "image1";
        var result = UploadedFileFactory.Create(fileName, contentType, storedFileName, extension, size);
        Assert.True(result.IsSuccess);
        var uploadedFile = result.Value;
        Assert.NotNull(uploadedFile);
        Assert.Equal(size, uploadedFile.Size);
        Assert.Equal(extension, uploadedFile.Extension);
        Assert.Equal(storedFileName, uploadedFile.StoredFileName);
        Assert.Equal(contentType, uploadedFile.ContentType);
        Assert.Equal(fileName, uploadedFile.FileName);
    }
    [Theory]
    [InlineData(0, ".jpg", "image1", "image/jpg", "image1")]
    [InlineData(-1, ".jpg", "image1", "image/jpg", "image1")]
    [InlineData(10*1024*1024, ".jpg", "image1", "image/jpg", "image1")]
    [InlineData(1024, "", "image1", "image/jpg", "image1")]
    [InlineData(1024, ".jpg", "", "image/jpg", "image1")]
    [InlineData(1024, ".jpg", "image1", "", "image1")]
    [InlineData(1024, ".jpg", "image1", "image/jpg", "")]
    public void CreateUploadedFile_ShouldFail_ForInValidData(decimal size, string extension, 
        string storedFileName, string contentType, string fileName)
    {
        var result = UploadedFileFactory.Create(fileName, contentType, storedFileName, extension, size);
        Assert.True(result.IsFailure);
    }
}
