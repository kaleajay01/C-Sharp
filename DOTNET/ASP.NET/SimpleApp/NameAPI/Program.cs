var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
policy.WithOrigins("")
.AllowAnyMethod()
.AllowAnyHeader()
);

string name = "Ajay";

app.MapGet("/api/name", () =>
{
    return name;
});

app.MapPut("/api/name/{newName}",(string newName) =>
{
    name = newName;
    return name;
});


app.Run();
