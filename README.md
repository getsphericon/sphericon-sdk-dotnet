# Sphericon C# SDK

A .NET client of Sphericon's external API (`/api`), generated from its OpenAPI document with Kiota.
The library targets .NET Standard 2.1.

Generated from Sphericon v0.23.1.

## Install

The package is not on NuGet yet. Clone the repository and add a reference to it from your project:

```sh
git clone --depth 1 https://github.com/getsphericon/sphericon-sdk-dotnet.git
dotnet add reference /absolute/path/to/sphericon-sdk-dotnet/Sphericon.csproj
```

Or run `dotnet pack` in it to build a NuGet package.

## Connect

Create an API token in the workspace's **Settings → API access** and keep it on the server:

```csharp
var client = Sphericon.Client.Connect(Environment.GetEnvironmentVariable("SPHERICON_API_TOKEN")!);
var token = await client.Me.GetAsync();
```

The client calls `https://api.sphericon.app`. **If you host Sphericon yourself, give it your
instance's HTTPS API URL**: `/api` on the app's address, or the root of the API's own host if it has
one. Without it your requests, with the data in them, go to `api.sphericon.app`:

```csharp
var client = Sphericon.Client.Connect(token, new Uri("https://crm.example.com/api"));
```

The third argument of `Connect` takes an `HttpMessageHandler`, for a proxy or a certificate of your
own.

Every request carries `Sphericon-Version`, the API version the client was generated against, so an
instance that upgrades does not change what your server is answered.

## Develop

`mise install` brings the tools, `mise run test` runs the checks and `mise run generate` writes
`generated/` again. An operation or a type that is wrong is reported to
[Sphericon](https://github.com/getsphericon/sphericon/issues), whose contract the client is
generated from.