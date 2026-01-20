namespace UnsplashTest.Constants;
/// <summary>
/// Contains API endpoint constants.
/// </summary>
public static class APIConstant
{
    public const string UserProfileEndpoint = "me";

    public const string GetUserCollectionEndpoint = "users/{username}/collections";

    public const string CreateCollectionEndpoint = "collections";
    public const string DeleteCollectionEndpoint = "collections/{collectionId}";
}
