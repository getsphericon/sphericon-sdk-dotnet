#:project ../Sphericon.csproj

using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using Sphericon.Generated.Models;

// A client calls the production API unless it is given the address of another instance.
Expect(Called(Sphericon.Client.Connect("token")), "https://api.sphericon.app/me");
Expect(Called(Sphericon.Client.Connect("token", new Uri("https://crm.example.com/api/"))), "https://crm.example.com/api/me");

// A request names the token and the contract's latest API version, and clears a field with null.
var api = new Api();
await Sphericon.Client.Connect("token", new Uri("https://crm.example.com/api"), api)
    .Contacts["101"].PatchAsync(new UpdateContactInput { FirstName = null });

var latest = typeof(ApiVersion).GetField(Enum.GetNames<ApiVersion>().Last())!.GetCustomAttribute<EnumMemberAttribute>()!.Value!;
Expect(api.Call, "PATCH https://crm.example.com/api/contacts/101");
Expect(api.Authorization, "Bearer token");
Expect(api.Version, latest);
Expect(api.Body, """{"firstName":null}""");

static string Called(Sphericon.Generated.ApiClient client) => client.Me.ToGetRequestInformation().URI.AbsoluteUri;

static void Expect(string? got, string want)
{
    if (got != want) throw new Exception($"got {got}, want {want}");
}

// Api answers {} and keeps what the request said.
class Api : HttpMessageHandler
{
    public string? Call, Authorization, Version, Body;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellation)
    {
        Call = $"{request.Method} {request.RequestUri}";
        Authorization = string.Join(",", request.Headers.GetValues("Authorization"));
        Version = string.Join(",", request.Headers.GetValues("Sphericon-Version"));
        Body = await request.Content!.ReadAsStringAsync(cancellation);
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
    }
}
