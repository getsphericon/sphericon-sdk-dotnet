#:project ../Sphericon.csproj

using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using Sphericon.Generated.Models;

// A client calls the production API unless it is given the address of another instance.
Expect(Called(Sphericon.Client.Connect("token")), "https://api.sphericon.app/me");
Expect(Called(Sphericon.Client.Connect("token", new Uri("https://crm.example.com/api/"))), "https://crm.example.com/api/me");

// A request names the token and the contract's latest API version, and clears a field with null.
using var server = new HttpListener();
server.Prefixes.Add("http://localhost:18473/");
server.Start();
var client = Sphericon.Client.Connect("token", new Uri("http://localhost:18473/api"));
var call = client.Contacts["101"].PatchAsync(new UpdateContactInput { FirstName = null });
var context = await server.GetContextAsync();
var request = context.Request;
var body = await new StreamReader(request.InputStream).ReadToEndAsync();
context.Response.ContentType = "application/json";
context.Response.Close("{}"u8.ToArray(), willBlock: true);
await call;

var latest = typeof(ApiVersion).GetField(Enum.GetNames<ApiVersion>().Last())!.GetCustomAttribute<EnumMemberAttribute>()!.Value!;
Expect($"{request.HttpMethod} {request.Url!.AbsolutePath}", "PATCH /api/contacts/101");
Expect(request.Headers["Authorization"], "Bearer token");
Expect(request.Headers["Sphericon-Version"], latest);
Expect(body, """{"firstName":null}""");

static string Called(Sphericon.Generated.ApiClient client) => client.Me.ToGetRequestInformation().URI.AbsoluteUri;

static void Expect(string? got, string want)
{
    if (got != want) throw new Exception($"got {got}, want {want}");
}
