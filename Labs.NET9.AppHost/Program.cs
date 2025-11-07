var builder = DistributedApplication.CreateBuilder(args);

var posgresUser = builder.AddParameter("dbuser", true);
var posgresPassword = builder.AddParameter("dbpassword", true);

var postgres = builder.AddPostgres("postgres", posgresUser, posgresPassword)
    .WithHostPort(5432)
    .WithDataVolume(isReadOnly: false);

var db = postgres.AddDatabase("best-practices");

var api = builder.AddProject<Projects.EfCore_BestPractices>("api")
    .WithReference(db)
    .WaitFor(db);

api.WithUrls(context => {
    foreach (var url in context.Urls)
    {
        if (string.IsNullOrEmpty(url.DisplayText))
        {
            url.DisplayText = $"API ({url.Endpoint?.Scheme.ToUpper()})";
        }
    }
}).WithUrlForEndpoint("https", ep => new ResourceUrlAnnotation
{
    DisplayText = $"Swagger UI ({ep.Scheme.ToUpper()})",
    Url = "/swagger"
}).WithUrlForEndpoint("https", _ => new ResourceUrlAnnotation
{
    DisplayText = "OpenAPI specification (HTTPS)",
    Url = "/openapi/v1.json"
});

builder.Build().Run();