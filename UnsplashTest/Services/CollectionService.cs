using RestSharp;
using UnsplashTest.Constants;
using UnsplashTest.Core.API;
using UnsplashTest.Models.Requests;
using UnsplashTest.Models.Responses;

namespace UnsplashTest.Services;

/// <summary>
/// Service for managing collections via API.
/// </summary>
public class CollectionService
{
    private readonly APIClient _client;
    public CollectionService(APIClient apiClient)
    {
        _client = apiClient;
    }
    
    /// <summary>
    /// Creates a new collection for a user.
    /// </summary>
    /// <param name="request">The collection creation request details.</param>
    /// <param name="token">The authentication token.</param>
    /// <returns>The API response containing the created collection details.</returns>
    public async Task<RestResponse<CollectionResponse>> CreateCollection(CollectionRequest request, string token)
    {     
        return await _client.CreateRequest(APIConstant.CreateCollectionEndpoint)
            .AddHeader("Content-Type", "application/json")
            .AddHeader ("Accept", "application/json")
            .AddAuthorizationHeader($"Bearer {token}")
            .AddBody(request)
            .ExecutePostAsync<CollectionResponse>();            
    }

    /// <summary>
    /// Deletes a collection by its ID.
    /// </summary>
    /// <param name="id">The ID of the collection to delete.</param>
    /// <param name="token">The authentication token.</param>
    /// <returns>The API response.</returns>
    public async Task<RestResponse> DeleteCollection(string id, string token)
    {
        return await _client.CreateRequest(APIConstant.DeleteCollectionEndpoint.Replace("{collectionId}", id))
            .AddHeader("Content-Type", "application/json")
            .AddHeader("Accept", "application/json")
            .AddAuthorizationHeader($"Bearer {token}")
            .ExecuteDeleteAsync();
    }
}