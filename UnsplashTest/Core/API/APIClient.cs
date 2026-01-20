using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using RestSharp.Authenticators.OAuth2;
using RestSharp.Serializers.NewtonsoftJson;

namespace UnsplashTest.Core.API;

public class APIClient
{
    private readonly RestClient _client;
    public RestRequest Request;
    private readonly string _baseUrl = string.Empty;

    public APIClient(RestClient client)
    {
        _client = client;
        Request = new RestRequest();
    }
    public APIClient(string url)
    {
        _baseUrl = url;
        RestClientOptions options = new RestClientOptions(url);
        _client = new RestClient(options, configureSerialization: s => s.UseNewtonsoftJson());
        Request = new RestRequest();
    }
    private APIClient(RestClientOptions options)
    {
        _client = new RestClient(options, configureSerialization: s => s.UseNewtonsoftJson());
        Request = new RestRequest();
    }
    public APIClient SetBasicAuthentication(string username, string password)
    {
        var options = new RestClientOptions(_baseUrl);
        options.Authenticator = new HttpBasicAuthenticator(username, password);
        return new APIClient(options);
    }
    public APIClient SetRequestTokenAuthentication(string consumerKey, string consumerSecret)
    {
        var options = new RestClientOptions(_baseUrl);
        options.Authenticator = OAuth1Authenticator.ForRequestToken(consumerKey, consumerSecret);
        return new APIClient(options);
    }
    public APIClient SetAccessTokenAuthentication(
        string consumerKey,
        string consumerSecret,
        string oauthToken,
        string oauthTokenSecret)
    {
        var options = new RestClientOptions(_baseUrl);
        options.Authenticator = OAuth1Authenticator.ForProtectedResource(
            consumerKey,
            consumerSecret,
            oauthToken,
            oauthTokenSecret);
        return new APIClient(options);
    }

    public APIClient SetRequestHeaderAuthentication(string token, string authType = "Bearer")
    {
        var options = new RestClientOptions(_baseUrl);
        options.Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(
            token, authType
        );
        return new APIClient(options);
    }
    public APIClient SetJwtAuthentication(string token)
    {
        var options = new RestClientOptions(_baseUrl);
        options.Authenticator = new JwtAuthenticator(token);
        return new APIClient(options);
    }
    public APIClient ClearAuthenticator()
    {
        var options = new RestClientOptions(_baseUrl);
        return new APIClient(options);
    }
    public APIClient AddDefaultHeaders(Dictionary<string, string> headers)
    {
        _client.AddDefaultHeaders(headers);
        return this;
    }
    public APIClient CreateRequest(string endpoint = "")
    {
        Request = new RestRequest(endpoint);
        return this;
    }
    public APIClient CreateRequestWithMethod(string endpoint = "", Method method = Method.Get)
    {
        Request = new RestRequest(endpoint, method);
        return this;
    }
    public APIClient AddHeader(string key, string value)
    {
        Request.AddHeader(key, value);
        return this;
    }
    public APIClient AddQueryParameter(string key, string value)
    {
        Request.AddQueryParameter(key, value);
        return this;
    }
    public APIClient AddAuthorizationHeader(string value)
    {
        return AddHeader("Authorization", value);
    }
    public APIClient AddContentTypeHeader(string value)
    {
        Request.AddHeader("Content-Type", value);
        return this;
    }
    public APIClient AddParameter(string key, string value)
    {
        Request.AddParameter(key, value);
        return this;
    }
    public APIClient AddBody(object body, string? contentType = null)
    {
        string jsonBody = JsonConvert.SerializeObject(body);
        Request.AddStringBody(jsonBody, contentType ?? ContentType.Json);
        return this;
    }
    public APIClient AddBody<T>(T body) where T : class
    {
        Request.AddJsonBody(body);
        return this;
    }
    public async Task<RestResponse> ExecuteAsync()
    {
        return await _client.ExecuteAsync(Request);
    }
    public async Task<RestResponse<T>> ExecuteAsync<T>(RestRequest requestBody)
    {
        return await _client.ExecuteAsync<T>(Request);
    }
    public async Task<RestResponse> ExecuteGetAsync()
    {
        return await _client.ExecuteGetAsync(Request);
    }
    public async Task<RestResponse<T>> ExecuteGetAsync<T>()
    {
        return await _client.ExecuteGetAsync<T>(Request);
    }
    public async Task<RestResponse> ExecutePostAsync()
    {
        return await _client.ExecutePostAsync(Request);
    }
    public async Task<RestResponse<T>> ExecutePostAsync<T>()
    {
        return await _client.ExecutePostAsync<T>(Request);
    }
    public async Task<RestResponse> ExecutePutAsync()
    {
        return await _client.ExecutePutAsync(Request);
    }
    public async Task<RestResponse<T>> ExecutePutAsync<T>()
    {
        return await _client.ExecutePutAsync<T>(Request);
    }
    public async Task<RestResponse> ExecuteDeleteAsync()
    {
        return await _client.ExecuteDeleteAsync(Request);
    }
    public async Task<RestResponse<T>> ExecuteDeleteAsync<T>()
    {
        return await _client.ExecuteDeleteAsync<T>(Request);
    }
}
