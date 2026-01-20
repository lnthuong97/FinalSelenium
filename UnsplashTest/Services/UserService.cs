using RestSharp;
using UnsplashTest.Constants;
using UnsplashTest.Core.API;
using UnsplashTest.Models.Requests;
using UnsplashTest.Models.Responses;

namespace UnsplashTest.Services;

/// <summary>
/// Service for managing user-related operations via API.
/// </summary>
public class UserService
{
    private readonly APIClient _client;
    public UserService(APIClient apiClient)
    {
        _client = apiClient;
    }

    /// <summary>
    /// Retrieves a list of collections for a specific user.
    /// </summary>
    /// <param name="username">The username of the user.</param>
    /// <param name="token">The authentication token.</param>
    /// <returns>The API response containing the list of collections.</returns>
    public async Task<RestResponse<List<CollectionResponse>>> GetUserCollection(string username, string token)
    {
        return await _client.CreateRequest(APIConstant.GetUserCollectionEndpoint.Replace("{username}", username))
            .AddHeader("Content-Type", "application/json")
            .AddHeader("Accept", "application/json")
            .AddAuthorizationHeader($"Bearer {token}")
            .ExecuteGetAsync<List<CollectionResponse>>();
    }

    /// <summary>
    /// Updates the user's profile information.
    /// </summary>
    /// <param name="request">The user profile update request details.</param>
    /// <param name="token">The authentication token.</param>
    /// <returns>The API response.</returns>
    public async Task<RestResponse> UpdateUserProfile(UserProfileRequest request, string token)
    {
        return await _client.CreateRequest(APIConstant.UserProfileEndpoint)
            .AddHeader("Content-Type", "application/json")
            .AddHeader("Accept", "application/json")
            .AddAuthorizationHeader($"Bearer {token}")
            .AddBody(request)
            .ExecutePutAsync();
    }
}