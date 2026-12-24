namespace KarataClub.Application.Tests.Common;
[CollectionDefinition(CollectionName)]
public class WebAppFactoryCollection:ICollectionFixture<WebAppFactory>
{
    public const string CollectionName = "WebAppFactoryCollection";
}
